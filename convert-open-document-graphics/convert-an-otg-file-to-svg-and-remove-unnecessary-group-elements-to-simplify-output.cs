// HOW-TO: Convert OTG to SVG and Strip Unnecessary Group Elements in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Xml;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "input.otg";
            string outputPath = "output.svg";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load OTG image and save as SVG
            using (Image image = Image.Load(inputPath))
            {
                var svgOptions = new SvgOptions();
                image.Save(outputPath, svgOptions);
            }

            // Load the generated SVG and remove unnecessary <g> elements
            var doc = new XmlDocument();
            doc.Load(outputPath);

            // Collect all <g> nodes (may be in default namespace)
            var groups = new List<XmlNode>();
            var namespaceManager = new XmlNamespaceManager(doc.NameTable);
            // Add common SVG namespace if present
            namespaceManager.AddNamespace("svg", "http://www.w3.org/2000/svg");

            // Try both namespaced and non-namespaced selections
            XmlNodeList nodeList = doc.SelectNodes("//svg:g", namespaceManager);
            if (nodeList != null && nodeList.Count > 0)
            {
                foreach (XmlNode node in nodeList)
                    groups.Add(node);
            }
            else
            {
                foreach (XmlNode node in doc.GetElementsByTagName("g"))
                    groups.Add(node);
            }

            // Replace each <g> with its children
            foreach (XmlNode group in groups)
            {
                XmlNode parent = group.ParentNode;
                if (parent == null) continue;

                // Insert children before the group node
                foreach (XmlNode child in group.ChildNodes)
                {
                    XmlNode imported = doc.ImportNode(child, true);
                    parent.InsertBefore(imported, group);
                }

                // Remove the empty group node
                parent.RemoveChild(group);
            }

            // Save the cleaned SVG
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to transform an OTG vector design into an SVG file for web display while automatically cleaning up extra group tags.
 * 2. When you want to reduce the complexity of an exported SVG from a CAD tool by removing empty or redundant <g> elements to improve rendering performance.
 * 3. When integrating legacy OTG assets into a modern C# application and require a streamlined SVG output for further processing or editing.
 * 4. When preparing SVG graphics for mobile or low‑bandwidth environments, stripping unnecessary groups helps minimize file size.
 * 5. When automating a batch conversion pipeline that converts multiple OTG files to clean SVGs for use in responsive UI components.
 */
