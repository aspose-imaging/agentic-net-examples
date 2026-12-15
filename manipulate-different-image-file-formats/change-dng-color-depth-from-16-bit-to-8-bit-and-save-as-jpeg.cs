// HOW-TO: Convert 16‑Bit DNG to 8‑Bit JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dng;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.dng";
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var dngImage = (DngImage)Image.Load(inputPath))
            {
                var jpegOptions = new JpegOptions
                {
                    Quality = 90
                };
                dngImage.Save(outputPath, jpegOptions);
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
 * 1. When a photographer needs to generate web‑friendly JPEG previews from high‑resolution 16‑bit DNG raw files.
 * 2. When an e‑commerce platform must reduce image file size by converting raw camera shots to 8‑bit JPEG for faster page loads.
 * 3. When a batch‑processing tool has to automate conversion of archival DNG assets to standard JPEG format for compatibility with legacy software.
 * 4. When a mobile app requires low‑memory thumbnails, converting 16‑bit DNG images to 8‑bit JPEG on the server side.
 * 5. When a digital asset management system needs to display DNG images in browsers that only support JPEG, requiring on‑the‑fly conversion.
 */
