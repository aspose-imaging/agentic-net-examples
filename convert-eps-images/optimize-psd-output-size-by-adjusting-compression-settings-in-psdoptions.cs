// HOW-TO: How To Reduce PSD File Size Using RLE Compression In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Psd;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.png";
            string outputPath = "Output/optimized.psd";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var psdOptions = new PsdOptions
                {
                    CompressionMethod = CompressionMethod.RLE
                };

                image.Save(outputPath, psdOptions);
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
 * 1. When you need to convert high‑resolution PNG assets to PSD for Photoshop workflows while keeping the file size low.
 * 2. When you are building a web service that generates layered PSD files from user‑uploaded images and must minimize bandwidth usage.
 * 3. When you automate batch processing of design assets and want each PSD to use RLE compression to fit within storage quotas.
 * 4. When you integrate Aspose.Imaging into a C# application that prepares PSD files for printing and need faster file transfers.
 * 5. When you develop a desktop tool that exports PNG screenshots as PSD files with optimized compression for archival purposes.
 */
