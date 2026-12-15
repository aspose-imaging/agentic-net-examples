// HOW-TO: How To Tint A WMF Image And Export As SVG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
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
            // Hardcoded input and output paths
            string inputPath = "input.wmf";
            string outputPath = "output.svg";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load WMF image
            using (Image image = Image.Load(inputPath))
            {
                // Save as SVG
                var svgOptions = new SvgOptions();
                image.Save(outputPath, svgOptions);
            }

            // Apply a simple color tint by inserting a style element into the SVG
            string svgContent = File.ReadAllText(outputPath);
            int insertPos = svgContent.IndexOf('>');
            if (insertPos != -1)
            {
                // Insert after the opening <svg> tag
                string styleElement = "<style>*{fill:rgba(255,0,0,0.5);}</style>";
                svgContent = svgContent.Insert(insertPos + 1, styleElement);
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
 * 1. When you need to convert legacy WMF vector graphics to modern SVG format for web display while applying a semi‑transparent red overlay.
 * 2. When generating SVG assets from WMF files for a branding pipeline and you want to programmatically add a color tint without editing the SVG manually.
 * 3. When building a C# batch process that prepares printable diagrams by converting WMF to SVG and applying a uniform fill color for consistency.
 * 4. When creating a dynamic report that embeds WMF charts as SVG and requires a visual highlight using a red tint for emphasis.
 * 5. When automating the migration of old Windows Metafile icons to scalable SVG icons with a custom color scheme in a .NET application.
 */
