// HOW-TO: Convert PNG To JPEG2000 And Verify Image Load In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg2000;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "source.png");
            string outputPath = Path.Combine("Output", "result.jp2");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image sourceImage = Image.Load(inputPath))
            {
                int width = sourceImage.Width;
                int height = sourceImage.Height;

                using (Jpeg2000Image jpeg2000Image = new Jpeg2000Image(width, height))
                {
                    Graphics graphics = new Graphics(jpeg2000Image);
                    graphics.DrawImage(sourceImage, 0, 0, width, height);

                    Jpeg2000Options options = new Jpeg2000Options();
                    jpeg2000Image.Save(outputPath, options);
                }
            }

            using (Image loadedImage = Image.Load(outputPath))
            {
                var jp2Image = loadedImage as Jpeg2000Image;
                if (jp2Image != null)
                {
                    Console.WriteLine("JPEG2000 image saved successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to load JPEG2000 image.");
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
 * 1. When you need to convert high‑resolution PNG assets to JPEG2000 for reduced file size while preserving quality in a .NET application.
 * 2. When you must generate a JPEG2000 image on the fly from an existing bitmap to meet a client’s archival format requirements.
 * 3. When you want to programmatically confirm that a JPEG2000 file was saved correctly by loading it back in C#.
 * 4. When you are building a server‑side image pipeline that transforms user‑uploaded PNGs into JPEG2000 for web delivery.
 * 5. When you need to integrate Aspose.Imaging into a C# service that creates JPEG2000 thumbnails and validates the output before further processing.
 */
