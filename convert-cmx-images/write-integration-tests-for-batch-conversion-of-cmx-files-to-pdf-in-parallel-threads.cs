// HOW-TO: Parallel Batch Convert CMX Files To PDF In C# With Aspose.Imaging (Aspose.Imaging for .NET)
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

namespace CmXToPdfBatchIntegrationTest
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output paths
                string[] inputPaths = new[]
                {
                    "TestData/input1.cmx",
                    "TestData/input2.cmx",
                    "TestData/input3.cmx"
                };
                string outputDirectory = "TestOutput";

                // Ensure output directory exists
                Directory.CreateDirectory(outputDirectory);

                // Perform parallel conversion
                Parallel.ForEach(inputPaths, inputPath =>
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string outputPath = Path.Combine(outputDirectory,
                        Path.GetFileNameWithoutExtension(inputPath) + ".pdf");

                    // Ensure the directory for the output file exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        image.Save(outputPath, new PdfOptions());
                    }
                });

                // Verify results
                bool allSuccessful = true;
                foreach (string inputPath in inputPaths)
                {
                    string expectedOutput = Path.Combine(outputDirectory,
                        Path.GetFileNameWithoutExtension(inputPath) + ".pdf");

                    if (!File.Exists(expectedOutput))
                    {
                        Console.Error.WriteLine($"Conversion failed, output not found: {expectedOutput}");
                        allSuccessful = false;
                        continue;
                    }

                    FileInfo info = new FileInfo(expectedOutput);
                    if (info.Length == 0)
                    {
                        Console.Error.WriteLine($"Conversion produced empty file: {expectedOutput}");
                        allSuccessful = false;
                    }
                }

                if (allSuccessful)
                {
                    Console.WriteLine("All CMX files were successfully converted to PDF.");
                }
                else
                {
                    Console.Error.WriteLine("One or more conversions failed.");
                }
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
 * 1. When you need to automatically convert multiple CorelDRAW CMX drawings to PDF for archiving or sharing, using a single C# program.
 * 2. When you want to speed up large‑scale CMX‑to‑PDF conversions by processing files concurrently on multi‑core servers.
 * 3. When you must ensure that each converted PDF is saved to a specific output folder and verify its existence after conversion.
 * 4. When you are writing integration tests that validate Aspose.Imaging’s ability to load CMX images and export them as PDF documents.
 * 5. When you require a reliable way to handle missing input files gracefully while continuing batch processing in a .NET application.
 */
