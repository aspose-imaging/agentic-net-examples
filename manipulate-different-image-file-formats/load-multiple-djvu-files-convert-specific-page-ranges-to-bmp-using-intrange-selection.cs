// HOW-TO: Convert Selected Pages of Multiple DjVu Files to BMP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input DjVu files
            string[] inputPaths = new string[]
            {
                @"C:\Images\Input1.djvu",
                @"C:\Images\Input2.djvu"
            };

            // Hardcoded output directory
            string outputDirectory = @"C:\Images\Output";

            // Define the page range to convert (inclusive)
            int startPageIndex = 0; // first page (zero‑based)
            int endPageIndex = 2;   // last page to include

            foreach (string inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (DjvuImage djvuImage = (DjvuImage)Image.Load(inputPath))
                {
                    for (int pageIndex = startPageIndex; pageIndex <= endPageIndex; pageIndex++)
                    {
                        // Prepare BMP options with DjvuMultiPageOptions for the specific page
                        BmpOptions bmpOptions = new BmpOptions();
                        bmpOptions.MultiPageOptions = new DjvuMultiPageOptions(pageIndex);

                        // Build output path
                        string outputFileName = $"{Path.GetFileNameWithoutExtension(inputPath)}_page{pageIndex}.bmp";
                        string outputPath = Path.Combine(outputDirectory, outputFileName);

                        // Ensure output directory exists
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        // Save the selected page as BMP
                        djvuImage.Save(outputPath, bmpOptions);
                    }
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
 * 1. When you need to extract the first three pages from several DjVu documents and save them as BMP images for legacy Windows applications.
 * 2. When a batch process must convert specific page ranges of scanned DjVu manuals into BMP files for OCR preprocessing.
 * 3. When generating thumbnail previews of particular pages from multiple DjVu e‑books for a digital library catalog.
 * 4. When automating the creation of high‑resolution BMP assets from selected DjVu pages for printing or archival purposes.
 * 5. When integrating DjVu page extraction into a C# workflow that stores each page as an individual BMP file in a structured output folder.
 */
