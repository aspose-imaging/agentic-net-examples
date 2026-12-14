// HOW-TO: Convert EPS to PSD with RLE Compression in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Psd;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.eps";
            string outputPath = "Output/sample.psd";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image epsImage = Image.Load(inputPath))
            {
                using (PsdOptions psdOptions = new PsdOptions())
                {
                    psdOptions.CompressionMethod = CompressionMethod.RLE;
                    psdOptions.Source = new FileCreateSource(outputPath, false);
                    epsImage.Save(outputPath, psdOptions);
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
 * 1. When a designer needs to import vector EPS artwork into a Photoshop project and wants the PSD saved with RLE compression to keep file size low without losing quality.
 * 2. When a printing pipeline requires converting EPS logos to PSD files while preserving transparency and using lossless compression for reliable color reproduction.
 * 3. When a batch‑processing tool must convert a folder of EPS illustrations to PSD format in C# and apply RLE compression to reduce storage costs on a server.
 * 4. When an archival system stores source EPS files as PSDs with RLE compression to ensure quick preview generation while maintaining the original image fidelity.
 * 5. When a C# application integrates with Aspose.Imaging to transform EPS graphics into PSDs for further editing in Photoshop, using RLE compression to balance quality and file size.
 */
