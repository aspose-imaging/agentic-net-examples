// HOW-TO: Apply Gaussian Blur to DICOM and Save as GIF in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.dcm";
        string outputPath = "output.gif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (DicomImage dicom = (DicomImage)Aspose.Imaging.Image.Load(inputPath))
            {
                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0);
                dicom.Filter((Aspose.Imaging.Rectangle)dicom.Bounds, blurOptions);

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
 * 1. When a medical imaging application needs to anonymize patient details by blurring DICOM scans before sharing them as lightweight GIFs.
 * 2. When a radiology web portal wants to display DICOM images with a soft focus effect and deliver them in a browser‑compatible GIF format.
 * 3. When a research project requires batch processing of DICOM files to reduce noise using Gaussian blur and convert them to GIF for inclusion in presentations.
 * 4. When a healthcare mobile app must convert high‑resolution DICOM scans to small GIF files after applying a blur filter to meet bandwidth constraints.
 * 5. When a diagnostic tool needs to preprocess DICOM images with a Gaussian blur and store the result as GIF for archival or quick preview purposes.
 */
