// HOW-TO: Extract Pages from Multi‑Page TIFF and Save as JPEG with Quality 80 in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input/multipage.tif";
            string outputDirectory = "output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure the output directory exists
            Directory.CreateDirectory(outputDirectory);

            using (TiffImage tiffImage = (TiffImage)Image.Load(inputPath))
            {
                int pageIndex = 0;
                foreach (TiffFrame frame in tiffImage.Frames)
                {
                    pageIndex++;
                    string outputPath = Path.Combine(outputDirectory, $"page_{pageIndex}.jpg");

                    // Ensure the directory for the output file exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    JpegOptions jpegOptions = new JpegOptions
                    {
                        Quality = 80
                    };

                    frame.Save(outputPath, jpegOptions);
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
 * 1. When you need to split a scanned multi‑page TIFF document into individual JPEG images for web preview.
 * 2. When you want to generate lower‑size JPEG thumbnails from each page of a multi‑page TIFF for a mobile app.
 * 3. When a batch process must convert each frame of a TIFF fax archive to JPEG with a specific quality setting.
 * 4. When you are preparing separate JPEG files from a multi‑page medical imaging TIFF for integration with a reporting system.
 * 5. When you need to automate extraction of TIFF pages to JPEGs for archival or OCR preprocessing in a C# application.
 */
