// HOW-TO: Convert ODG to SVG and Minify XML in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.OpenDocument;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.odg");
            string outputPath = Path.Combine("Output", "sample.svg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (SvgOptions options = new SvgOptions())
                {
                    options.VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = image.Width,
                        PageHeight = image.Height
                    };
                    image.Save(outputPath, options);
                }
            }

            string svgContent = File.ReadAllText(outputPath);
            string minified = svgContent.Replace("\r", "").Replace("\n", "").Replace("\t", " ");
            while (minified.Contains("  "))
            {
                minified = minified.Replace("  ", " ");
            }
            File.WriteAllText(outputPath, minified);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a developer needs to transform OpenDocument graphics (ODG) into scalable SVG files for web display while keeping the output lightweight.
 * 2. When an application must generate SVG assets from ODG diagrams and reduce their XML size to improve page load times.
 * 3. When a batch conversion tool processes multiple ODG files and requires minified SVG output to meet storage or bandwidth constraints.
 * 4. When integrating Aspose.Imaging in a C# service that converts user‑uploaded ODG drawings to SVG for further vector editing, and the SVG must be compact.
 * 5. When automating a publishing workflow that converts ODG illustrations to SVG and strips unnecessary whitespace to ensure consistent rendering across browsers.
 */
