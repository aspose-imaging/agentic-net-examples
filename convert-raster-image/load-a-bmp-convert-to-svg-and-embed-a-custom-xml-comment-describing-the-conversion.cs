// HOW-TO: Convert BMP to SVG and Add XML Comment in C# (Aspose.Imaging for .NET)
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
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "image.bmp");
            string outputPath = Path.Combine("Output", "image.svg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (SvgOptions svgOptions = new SvgOptions())
                {
                    image.Save(outputPath, svgOptions);
                }
            }

            string svgContent = File.ReadAllText(outputPath);
            string comment = "<!-- Converted from BMP to SVG using Aspose.Imaging -->\n";
            File.WriteAllText(outputPath, comment + svgContent);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to transform legacy BMP graphics into scalable SVG files for web display while preserving conversion metadata.
 * 2. When generating SVG assets from BMP sources for a design pipeline and want to embed a comment that records the conversion tool.
 * 3. When automating batch processing of BMP icons to SVG vectors in a C# application and require an audit trail inside the SVG file.
 * 4. When creating printable vector diagrams from BMP scans and need to annotate the SVG with a custom XML comment for documentation purposes.
 * 5. When integrating Aspose.Imaging into a .NET service that converts user‑uploaded BMP images to SVG and adds a comment to identify the conversion process.
 */
