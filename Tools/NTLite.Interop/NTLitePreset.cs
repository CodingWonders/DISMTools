using System;
using System.Collections.Generic;
using System.IO;

namespace NTLite.Interop
{
    /// <summary>
    /// The contents of an NTLite preset that DISMTools has a matching operation for.
    /// See docs\NTLitePresetFormat.md for the complete file format.
    /// </summary>
    public sealed class NTLitePreset
    {
        /// <summary>When the preset was saved, in the local time of the computer that saved it</summary>
        public DateTime? Date { get; set; }

        /// <summary>Whether NTLite saved the preset automatically</summary>
        public bool IsAutoSaved { get; set; }

        /// <summary>The version of NTLite that saved the preset</summary>
        public string NTLiteVersion { get; set; }

        /// <summary>The description of the Windows image the preset was made with</summary>
        public string SourceImage { get; set; }

        /// <summary>"offline" for an image, or "online" for an active installation</summary>
        public string SourceImageMode { get; set; }

        /// <summary>Features to enable or disable</summary>
        public List<PresetFeature> Features { get; private set; }

        /// <summary>Capabilities to add (enabled) or remove (disabled)</summary>
        public List<PresetFeature> Capabilities { get; private set; }

        /// <summary>Paths of the CAB and MSU packages to add, as written in the preset</summary>
        public List<string> Packages { get; private set; }

        /// <summary>Paths of the AppX and MSIX packages and bundles to add, as written in the preset</summary>
        public List<string> AppxPackages { get; private set; }

        /// <summary>
        /// Components to remove. This mixes AppX package names with NTLite's own component IDs, so
        /// compare the IDs with the AppX packages of the image to find the ones DISM can remove.
        /// </summary>
        public List<PresetComponent> RemovedComponents { get; private set; }

        /// <summary>Paths of the drivers to add, as written in the preset</summary>
        public List<string> Drivers { get; private set; }

        /// <summary>Start types to set on services and device drivers</summary>
        public List<PresetService> Services { get; private set; }

        /// <summary>Unattended setup settings</summary>
        public PresetUnattended Unattended { get; private set; }

        /// <summary>Files and commands to run after Windows is installed</summary>
        public List<PresetPostSetupItem> PostSetupItems { get; private set; }

        /// <summary>The component cleanup option. NTLite does not document its values</summary>
        public string ComponentCleanup { get; set; }

        /// <summary>Options for the resulting image and ISO file</summary>
        public PresetOutput Output { get; private set; }

        /// <summary>
        /// Creates an empty preset, to fill and save with Save
        /// </summary>
        public NTLitePreset()
        {
            Features = new List<PresetFeature>();
            Capabilities = new List<PresetFeature>();
            Packages = new List<string>();
            AppxPackages = new List<string>();
            RemovedComponents = new List<PresetComponent>();
            Drivers = new List<string>();
            Services = new List<PresetService>();
            Unattended = new PresetUnattended();
            PostSetupItems = new List<PresetPostSetupItem>();
            Output = new PresetOutput();
        }

        /// <summary>
        /// Loads a preset from a file
        /// </summary>
        /// <param name="path">The path of the preset</param>
        /// <exception cref="InvalidDataException">The file is not a valid NTLite preset</exception>
        public static NTLitePreset Load(string path)
        {
            using (FileStream stream = File.OpenRead(path))
            {
                return Load(stream);
            }
        }

        /// <summary>
        /// Loads a preset from a stream. The stream is left open
        /// </summary>
        /// <param name="stream">The stream to read the preset from</param>
        /// <exception cref="InvalidDataException">The stream does not contain a valid NTLite preset</exception>
        public static NTLitePreset Load(Stream stream)
        {
            return PresetReader.Read(stream);
        }

        /// <summary>
        /// Saves the preset to a file, replacing it if it exists. See PresetWriter for what is written
        /// </summary>
        /// <param name="path">The path of the preset</param>
        public void Save(string path)
        {
            using (FileStream stream = File.Create(path))
            {
                Save(stream);
            }
        }

        /// <summary>
        /// Saves the preset to a stream as UTF-8 with a byte order mark. The stream is left open
        /// </summary>
        /// <param name="stream">The stream to write the preset to</param>
        public void Save(Stream stream)
        {
            PresetWriter.Write(this, stream);
        }
    }
}
