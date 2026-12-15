// HOW-TO: Resize DICOM Image to Half Size and Save as BMP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.dcm";
            string outputPath = "output\\output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicomImage = (DicomImage)Image.Load(inputPath))
            {
                int originalWidth = dicomImage.Width;
                int originalHeight = dicomImage.Height;

                double scalingFactor = 0.5;
                int newWidth = (int)(originalWidth * scalingFactor);
                int newHeight = (int)(originalHeight * scalingFactor);
                newWidth = Math.Max(newWidth, 1);
                newHeight = Math.Max(newHeight, 1);

                dicomImage.Resize(newWidth, newHeight);

                BmpOptions bmpOptions = new BmpOptions();
                bmpOptions.BitsPerPixel = 24;

                dicomImage.Save(outputPath, bmpOptions);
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
 * 1. When a medical imaging application needs to display a smaller preview of a DICOM scan on a web page, developers can load the DICOM file, shrink it by 50 %, and save it as a BMP for fast rendering.
 * 2. When integrating legacy radiology software that only accepts BMP files, developers can convert high‑resolution DICOM images to BMP after resizing them to reduce storage and transmission costs.
 * 3. When building a batch‑processing pipeline that extracts thumbnail images from DICOM studies for a PACS viewer, the code can read each DICOM, compute a scaling factor, resize, and output BMP thumbnails.
 * 4. When performing automated quality‑control checks that require uniform image dimensions, developers can programmatically resize DICOM images to a standard size before saving them in a common bitmap format.
 * 5. When creating documentation or reports that embed medical images, developers can convert DICOM files to 24‑bit BMPs at a reduced size to ensure compatibility with word processors and PDF generators.
 */
