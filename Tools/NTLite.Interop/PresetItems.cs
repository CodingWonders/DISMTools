using System.Collections.Generic;
using System.Xml.Linq;

namespace NTLite.Interop
{
    /// <summary>
    /// The start type of a service. The values match WindowsService.ServiceStartType in DISMTools
    /// </summary>
    public enum ServiceStartType
    {
        Unknown = -1,
        BootLoader = 0,
        IOSystem = 1,
        Automatic = 2,
        Manual = 3,
        Disabled = 4
    }

    /// <summary>
    /// The format of the resulting image
    /// </summary>
    public enum ImageFormat
    {
        Wim,
        Esd,
        Swm
    }

    /// <summary>
    /// A Windows feature or capability
    /// </summary>
    public sealed class PresetFeature
    {
        public string Name { get; set; }

        /// <summary>The state to set, or null if the preset has a value that is not recognized</summary>
        public bool? Enabled { get; set; }
    }

    /// <summary>
    /// A component to remove
    /// </summary>
    public sealed class PresetComponent
    {
        /// <summary>An AppX package name, such as Microsoft.BingNews, or an NTLite component ID</summary>
        public string Id { get; set; }

        /// <summary>The name NTLite shows, or null if the preset does not include it</summary>
        public string DisplayName { get; set; }
    }

    /// <summary>
    /// A service or device driver whose start type is set
    /// </summary>
    public sealed class PresetService
    {
        public string Name { get; set; }
        public ServiceStartType StartType { get; set; }

        /// <summary>
        /// Whether the entry is a device driver (ExtraServices) instead of a Windows service (Services)
        /// </summary>
        public bool IsDriver { get; set; }
    }

    /// <summary>
    /// Unattended setup settings
    /// </summary>
    public sealed class PresetUnattended
    {
        /// <summary>The unattended mode. NTLite does not document its values</summary>
        public int? Mode { get; set; }

        public List<PresetUnattendedPass> Passes { get; private set; }

        public PresetUnattended()
        {
            Passes = new List<PresetUnattendedPass>();
        }
    }

    /// <summary>
    /// A configuration pass, such as specialize or oobeSystem
    /// </summary>
    public sealed class PresetUnattendedPass
    {
        public string Name { get; set; }
        public List<PresetUnattendedComponent> Components { get; private set; }

        public PresetUnattendedPass()
        {
            Components = new List<PresetUnattendedComponent>();
        }
    }

    /// <summary>
    /// A component of a configuration pass
    /// </summary>
    public sealed class PresetUnattendedComponent
    {
        public string Name { get; set; }

        /// <summary>
        /// The component element as written in the preset. It uses NTLite's XML namespace, lacks the
        /// attributes answer files need (such as the architecture), and can have plain text passwords.
        /// </summary>
        public XElement Content { get; set; }
    }

    /// <summary>
    /// A file or command to run after Windows is installed
    /// </summary>
    public sealed class PresetPostSetupItem
    {
        /// <summary>The item type: a name or a number, depending on the NTLite version</summary>
        public string Type { get; set; }

        /// <summary>The path of the file, or the command to run</summary>
        public string Path { get; set; }

        public string Parameters { get; set; }

        /// <summary>The position of the item</summary>
        public int? Index { get; set; }
    }

    /// <summary>
    /// Options for the resulting image and ISO file
    /// </summary>
    public sealed class PresetOutput
    {
        /// <summary>The format of the image, or null if the preset does not set one</summary>
        public ImageFormat? Format { get; set; }

        /// <summary>Whether the image is rebuilt when it is saved</summary>
        public bool RebuildImage { get; set; }

        /// <summary>The maximum size of each file of a split image, in megabytes</summary>
        public int? SplitSize { get; set; }

        public bool CreateIso { get; set; }

        /// <summary>The path or file name of the ISO file. It can be set even if no ISO file is created</summary>
        public string IsoPath { get; set; }
    }
}
