using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace NTLite.Interop
{
    /// <summary>
    /// Writes the XML of a preset, in the layout of current NTLite versions (see docs\NTLitePresetFormat.md).
    /// Only sections with content are written, and there are no dated snapshots. AppInfo is written only
    /// when NTLiteVersion is set, because the preset is not made by NTLite otherwise.
    /// </summary>
    internal static class PresetWriter
    {
        private static readonly XNamespace Ns = "urn:schemas-nliteos-com:pn.v1";

        private const string DateFormat = "MM/dd/yyyy HH:mm:ss";
        private const string FormatVersion = "1.1";

        internal static void Write(NTLitePreset preset, Stream stream)
        {
            if (preset == null) throw new ArgumentNullException("preset");
            if (stream == null) throw new ArgumentNullException("stream");

            XElement root = new XElement(Ns + "Preset", new XAttribute("isAutoSaved", Boolean(preset.IsAutoSaved)));

            WriteHeader(root, preset);
            WriteRemovedComponents(root, preset);
            WriteFeatures(root, preset);
            WritePackages(root, preset);
            WriteDrivers(root, preset);
            WriteUnattended(root, preset);
            WriteServices(root, preset);
            WriteOutput(root, preset);
            WritePostSetupItems(root, preset);

            XmlWriterSettings settings = new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(true),
                Indent = true,
                IndentChars = "\t",
                CloseOutput = false
            };
            using (XmlWriter writer = XmlWriter.Create(stream, settings))
            {
                new XDocument(new XDeclaration("1.0", "utf-8", null), root).Save(writer);
            }
        }

        private static void WriteHeader(XElement root, NTLitePreset preset)
        {
            DateTime date = preset.Date ?? DateTime.Now;
            root.Add(new XElement(Ns + "Date", date.ToString(DateFormat, CultureInfo.InvariantCulture)));
            root.Add(new XElement(Ns + "Version", FormatVersion));

            if (!string.IsNullOrWhiteSpace(preset.NTLiteVersion))
            {
                root.Add(new XElement(Ns + "AppInfo", new XElement(Ns + "Version", preset.NTLiteVersion)));
            }

            if (!string.IsNullOrWhiteSpace(preset.SourceImage))
            {
                root.Add(new XElement(Ns + "ImageInfo",
                    new XElement(Ns + "Version",
                        new XAttribute("mode", string.IsNullOrWhiteSpace(preset.SourceImageMode) ? "offline" : preset.SourceImageMode),
                        preset.SourceImage)));
            }
        }

        private static void WriteRemovedComponents(XElement root, NTLitePreset preset)
        {
            List<XElement> components = preset.RemovedComponents
                .Where(component => component != null && !string.IsNullOrWhiteSpace(component.Id))
                .Select(component => new XElement(Ns + "c", FormatComponent(component)))
                .ToList();
            if (components.Count == 0) return;

            root.Add(new XElement(Ns + "RemoveComponents", new XAttribute("AppRemovalMode", "DISM"), components));
        }

        private static void WriteFeatures(XElement root, NTLitePreset preset)
        {
            // Capabilities are stored with the features. Their names have tildes, which is how readers tell them apart
            List<XElement> features = preset.Features.Concat(preset.Capabilities)
                .Where(feature => feature != null && !string.IsNullOrWhiteSpace(feature.Name) && feature.Enabled.HasValue)
                .Select(feature => new XElement(Ns + "Feature", new XAttribute("name", feature.Name), Boolean(feature.Enabled.Value)))
                .ToList();
            if (features.Count == 0) return;

            root.Add(new XElement(Ns + "Features", features));
        }

        private static void WritePackages(XElement root, NTLitePreset preset)
        {
            List<XElement> files = Files(preset.Packages.Concat(preset.AppxPackages));
            bool hasCleanup = !string.IsNullOrWhiteSpace(preset.ComponentCleanup);
            if (files.Count == 0 && !hasCleanup) return;

            XElement packages = new XElement(Ns + "Packages");
            if (hasCleanup)
            {
                packages.Add(new XElement(Ns + "Options", new XElement(Ns + "CleanHotfixedLeftovers", preset.ComponentCleanup)));
            }
            packages.Add(files);
            root.Add(packages);
        }

        private static void WriteDrivers(XElement root, NTLitePreset preset)
        {
            List<XElement> files = Files(preset.Drivers);
            if (files.Count == 0) return;

            root.Add(new XElement(Ns + "Drivers", files));
        }

        private static void WriteUnattended(XElement root, NTLitePreset preset)
        {
            PresetUnattended unattended = preset.Unattended;
            if (unattended == null || (!unattended.Mode.HasValue && unattended.Passes.Count == 0)) return;

            XElement element = new XElement(Ns + "Unattended");
            if (unattended.Mode.HasValue)
            {
                element.Add(new XAttribute("mode", unattended.Mode.Value.ToString(CultureInfo.InvariantCulture)));
            }

            foreach (PresetUnattendedPass pass in unattended.Passes.Where(pass => pass != null))
            {
                XElement settings = new XElement(Ns + "settings", new XAttribute("pass", pass.Name ?? ""));
                foreach (PresetUnattendedComponent component in pass.Components.Where(component => component != null))
                {
                    settings.Add(ToComponentElement(component));
                }
                element.Add(settings);
            }
            root.Add(element);
        }

        private static void WriteServices(XElement root, NTLitePreset preset)
        {
            List<PresetService> services = preset.Services
                .Where(service => service != null && !string.IsNullOrWhiteSpace(service.Name) && service.StartType != ServiceStartType.Unknown)
                .ToList();
            if (services.Count == 0) return;

            XElement tweaks = new XElement(Ns + "Tweaks");
            AddServiceSection(tweaks, "Services", "services", services.Where(service => !service.IsDriver));
            AddServiceSection(tweaks, "ExtraServices", "drivers", services.Where(service => service.IsDriver));
            root.Add(tweaks);
        }

        private static void AddServiceSection(XElement tweaks, string section, string group, IEnumerable<PresetService> services)
        {
            // The name is the registry key and the service, which are the same: "WSearch\WSearch"
            List<XElement> entries = services
                .Select(service => new XElement(Ns + "Tweak",
                    new XAttribute("name", service.Name + "\\" + service.Name),
                    ((int)service.StartType).ToString(CultureInfo.InvariantCulture)))
                .ToList();
            if (entries.Count == 0) return;

            tweaks.Add(new XElement(Ns + section, new XElement(Ns + "TweakGroup", new XAttribute("name", group), entries)));
        }

        private static void WriteOutput(XElement root, NTLitePreset preset)
        {
            PresetOutput output = preset.Output;
            if (output == null) return;

            List<XElement> tasks = new List<XElement>();
            if (output.RebuildImage) tasks.Add(new XElement(Ns + "Task", "imageSaveRebuild"));
            if (output.Format.HasValue) tasks.Add(new XElement(Ns + "Task", "imageFormat" + output.Format.Value.ToString()));
            if (output.CreateIso) tasks.Add(new XElement(Ns + "Task", "imageOptionsCreateIso"));

            XElement options = new XElement(Ns + "ApplyOptions");
            if (tasks.Count > 0) options.Add(new XElement(Ns + "ImageTasks", tasks));
            if (!string.IsNullOrWhiteSpace(output.IsoPath)) options.Add(new XElement(Ns + "AutoIsoFile", output.IsoPath));
            if (output.SplitSize.HasValue)
            {
                options.Add(new XElement(Ns + "AutoSplitSize", output.SplitSize.Value.ToString(CultureInfo.InvariantCulture)));
            }
            if (options.HasElements) root.Add(options);
        }

        private static void WritePostSetupItems(XElement root, NTLitePreset preset)
        {
            List<XElement> items = new List<XElement>();
            foreach (PresetPostSetupItem item in preset.PostSetupItems.Where(item => item != null && !string.IsNullOrWhiteSpace(item.Path)))
            {
                XElement element = new XElement(Ns + "Item",
                    new XElement(Ns + "Path", item.Path),
                    new XElement(Ns + "Params", item.Parameters ?? ""));
                if (!string.IsNullOrWhiteSpace(item.Type)) element.AddFirst(new XAttribute("type", item.Type));
                if (item.Index.HasValue)
                {
                    element.Add(new XElement(Ns + "Index", item.Index.Value.ToString(CultureInfo.InvariantCulture)));
                }
                items.Add(element);
            }
            if (items.Count == 0) return;

            root.Add(new XElement(Ns + "Execution", new XElement(Ns + "Add", items)));
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------

        private static List<XElement> Files(IEnumerable<string> paths)
        {
            return paths
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .Select(path => new XElement(Ns + "File", path.Trim()))
                .ToList();
        }

        private static string FormatComponent(PresetComponent component)
        {
            // Either "id" or "id 'Display name'". IDs never have spaces
            string id = component.Id.Trim();
            return string.IsNullOrWhiteSpace(component.DisplayName) ? id : id + " '" + component.DisplayName + "'";
        }

        /// <summary>
        /// Copies a component into the preset namespace, so components read from answer files (or with no namespace) fit in
        /// </summary>
        private static XElement ToComponentElement(PresetUnattendedComponent component)
        {
            XElement element = component.Content != null
                ? new XElement(component.Content)
                : new XElement(Ns + "component");

            foreach (XElement descendant in element.DescendantsAndSelf())
            {
                descendant.Name = Ns + descendant.Name.LocalName;
                descendant.Attributes().Where(attribute => attribute.IsNamespaceDeclaration).Remove();
            }
            element.Name = Ns + "component";
            if (!string.IsNullOrWhiteSpace(component.Name)) element.SetAttributeValue("name", component.Name);
            return element;
        }

        private static string Boolean(bool value)
        {
            return value ? "true" : "false";
        }
    }
}
