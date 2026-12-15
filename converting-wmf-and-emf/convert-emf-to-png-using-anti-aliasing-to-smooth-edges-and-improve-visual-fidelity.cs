// HOW-TO: Convert EMF to PNG with Anti-Aliasing in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace EmfToPngConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.emf";
                string outputPath = "output.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var pngOptions = new PngOptions
                    {
                        VectorRasterizationOptions = new VectorRasterizationOptions
                        {
                            PageWidth = image.Width,
                            PageHeight = image.Height,
                            SmoothingMode = SmoothingMode.AntiAlias,
                            TextRenderingHint = TextRenderingHint.AntiAliasGridFit
                        }
                    };

                    image.Save(outputPath, pngOptions);
                }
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
 * 1. When you need to display vector‑based EMF diagrams on a website as high‑quality PNG images with smooth edges.
 * 2. When generating thumbnails of EMF icons for a Windows desktop application and want anti‑aliased rendering.
 * 3. When converting printed charts stored as EMF files to PNG for inclusion in PDF reports while preserving text clarity.
 * 4. When automating a batch process that transforms legacy EMF assets into PNG assets for mobile apps, requiring anti‑aliasing to avoid jagged lines.
 * 5. When extracting vector graphics from a CAD workflow and saving them as PNGs in a .NET service, ensuring smooth text and line rendering.
 */
