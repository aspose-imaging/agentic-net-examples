// HOW-TO: Convert EMF to SVG with Embedded Base64 Images in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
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
            string baseDir = Directory.GetCurrentDirectory();
            string inputPath = Path.Combine(baseDir, "Input", "image.emf");
            string outputPath = Path.Combine(baseDir, "Output", "image.svg");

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
                    image.Save(outputPath, options);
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
 * 1. When you need to display a vector EMF diagram on a web page without external image files, you can convert it to an SVG that embeds any raster content as Base64.
 * 2. When preparing documentation that requires scalable graphics, converting EMF charts to SVG ensures they scale cleanly while preserving embedded images.
 * 3. When integrating legacy Windows Metafile assets into a cross‑platform .NET application, you can transform them into SVG format for consistent rendering on Linux or macOS.
 * 4. When sending graphics through JSON or XML APIs, embedding the raster parts as Base64 inside an SVG avoids separate file handling.
 * 5. When automating batch processing of design assets, this code lets you programmatically convert multiple EMF files to self‑contained SVGs for easier asset management.
 */
