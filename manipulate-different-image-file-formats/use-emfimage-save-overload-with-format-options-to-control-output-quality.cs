// HOW-TO: Convert EMF to JPEG with Custom Quality Setting in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Emf;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                EmfImage emfImage = image as EmfImage;
                if (emfImage == null)
                {
                    Console.Error.WriteLine("The input file is not a valid EMF image.");
                    return;
                }

                var jpegOptions = new JpegOptions
                {
                    Quality = 90
                };

                emfImage.Save(outputPath, jpegOptions);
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
 * 1. When you need to generate high‑quality JPEG thumbnails from vector EMF drawings for web preview.
 * 2. When a reporting system must embed EMF charts into PDF documents that only accept raster JPEG images.
 * 3. When converting legacy Windows Metafile graphics to JPEG for storage in a database with size constraints while preserving visual fidelity.
 * 4. When automating batch processing of EMF logos to create optimized JPEG assets for email newsletters.
 * 5. When a desktop application requires on‑the‑fly conversion of user‑uploaded EMF files to JPEG with a specific compression level to balance quality and file size.
 */
