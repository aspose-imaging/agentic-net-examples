// HOW-TO: Batch Convert TIFF Images to Lossless WebP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;

namespace BatchConvertTiffToWebp
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = "C:\\Images\\TiffInput";
                string outputDirectory = "C:\\Images\\WebpOutput";

                string[] tiffFiles = Directory.GetFiles(inputDirectory, "*.tif");
                string[] tiffFilesAlt = Directory.GetFiles(inputDirectory, "*.tiff");
                string[] allFiles = new string[tiffFiles.Length + tiffFilesAlt.Length];
                tiffFiles.CopyTo(allFiles, 0);
                tiffFilesAlt.CopyTo(allFiles, tiffFiles.Length);

                foreach (string inputPath in allFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string fileName = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputDirectory, fileName + ".webp");

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        WebPOptions options = new WebPOptions
                        {
                            Lossless = true
                        };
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to shrink a large collection of high‑resolution TIFF scans for web delivery while keeping exact visual quality, you can batch convert them to lossless WebP using C# and Aspose.Imaging.
 * 2. When a document management system stores scanned pages as TIFF files and you want to generate smaller, web‑friendly copies without losing detail, this code creates WebP files with the original filenames.
 * 3. When automating a nightly job that processes newly uploaded TIFF assets and prepares them for a mobile app, you can use this routine to convert each file to lossless WebP in a target folder.
 * 4. When migrating an archive of medical imaging TIFFs to a format supported by modern browsers, the script preserves the original naming while converting each image to lossless WebP via Aspose.Imaging.
 * 5. When building a C# utility that must handle both .tif and .tiff extensions and output matching WebP files for a content‑delivery pipeline, this example shows the required file‑system and image‑conversion steps.
 */
