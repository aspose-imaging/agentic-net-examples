// HOW-TO: Convert EPS to PSD with RLE Compression Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
            string inputPath = Path.Combine("Input", "sample.eps");
            string outputPath = Path.Combine("Output", "sample.psd");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            using (PsdOptions options = new PsdOptions())
            {
                options.CompressionMethod = CompressionMethod.RLE;
                image.Save(outputPath, options);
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
 * 1. When a graphic designer needs to preserve vector artwork from an EPS file while creating a layered PSD for Photoshop, this code converts the EPS to PSD and applies loss‑less RLE compression.
 * 2. When an automated publishing pipeline must batch‑process EPS logos into PSD files with smaller file size for faster web uploads, the example shows how to set the compression method in C#.
 * 3. When a .NET application integrates with a digital asset management system and requires converting client‑supplied EPS files to PSD format with consistent compression for archival, this snippet provides the necessary steps.
 * 4. When a print‑to‑screen workflow needs to generate Photoshop‑compatible files from EPS source files while ensuring the PSD uses RLE compression to maintain image quality, the code demonstrates the conversion process.
 * 5. When a developer is building a conversion service that receives EPS files via an API and returns PSD files with optimized storage, this example illustrates loading the EPS, configuring PsdOptions, and saving the compressed PSD in C#.
 */
