// HOW-TO: Convert OTG to JPEG With 85% Quality In C# (Aspose.Imaging for .NET)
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

namespace OtgToJpegConverter
{
    class Program
    {
        static void Main()
        {
            string inputPath = "input.otg";
            string outputPath = "output/output.jpg";

            try
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var jpegOptions = new JpegOptions
                    {
                        Quality = 85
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
 * 1. When you need to display OTG graphics on a website that only supports JPEG images.
 * 2. When you are creating a batch conversion utility to shrink OTG files for email attachments.
 * 3. When you want to generate thumbnails from OTG files with a controlled 85 percent compression for a photo gallery.
 * 4. When you integrate OTG‑to‑JPEG conversion into a C# backend service that processes user‑uploaded design files.
 * 5. When you migrate legacy OTG assets to JPEG while preserving visual quality at a specific quality level.
 */
