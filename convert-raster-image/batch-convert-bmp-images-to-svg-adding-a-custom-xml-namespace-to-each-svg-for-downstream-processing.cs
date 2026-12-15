// HOW-TO: Batch Convert BMP Images to SVG with Custom XML Namespace in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output directories
            string inputDirectory = "input";
            string outputDirectory = "output";

            // Ensure input directory exists
            if (!Directory.Exists(inputDirectory))
            {
                Console.Error.WriteLine($"Input directory not found: {inputDirectory}");
                return;
            }

            // Get all BMP files in the input directory
            string[] bmpFiles = Directory.GetFiles(inputDirectory, "*.bmp");

            foreach (string bmpPath in bmpFiles)
            {
                // Verify input file exists
                if (!File.Exists(bmpPath))
                {
                    Console.Error.WriteLine($"File not found: {bmpPath}");
                    continue;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(bmpPath);
                string svgPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".svg");

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(svgPath));

                // Load BMP image
                using (Image image = Image.Load(bmpPath))
                {
                    // Set SVG options (default)
                    var svgOptions = new SvgOptions();

                    // Save as SVG
                    image.Save(svgPath, svgOptions);
                }

                // Add custom XML namespace to the generated SVG
                try
                {
                    string svgContent = File.ReadAllText(svgPath);
                    if (!svgContent.Contains("xmlns:custom"))
                    {
                        int svgTagStart = svgContent.IndexOf("<svg", StringComparison.Ordinal);
                        if (svgTagStart >= 0)
                        {
                            int tagEnd = svgContent.IndexOf('>', svgTagStart);
                            if (tagEnd > svgTagStart)
                            {
                                string before = svgContent.Substring(0, tagEnd);
                                string after = svgContent.Substring(tagEnd);
                                string insertion = " xmlns:custom=\"http://example.com/custom\"";
                                svgContent = before + insertion + after;
                                File.WriteAllText(svgPath, svgContent);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error processing SVG namespace for {svgPath}: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to transform a folder of legacy BMP graphics into scalable SVG files for web display while preserving vector quality.
 * 2. When downstream tools require a specific XML namespace in SVGs to recognize custom metadata during automated processing.
 * 3. When automating a migration pipeline that converts raster assets to vector format for responsive design across multiple screen sizes.
 * 4. When integrating image conversion into a C# application that must generate SVGs on the fly and ensure they contain a custom namespace for later parsing.
 * 5. When preparing a batch of engineering diagrams stored as BMPs for inclusion in documentation systems that only accept SVG with a predefined namespace.
 */
