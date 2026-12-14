// HOW-TO: Batch Convert CDR Files to JPG with Timestamped Filenames in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace CdrToJpgBatch
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = "C:\\InputCdr";
                string outputDirectory = "C:\\OutputJpg";

                Directory.CreateDirectory(outputDirectory);

                string[] cdrFiles = Directory.GetFiles(inputDirectory, "*.cdr", SearchOption.TopDirectoryOnly);
                foreach (string inputPath in cdrFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        continue;
                    }

                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string outputFileName = $"{fileNameWithoutExt}_{timestamp}.jpg";
                    string outputPath = Path.Combine(outputDirectory, outputFileName);

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        var options = new JpegOptions();
                        image.Save(outputPath, options);
                    }

                    Console.WriteLine($"Converted: {inputPath} -> {outputPath}");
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
 * 1. When you need to automatically convert a folder of CorelDRAW (CDR) drawings into JPEG images for web publishing.
 * 2. When you want each exported JPEG to include a unique timestamp in its filename to avoid overwriting previous versions.
 * 3. When you are building a C# backend service that processes incoming CDR files and stores them as JPGs in a separate output directory.
 * 4. When you must ensure the conversion runs safely even if some source files are missing, logging errors without stopping the batch.
 * 5. When you require a simple, code‑only solution using Aspose.Imaging to handle image loading and JPEG saving without external tools.
 */
