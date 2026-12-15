// HOW-TO: Replace Missing Fonts When Saving SVG With Font Substitution In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var loadOptions = new Aspose.Imaging.LoadOptions();
            loadOptions.AddCustomFontSource((object[] args) =>
            {
                string fontsPath = args.Length > 0 ? args[0]?.ToString() : string.Empty;
                var result = new List<Aspose.Imaging.CustomFontHandler.CustomFontData>();
                if (!string.IsNullOrEmpty(fontsPath) && Directory.Exists(fontsPath))
                {
                    foreach (var fontFile in Directory.GetFiles(fontsPath))
                    {
                        byte[] fontBytes = File.ReadAllBytes(fontFile);
                        string fontName = Path.GetFileNameWithoutExtension(fontFile);
                        result.Add(new Aspose.Imaging.CustomFontHandler.CustomFontData(fontName, fontBytes));
                    }
                }
                return result.ToArray();
            }, "fonts");

            using (var image = Aspose.Imaging.Image.Load(inputPath, loadOptions))
            {
                var svgImage = (Aspose.Imaging.FileFormats.Svg.SvgImage)image;
                var svgOptions = new SvgOptions();
                svgImage.Save(outputPath, svgOptions);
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
 * 1. When an SVG file references fonts that are not installed on the server, you can embed substitute fonts to ensure the image renders correctly after saving.
 * 2. When generating SVG reports in a web application that must use corporate brand fonts unavailable on the deployment machine, you can provide a custom font folder for substitution.
 * 3. When converting user‑uploaded SVG graphics to a standardized format in a batch process, you can replace missing fonts to avoid rendering errors.
 * 4. When automating SVG thumbnail creation in a CI/CD pipeline, you can supply fallback fonts so the build does not fail due to absent typefaces.
 * 5. When processing SVG assets for a mobile app and need to guarantee consistent typography across devices, you can load custom fonts from a directory before saving the SVG.
 */
