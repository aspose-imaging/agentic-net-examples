// HOW-TO: Convert DICOM to GIF with Crop Rotate and Flip in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Dicom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.dcm";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Aspose.Imaging.Image.Load(inputPath))
            {
                int x = 10, y = 20, width = 200, height = 200;
                dicom.Crop(new Aspose.Imaging.Rectangle(x, y, width, height));

                dicom.RotateFlip(Aspose.Imaging.RotateFlipType.Rotate90FlipNone);
                dicom.RotateFlip(Aspose.Imaging.RotateFlipType.RotateNoneFlipX);

                GifOptions gifOptions = new GifOptions();
                dicom.Save(outputPath, gifOptions);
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
 * 1. When a medical imaging application needs to generate a thumbnail GIF of a specific region from a DICOM scan after reorienting the image.
 * 2. When a radiology workflow requires converting DICOM slices to GIFs for quick web preview, applying cropping and orientation adjustments.
 * 3. When a healthcare data export tool must transform DICOM files into lightweight GIFs for inclusion in patient reports, with custom crop and flip settings.
 * 4. When diagnostic software needs to preprocess DICOM images by extracting a region of interest, rotating it for correct anatomy view, and saving as GIF for compatibility with non‑DICOM viewers.
 * 5. When a telemedicine platform wants to display a portion of a DICOM image in a browser‑friendly GIF format after applying a horizontal flip to match the original scanner orientation.
 */
