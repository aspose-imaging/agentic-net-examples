// HOW-TO: Crop A Specific Area Of An EMF File And Export To JPEG Using C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Emf;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output\\cropped.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image img = Image.Load(inputPath))
            {
                EmfImage emfImage = img as EmfImage;
                if (emfImage == null)
                {
                    Console.Error.WriteLine("Loaded image is not an EMF file.");
                    return;
                }

                var rect = new Rectangle(10, 10, 200, 200);
                emfImage.Crop(rect);

                var jpegOptions = new JpegOptions();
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
 * 1. When you need to extract a portion of a vector‑based EMF diagram and deliver it as a lightweight JPEG for web preview.
 * 2. When generating thumbnails of selected regions from EMF reports to embed in email summaries.
 * 3. When converting cropped sections of legacy Windows Metafile graphics into JPEG for inclusion in PDF documents.
 * 4. When automating batch processing of EMF assets to create region‑specific JPEG assets for mobile applications.
 * 5. When isolating a logo or symbol from an EMF file and saving it as a JPEG for use in marketing materials.
 */
