// HOW-TO: Scale EPS Image by 1.5 and Save as High Quality JPEG in C# (Aspose.Imaging for .NET)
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

namespace EpsToJpegConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.eps";
                string outputPath = "output.jpg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                using (Image image = Image.Load(inputPath))
                {
                    int originalWidth = image.Width;
                    int originalHeight = image.Height;

                    int newWidth = (int)(originalWidth * 1.5);
                    int newHeight = (int)(originalHeight * 1.5);

                    var jpegOptions = new JpegOptions
                    {
                        Quality = 100,
                        VectorRasterizationOptions = new VectorRasterizationOptions
                        {
                            PageWidth = newWidth,
                            PageHeight = newHeight
                        }
                    };

                    image.Save(outputPath, jpegOptions);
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
 * 1. When a developer must enlarge a vector EPS logo by 150 % and deliver it as a high‑resolution JPEG for web or print use.
 * 2. When an application needs to rasterize an EPS diagram into a JPEG with maximum quality for inclusion in PDF reports.
 * 3. When a batch process converts legacy EPS artwork to JPEG thumbnails while preserving detail by applying a custom scaling factor.
 * 4. When a marketing tool generates product images from EPS source files at a larger size for high‑definition display on e‑commerce sites.
 * 5. When a document‑generation system requires a JPEG version of an EPS illustration with 100 % quality to meet archival standards.
 */
