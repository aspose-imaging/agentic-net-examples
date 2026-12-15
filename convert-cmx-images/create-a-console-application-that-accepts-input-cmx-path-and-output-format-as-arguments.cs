// HOW-TO: Convert CMX to PNG JPG TIFF or PDF from Command Line in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Default paths (hardcoded literals)
            string inputPath = "Input\\sample.cmx";
            string outputPath = "Output\\sample.png";

            // Override with arguments (no validation)
            inputPath = args[0];
            string format = args[1];
            outputPath = Path.Combine("Output", $"output.{format}");

            // Input file existence check
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load CMX image
            using (Image image = Image.Load(inputPath))
            {
                // Determine output options based on format
                ImageOptionsBase options;
                string fmt = format.ToLowerInvariant();
                if (fmt == "png")
                {
                    options = new PngOptions();
                }
                else if (fmt == "jpg" || fmt == "jpeg")
                {
                    options = new JpegOptions();
                }
                else if (fmt == "tiff" || fmt == "tif")
                {
                    options = new TiffOptions(TiffExpectedFormat.Default);
                }
                else if (fmt == "pdf")
                {
                    options = new PdfOptions
                    {
                        PdfDocumentInfo = new PdfDocumentInfo()
                    };
                }
                else
                {
                    // Unsupported format, fallback to JPEG
                    options = new JpegOptions();
                }

                // Save the image in the desired format
                using (options as IDisposable)
                {
                    image.Save(outputPath, options);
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
 * 1. When a developer needs to batch‑convert legacy CorelDRAW CMX files to modern image formats in an automated build pipeline.
 * 2. When an application must generate thumbnails or previews of CMX drawings for a web gallery using a simple console tool.
 * 3. When a migration script has to transform CMX assets into PDF documents for archival or printing purposes.
 * 4. When a CI/CD process requires converting CMX files to PNG, JPEG, or TIFF for inclusion in documentation or reports.
 * 5. When a developer wants to provide end‑users a command‑line utility to choose the desired output format for CMX conversion without a GUI.
 */
