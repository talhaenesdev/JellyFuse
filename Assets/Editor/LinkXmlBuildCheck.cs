using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace WobbleFuse.Editor
{
    /// <summary>
    /// Stops a player build when a module's runtime assembly is missing from Assets/link.xml. FlowIoC builds commands,
    /// contexts and views by name and injects through property setters, so IL2CPP's stripping removes what a module
    /// needs without a word - 1.1.29 and 1.1.30 shipped a pet home that could not open that way. The editor never
    /// strips, so nothing short of a phone showed it. Now the build says which assemblies to add, before it starts.
    /// </summary>
    internal sealed class LinkXmlBuildCheck : IPreprocessBuildWithReport
    {
        private const string LINK_XML = "Assets/link.xml";
        private const string MODULES = "Assets/Modules";

        public int callbackOrder => -100;

        public void OnPreprocessBuild(BuildReport report)
        {
            var missing = Missing();
            if (missing.Count == 0) return;
            string list = string.Join("\n", missing);
            throw new BuildFailedException(
                "These module assemblies are not kept whole in " + LINK_XML + ", so IL2CPP would strip what FlowIoC builds and injects by name:\n"
                + list + "\nAdd a line for each, like <assembly fullname=\"" + missing[0] + "\" preserve=\"all\" />, and build again.");
        }

        /// <summary>Runtime assemblies under Assets/Modules - not editor-only, not a test module - that link.xml does not name.</summary>
        internal static List<string> Missing()
        {
            var missing = new List<string>();
            string linkXml = File.Exists(LINK_XML) ? File.ReadAllText(LINK_XML) : string.Empty;
            foreach (string path in Directory.GetFiles(MODULES, "*.asmdef", SearchOption.AllDirectories))
            {
                string unix = path.Replace('\\', '/');
                if (unix.Contains("/Editor/") || unix.Contains("/zTestModules/")) continue;
                string json = File.ReadAllText(path);
                var name = Regex.Match(json, "\"name\"\\s*:\\s*\"([^\"]+)\"");
                if (!name.Success) continue;
                // An assembly built only for the editor never reaches the player.
                var platforms = Regex.Match(json, "\"includePlatforms\"\\s*:\\s*\\[([^\\]]*)\\]");
                if (platforms.Success && platforms.Groups[1].Value.Contains("Editor")) continue;
                if (!linkXml.Contains("\"" + name.Groups[1].Value + "\"")) missing.Add(name.Groups[1].Value);
            }
            missing.Sort();
            return missing;
        }

        [MenuItem("Floria/Check link.xml", false, 60)]
        private static void CheckFromMenu()
        {
            var missing = Missing();
            if (missing.Count == 0) Debug.Log("link.xml keeps every module assembly.");
            else Debug.LogError("Missing from link.xml:\n" + string.Join("\n", missing));
        }
    }
}
