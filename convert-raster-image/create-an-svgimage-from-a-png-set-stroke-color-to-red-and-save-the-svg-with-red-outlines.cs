// HOW-TO: Convert PNG to SVG with Red Stroke Outlines in C# (Aspose.Imaging for .NET)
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
        const string inputPath = "input.png";
        const string outputPath = "output.svg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                var svgOptions = new SvgOptions();
                image.Save(outputPath, svgOptions);
            }

            // Insert a style to set all strokes to red
            string svgContent = File.ReadAllText(outputPath);
            const string styleTag = "<style>*{stroke:red;}</style>";
            int insertPos = svgContent.IndexOf('>');
            if (insertPos != -1)
            {
                svgContent = svgContent.Insert(insertPos + 1, styleTag);
                File.WriteAllText(outputPath, svgContent);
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
 * 1. When you need to turn a raster PNG logo into a scalable SVG and apply a uniform red outline to match brand colors.
 * 2. When converting product photos to SVG for responsive web design while ensuring all vector paths are highlighted with a red stroke.
 * 3. When generating technical diagrams from PNG screenshots and want the resulting SVG to display red borders for visual emphasis.
 * 4. When automating batch processing of PNG assets into SVG format and require a consistent red stroke for UI overlay effects.
 * 5. When creating printable SVG files from PNG artwork and need red outlines to indicate cut lines or safety margins for manufacturing.
 */
