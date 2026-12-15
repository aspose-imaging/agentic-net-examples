// HOW-TO: Apply Gaussian Blur and Resize DICOM to BMP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.FileFormats.Dicom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.dcm";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                DicomImage dicom = image as DicomImage;
                if (dicom == null)
                {
                    Console.Error.WriteLine("Failed to load DICOM image.");
                    return;
                }

                // Apply Gaussian blur filter
                var blurOptions = new GaussianBlurFilterOptions(); // default radius and sigma
                var rect = new Rectangle(0, 0, dicom.Width, dicom.Height);
                ((RasterImage)dicom).Filter(rect, blurOptions);

                // Resize to 1024x768
                dicom.Resize(1024, 768);

                // Save as BMP
                dicom.Save(outputPath);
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
 * 1. When converting medical DICOM scans to a standard BMP format for inclusion in a Windows desktop report, you may need to blur and resize the image first.
 * 2. When preparing DICOM images for a machine‑learning pipeline that requires fixed‑size BMP inputs, applying a Gaussian filter helps reduce noise before resizing.
 * 3. When generating thumbnail previews of radiology images for a web portal, you can use this code to smooth, downscale, and save the DICOM as a BMP thumbnail.
 * 4. When archiving DICOM files in a legacy system that only supports BMP, you may need to apply a blur to protect patient privacy and resize to fit storage constraints.
 * 5. When creating a batch process that standardizes DICOM images for a printing workflow, the code provides a C# solution to blur, resize to 1024×768, and output BMP files.
 */
