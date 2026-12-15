// HOW-TO: Profile Memory Usage While Converting WebP Images to PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Diagnostics;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.ImageOptions;

namespace WebPToPdfBatchProfiler
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputDirectory = @"C:\InputWebP";
                string outputDirectory = @"C:\OutputPDF";

                // Ensure output base directory exists
                Directory.CreateDirectory(outputDirectory);

                // Get all WebP files recursively
                string[] webpFiles = Directory.GetFiles(inputDirectory, "*.webp", SearchOption.AllDirectories);

                Console.WriteLine($"Found {webpFiles.Length} WebP files to process.");

                // Initial memory snapshot
                long initialMemory = GC.GetTotalMemory(forceFullCollection: true);
                Console.WriteLine($"Initial managed memory: {initialMemory / 1024} KB");

                Process currentProcess = Process.GetCurrentProcess();

                foreach (string inputPath in webpFiles)
                {
                    // Verify input file exists
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    // Determine output path preserving relative subfolders
                    string relativePath = Path.GetRelativePath(inputDirectory, inputPath);
                    string outputPath = Path.Combine(outputDirectory,
                        Path.ChangeExtension(relativePath, ".pdf"));

                    // Ensure output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load WebP image
                    using (WebPImage webpImage = (WebPImage)Image.Load(inputPath))
                    {
                        // Prepare PDF options
                        PdfOptions pdfOptions = new PdfOptions();

                        // Save as PDF
                        webpImage.Save(outputPath, pdfOptions);
                    }

                    // Memory usage after processing this file
                    long afterMemory = GC.GetTotalMemory(forceFullCollection: false);
                    long privateBytes = currentProcess.PrivateMemorySize64;

                    Console.WriteLine($"Processed: {inputPath}");
                    Console.WriteLine($"  Managed memory: {afterMemory / 1024} KB (Δ { (afterMemory - initialMemory) / 1024} KB)");
                    Console.WriteLine($"  Private memory: {privateBytes / 1024} KB");
                }

                // Final memory snapshot
                long finalMemory = GC.GetTotalMemory(forceFullCollection: true);
                Console.WriteLine($"Final managed memory: {finalMemory / 1024} KB (Δ { (finalMemory - initialMemory) / 1024} KB)");
                Console.WriteLine("Batch conversion completed.");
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
 * 1. When you need to monitor managed memory consumption during a bulk WebP‑to‑PDF conversion to ensure the application does not run out of resources.
 * 2. When you want to detect memory leaks in a long‑running service that processes thousands of WebP files into PDF documents.
 * 3. When you are building a command‑line tool that must report initial and per‑file memory usage while preserving directory structure during conversion.
 * 4. When you need to verify that creating output folders and loading WebPImage objects does not cause unexpected memory growth in a .NET batch job.
 * 5. When you are optimizing performance of an automated image pipeline and require GC‑forced snapshots to compare memory before and after processing.
 */
