using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace NTLite.Interop
{
    /// <summary>
    /// Reads the XML of a preset
    /// </summary>
    internal static class PresetReader
    {
        private static readonly XNamespace Ns = "urn:schemas-nliteos-com:pn.v1";

        private static readonly string[] DateFormats = { "MM/dd/yyyy HH:mm:ss", "MM/dd/yyyy HH:mm" };
        private static readonly string[] PackageExtensions = { ".cab", ".msu" };
        private static readonly string[] AppxExtensions = { ".appx", ".appxbundle", ".msix", ".msixbundle" };

        internal static NTLitePreset Read(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException("stream");

            XElement root = LoadRoot(stream);
            NTLitePreset preset = new NTLitePreset();

            ReadHeader(root, preset);
            ReadFeatures(root, preset);
            ReadPackages(root, preset);
            ReadRemovedComponents(root, preset);
            ReadDrivers(root, preset);
            ReadServices(root, preset);
            ReadUnattended(root, preset);
            ReadPostSetupItems(root, preset);
            ReadOutput(root, preset);

            return preset;
        }

        private static XElement LoadRoot(Stream stream)
        {
            // Presets are often downloaded, so don't let them define or reference entities
            XmlReaderSettings settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            };

            XElement root;
            try
            {
                using (XmlReader reader = XmlReader.Create(stream, settings))
                {
                    root = XDocument.Load(reader).Root;
                }
            }
            catch (XmlException ex)
            {
                throw new InvalidDataException("The preset is not a valid XML file. " + ex.Message, ex);
            }

            // Other NTLite files, such as settings.xml, use the same namespace with a different root
            if (root.Name != Ns + "Preset")
            {
                throw new InvalidDataException("The file is not an NTLite preset. Its root element is " + root.Name + ".");
            }
            return root;
        }

        private static void ReadHeader(XElement root, NTLitePreset preset)
        {
            preset.IsAutoSaved = ParseBoolean((string)root.Attribute("isAutoSaved")) ?? false;
            preset.Date = ParseDate(Value(root, "Date"));
            preset.NTLiteVersion = Value(Current(root, "AppInfo"), "Version");

            XElement imageVersion = Current(Current(root, "ImageInfo"), "Version");
            if (imageVersion != null)
            {
                preset.SourceImage = imageVersion.Value;
                preset.SourceImageMode = (string)imageVersion.Attribute("mode");
            }
        }

        private static void ReadFeatures(XElement root, NTLitePreset preset)
        {
            foreach (XElement element in Children(Current(root, "Features"), "Feature"))
            {
                string name = (string)element.Attribute("name");
                if (string.IsNullOrWhiteSpace(name)) continue;

                // Capabilities are stored with the features. Only their names have tildes, as in
                // "OpenSSH.Client~~~~0.0.1.0"
                List<PresetFeature> target = name.Contains("~") ? preset.Capabilities : preset.Features;
                target.Add(new PresetFeature { Name = name, Enabled = ParseBoolean(element.Value) });
            }
        }

        private static void ReadPackages(XElement root, NTLitePreset preset)
        {
            IEnumerable<string> paths = Paths(Current(root, "Packages"), "File")
                .Concat(Paths(Current(root, "AddPackages"), "Package"));    // Old layout

            foreach (string path in paths)
            {
                if (HasExtension(path, PackageExtensions)) preset.Packages.Add(path);
                else if (HasExtension(path, AppxExtensions)) preset.AppxPackages.Add(path);
            }

            preset.ComponentCleanup =
                Value(Current(Current(root, "Packages"), "Options"), "CleanHotfixedLeftovers") ??
                Value(Current(root, "ApplyOptions"), "CleanHotfixedLeftovers");     // Old layout
        }

        private static void ReadRemovedComponents(XElement root, NTLitePreset preset)
        {
            foreach (XElement element in Children(Current(root, "RemoveComponents"), "c"))
            {
                // Either "id" or "id 'Display name'"
                string text = element.Value.Trim();
                if (text.Length == 0) continue;

                PresetComponent component = new PresetComponent { Id = text };
                int nameStart = text.IndexOf(" '", StringComparison.Ordinal);
                if (nameStart > 0 && text.Length > nameStart + 2 && text.EndsWith("'", StringComparison.Ordinal))
                {
                    component.Id = text.Substring(0, nameStart).TrimEnd();
                    component.DisplayName = text.Substring(nameStart + 2, text.Length - nameStart - 3);
                }
                preset.RemovedComponents.Add(component);
            }
        }

        private static void ReadDrivers(XElement root, NTLitePreset preset)
        {
            XElement drivers = Current(root, "Drivers");
            preset.Drivers.AddRange(Paths(drivers, "File"));
            preset.Drivers.AddRange(Paths(Current(drivers, "AddDrivers"), "Driver"));   // Old layout
        }

        private static void ReadServices(XElement root, NTLitePreset preset)
        {
            XElement tweaks = Current(root, "Tweaks");

            // "Services" has Windows services and "ExtraServices" has device drivers. Both are
            // subkeys of the Services registry key, and DISMTools manages them together
            foreach (string section in new[] { "Services", "ExtraServices" })
            {
                bool isDriver = section == "ExtraServices";
                IEnumerable<XElement> elements = Children(Current(tweaks, section), "TweakGroup")
                    .SelectMany(group => Children(group, "Tweak"));
                foreach (XElement element in elements)
                {
                    ReadService(element, isDriver, preset);
                }
            }
        }

        private static void ReadService(XElement element, bool isDriver, NTLitePreset preset)
        {
            string name = ParseServiceName((string)element.Attribute("name"));
            if (string.IsNullOrWhiteSpace(name)) return;

            int startType = ParseInteger(element.Value) ?? -1;
            preset.Services.Add(new PresetService
            {
                Name = name,
                IsDriver = isDriver,
                StartType = Enum.IsDefined(typeof(ServiceStartType), startType)
                    ? (ServiceStartType)startType
                    : ServiceStartType.Unknown
            });
        }

        private static void ReadUnattended(XElement root, NTLitePreset preset)
        {
            XElement unattended = Current(root, "Unattended");
            if (unattended == null) return;

            preset.Unattended.Mode = ParseInteger((string)unattended.Attribute("mode"));
            foreach (XElement settings in Children(unattended, "settings"))
            {
                PresetUnattendedPass pass = new PresetUnattendedPass { Name = (string)settings.Attribute("pass") };
                foreach (XElement component in Children(settings, "component"))
                {
                    pass.Components.Add(new PresetUnattendedComponent
                    {
                        Name = (string)component.Attribute("name"),
                        Content = new XElement(component)
                    });
                }
                preset.Unattended.Passes.Add(pass);
            }
        }

        private static void ReadPostSetupItems(XElement root, NTLitePreset preset)
        {
            foreach (XElement element in Children(Current(Current(root, "Execution"), "Add"), "Item"))
            {
                // Placeholder items only have an index
                string path = Value(element, "Path");
                if (string.IsNullOrWhiteSpace(path)) continue;

                preset.PostSetupItems.Add(new PresetPostSetupItem
                {
                    Type = (string)element.Attribute("type"),
                    Path = path,
                    Parameters = Value(element, "Params"),
                    Index = ParseInteger(Value(element, "Index"))
                });
            }
        }

        private static void ReadOutput(XElement root, NTLitePreset preset)
        {
            XElement options = Current(root, "ApplyOptions");
            PresetOutput output = preset.Output;

            foreach (XElement task in Children(Current(options, "ImageTasks"), "Task"))
            {
                switch (task.Value.Trim())
                {
                    case "imageFormatWim": output.Format = ImageFormat.Wim; break;
                    case "imageFormatEsd": output.Format = ImageFormat.Esd; break;
                    case "imageFormatSwm": output.Format = ImageFormat.Swm; break;
                    case "imageSaveRebuild": output.RebuildImage = true; break;
                    case "imageOptionsCreateIso": output.CreateIso = true; break;
                }
            }

            output.SplitSize = ParseInteger(Value(options, "AutoSplitSize"));
            output.IsoPath = Value(options, "AutoIsoFile");
        }

        // ------------------------------------------------------------------
        // Helpers. All of them accept null, so missing sections need no checks
        // ------------------------------------------------------------------

        /// <summary>
        /// Gets the child elements that are part of the current state of the preset. NTLite can keep
        /// older versions of a section next to the current one, and marks those with a date attribute.
        /// </summary>
        private static IEnumerable<XElement> Children(XElement parent, string name)
        {
            if (parent == null) return Enumerable.Empty<XElement>();
            return parent.Elements(Ns + name).Where(element => element.Attribute("date") == null);
        }

        private static XElement Current(XElement parent, string name)
        {
            return Children(parent, name).FirstOrDefault();
        }

        private static string Value(XElement parent, string name)
        {
            return (string)Current(parent, name);
        }

        private static IEnumerable<string> Paths(XElement parent, string name)
        {
            return Children(parent, name)
                .Select(element => element.Value.Trim())
                .Where(path => path.Length > 0);
        }

        private static bool HasExtension(string path, string[] extensions)
        {
            // Path.GetExtension throws an exception if the path has invalid characters
            return extensions.Any(extension => path.EndsWith(extension, StringComparison.OrdinalIgnoreCase));
        }

        private static string ParseServiceName(string name)
        {
            const string OldPrefix = "service_";

            if (name == null) return null;

            // The name is the key and the service, which are the same: "WSearch\WSearch"
            int separator = name.LastIndexOf('\\');
            if (separator >= 0) return name.Substring(separator + 1);

            return name.StartsWith(OldPrefix, StringComparison.Ordinal) ? name.Substring(OldPrefix.Length) : name;
        }

        private static bool? ParseBoolean(string value)
        {
            if (value == null) return null;
            switch (value.Trim().ToLowerInvariant())
            {
                case "true":
                case "yes":
                case "1":
                    return true;
                case "false":
                case "no":
                case "0":
                    return false;
                default:
                    return null;
            }
        }

        private static int? ParseInteger(string value)
        {
            int result;
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? result : (int?)null;
        }

        private static DateTime? ParseDate(string value)
        {
            DateTime result;
            return DateTime.TryParseExact(value, DateFormats, CultureInfo.InvariantCulture,
                                          DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite,
                                          out result) ? result : (DateTime?)null;
        }
    }
}
