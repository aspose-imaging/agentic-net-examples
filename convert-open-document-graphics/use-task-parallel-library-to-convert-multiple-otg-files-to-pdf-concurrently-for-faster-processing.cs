// HOW-TO: Convert Multiple OTG Images to PDF Concurrently Using C# Parallel.ForEach (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace OtgToPdfConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output file paths
                string[] inputPaths = new string[]
                {
                    "input1.otg",
                    "input2.otg",
                    "input3.otg"
                };

                string[] outputPaths = new string[]
                {
                    "output1.pdf",
                    "output2.pdf",
                    "output3.pdf"
                };

                // Ensure the arrays have the same length
                int count = Math.Min(inputPaths.Length, outputPaths.Length);

                Parallel.ForEach(Enumerable.Range(0, count), index =>
                {
                    string inputPath = inputPaths[index];
                    string outputPath = outputPaths[index];

                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    // Ensure output directory exists
                    string? outputDir = Path.GetDirectoryName(outputPath);
                    Directory.CreateDirectory(outputDir ?? ".");

                    // Load OTG image and save as PDF
                    using (Image image = Image.Load(inputPath))
                    {
                        image.Save(outputPath, new PdfOptions());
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
 * 1. When a web service needs to batch‑convert a large set of OTG design files to PDF reports faster by processing them in parallel.
 * 2. When an automated build pipeline must generate printable PDFs from OTG assets without slowing down the overall build time.
 * 3. When a desktop application allows users to select several OTG files and wants to render them as PDFs simultaneously to improve UI responsiveness.
 * 4. When a cloud function processes incoming OTG uploads and must quickly produce PDF previews for each file using multi‑core scaling.
 * 5. When a migration script moves legacy OTG graphics to a PDF archive and needs to speed up the conversion by leveraging the Task Parallel Library.
 */
