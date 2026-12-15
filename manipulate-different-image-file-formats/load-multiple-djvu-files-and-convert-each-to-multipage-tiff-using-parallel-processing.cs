// HOW-TO: Convert Multiple DjVu Files to Multipage TIFF in Parallel C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff.Enums;

namespace DjvuToTiffConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = "C:\\InputDjvu";
                string outputDirectory = "C:\\OutputTiff";

                string[] inputFiles = Directory.GetFiles(inputDirectory, "*.djvu");

                Parallel.ForEach(inputFiles, djvuPath =>
                {
                    if (!File.Exists(djvuPath))
                    {
                        Console.Error.WriteLine($"File not found: {djvuPath}");
                        return;
                    }

                    string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(djvuPath) + ".tiff");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (DjvuImage image = (DjvuImage)Image.Load(djvuPath))
                    {
                        TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffJpegRgb);
                        tiffOptions.MultiPageOptions = new DjvuMultiPageOptions();
                        image.Save(outputPath, tiffOptions);
                    }
                });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a document management system needs to batch‑process scanned DjVu archives into searchable multipage TIFFs for archival storage, this code can perform the conversion quickly using parallel threads.
 * 2. If a legal firm receives large numbers of DjVu case files and must deliver them to courts in TIFF format, the parallel conversion reduces processing time and creates multipage TIFFs compatible with court systems.
 * 3. For a cloud‑based image‑processing service that ingests DjVu uploads and outputs TIFFs for downstream OCR pipelines, this snippet enables efficient bulk conversion on a Windows server.
 * 4. When building a desktop utility that lets users select a folder of DjVu ebooks and export them as multipage TIFFs for e‑reader compatibility, the parallel loop speeds up the operation for many files.
 * 5. In a migration project moving legacy DjVu assets to a TIFF‑based digital asset management platform, the code automates the batch conversion while preserving page order through DjvuMultiPageOptions.
 */
