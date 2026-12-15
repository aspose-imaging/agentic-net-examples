// HOW-TO: Convert Multiple EPS Files to PDF in Parallel Using C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace EpsToPdfConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputDirectory = "input";
                string outputDirectory = "output";

                // Get all EPS files in the input directory
                string[] epsFiles = Directory.GetFiles(inputDirectory, "*.eps");

                // Process files in parallel
                Parallel.ForEach(epsFiles, epsPath =>
                {
                    // Verify input file exists
                    if (!File.Exists(epsPath))
                    {
                        Console.Error.WriteLine($"File not found: {epsPath}");
                        return;
                    }

                    // Determine output PDF path
                    string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(epsPath) + ".pdf");

                    // Ensure output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load EPS and save as PDF
                    using (Image image = Image.Load(epsPath))
                    {
                        var pdfOptions = new PdfOptions();
                        // Example: set PDF compliance if needed
                        // pdfOptions.Compliance = PdfComplianceVersion.PdfA1b;

                        image.Save(outputPath, pdfOptions);
                    }

                    Console.WriteLine($"Converted: {epsPath} -> {outputPath}");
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
 * 1. When a batch of vector EPS artwork needs to be turned into PDF documents quickly for printing or archiving.
 * 2. When an automated build pipeline must generate PDF reports from EPS diagrams without slowing down the process.
 * 3. When a web service receives many EPS uploads and must deliver PDF previews to users concurrently.
 * 4. When a desktop utility processes a large folder of EPS logos and saves them as PDFs for client delivery.
 * 5. When a migration script converts legacy EPS assets to PDF while utilizing multiple CPU cores to reduce conversion time.
 */
