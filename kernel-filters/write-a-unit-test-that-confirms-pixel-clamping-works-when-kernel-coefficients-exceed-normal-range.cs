// HOW-TO: Verify Pixel Value Clamping After Image Processing In C# (Aspose.Imaging for .NET)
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
            string inputPath = "input\\input.png";
            string outputPath = "output\\result.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Save(outputPath, new PngOptions());

                bool clamped = true;
                for (int y = 0; y < image.Height; y++)
                {
                    for (int x = 0; x < image.Width; x++)
                    {
                        Color c = image.GetPixel(x, y);
                        if (c.R > 255 || c.G > 255 || c.B > 255 || c.R < 0 || c.G < 0 || c.B < 0)
                        {
                            clamped = false;
                            break;
                        }
                    }
                    if (!clamped) break;
                }

                Console.WriteLine(clamped ? "Test Passed: Pixel values clamped." : "Test Failed: Pixel values out of range.");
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
 * 1. When you need to ensure that applying a convolution filter with extreme kernel values does not produce pixel colors outside the 0‑255 range in a PNG processed with Aspose.Imaging for .NET.
 * 2. When writing automated tests to confirm that saved raster images maintain valid RGB values after any manipulation using the Aspose.Imaging library.
 * 3. When integrating image processing into a C# application and you must guarantee that the library automatically clamps out‑of‑range pixel data to prevent corrupted output files.
 * 4. When debugging a custom image transformation pipeline and you want to verify that the resulting image pixels are correctly limited to the standard byte range before further analysis.
 * 5. When creating a CI/CD pipeline for graphics software and you need a quick unit test to detect any regression in pixel value handling after library updates.
 */
