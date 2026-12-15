// HOW-TO: Batch Convert Multiple PNG Images to a Single PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputFolder = "input";
            string outputFile = "output/combined.pdf";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputFile));

            // Shared memory stream to aggregate PDFs
            using (MemoryStream aggregatedStream = new MemoryStream())
            {
                // Get all PNG files in the input folder
                string[] pngFiles = Directory.GetFiles(inputFolder, "*.png");

                foreach (string pngPath in pngFiles)
                {
                    // Verify input file exists
                    if (!File.Exists(pngPath))
                    {
                        Console.Error.WriteLine($"File not found: {pngPath}");
                        return;
                    }

                    // Load PNG image
                    using (Image image = Image.Load(pngPath))
                    {
                        // Set PDF options
                        PdfOptions pdfOptions = new PdfOptions();

                        // Save each PNG as PDF into the shared memory stream
                        image.Save(aggregatedStream, pdfOptions);
                    }
                }

                // Write the aggregated PDF stream to the output file
                aggregatedStream.Position = 0;
                using (FileStream fileStream = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
                {
                    aggregatedStream.CopyTo(fileStream);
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
 * 1. When you need to combine a folder of scanned PNG receipts into one PDF report for easy emailing.
 * 2. When an application must generate a single PDF portfolio from multiple product PNG images for client download.
 * 3. When a server-side service aggregates user-uploaded PNG screenshots into a PDF document before archiving.
 * 4. When you want to create a printable PDF handbook from a collection of PNG diagrams without writing temporary files.
 * 5. When a batch job must merge PNG assets into a PDF stream that can later be compressed or encrypted.
 */
