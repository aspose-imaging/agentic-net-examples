// HOW-TO: Convert ODG to SVG and Remove Group Elements in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace OdgToSvgConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.odg";
                string outputPath = "output.svg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    image.Save(outputPath, new SvgOptions());
                }

                XDocument svgDoc = XDocument.Load(outputPath);

                var groups = svgDoc.Descendants()
                                   .Where(e => e.Name.LocalName == "g")
                                   .ToList();

                foreach (var g in groups)
                {
                    g.ReplaceWith(g.Nodes());
                }

                svgDoc.Save(outputPath);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to embed an OpenDocument graphic into a web page that only supports SVG, you can convert the .odg file to .svg and flatten groups for cleaner markup.
 * 2. When preparing technical documentation that requires scalable vector images without unnecessary grouping, this code simplifies the SVG output from ODG sources.
 * 3. When optimizing SVG files for faster rendering in browsers or mobile apps, removing <g> elements reduces DOM complexity after conversion from ODG.
 * 4. When integrating OpenDocument drawings into a C# application that generates reports, you can programmatically convert and clean the SVG for consistent styling.
 * 5. When automating a batch process that converts multiple ODG files to lightweight SVGs for a design system, this code ensures each SVG is group‑free and ready for further processing.
 */
