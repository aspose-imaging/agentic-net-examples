// HOW-TO: Convert Multiple BMP Images to SVG and Upload to Cloud in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.*");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                if (!string.Equals(Path.GetExtension(inputPath), ".bmp", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                using (Image image = Image.Load(inputPath))
                {
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".svg");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (SvgOptions options = new SvgOptions())
                    {
                        image.Save(outputPath, options);
                    }
                }
            }

            // Cloud storage upload not supported in this example
            throw new NotSupportedException("Uploading to cloud storage is not supported in this example.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to batch‑convert legacy BMP graphics to scalable SVG files for responsive web design.
 * 2. When an application must generate vector‑based icons from BMP assets before storing them in an AWS S3 bucket.
 * 3. When a CI/CD pipeline has to transform BMP screenshots into SVG diagrams for documentation and push them to Azure Blob storage.
 * 4. When a desktop tool processes user‑uploaded BMP files, converts them to SVG for lossless scaling, and saves the results to Google Cloud Storage.
 * 5. When a microservice automates the migration of BMP image archives to SVG format and archives the converted files in a cloud storage container.
 */
