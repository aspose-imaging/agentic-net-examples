// HOW-TO: Add a JPEG Compressed RGB Frame to an Existing TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tif";
            string outputPath = "output/output.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage tiff = (TiffImage)Image.Load(inputPath))
            {
                // Prepare options for the new frame with custom photometric and JPEG compression
                TiffOptions frameOptions = new TiffOptions(TiffExpectedFormat.Default);
                frameOptions.Photometric = TiffPhotometrics.Rgb;
                frameOptions.Compression = TiffCompressions.Jpeg;

                // Use dimensions of the first frame for the new frame
                int width = tiff.ActiveFrame.Width;
                int height = tiff.ActiveFrame.Height;

                // Create a new blank frame with the specified options
                TiffFrame newFrame = new TiffFrame(frameOptions, width, height);

                // Add the new frame to the TIFF image
                tiff.AddFrame(newFrame);

                // Save the updated TIFF image
                tiff.Save(outputPath);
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
 * 1. When you need to append a new high‑quality RGB page to a multi‑page TIFF while keeping file size low by using JPEG compression.
 * 2. When converting scanned documents into a TIFF archive and want each added page to use the RGB photometric interpretation for accurate color reproduction.
 * 3. When building a medical imaging workflow that stores additional image slices in a TIFF file with JPEG compression to meet storage constraints.
 * 4. When creating a digital asset pipeline that merges generated graphics into an existing TIFF and requires consistent photometric settings across all frames.
 * 5. When developing a C# application that updates legacy TIFF files by inserting new frames without re‑encoding the whole file, using Aspose.Imaging to handle the JPEG compression automatically.
 */
