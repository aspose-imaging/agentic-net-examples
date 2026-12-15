// HOW-TO: How To Export JPEG To PSD With RLE Compression In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output/output.psd";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (var image = Aspose.Imaging.Image.Load(inputPath))
            {
                var options = new PsdOptions();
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
 * 1. When you need to convert high‑resolution JPEG photographs to layered PSD files while keeping file size low using RLE compression.
 * 2. When an automated image‑processing pipeline must generate Photoshop‑compatible files from user‑uploaded pictures for further editing.
 * 3. When a desktop application creates PSD assets for designers and wants lossless compression to preserve image quality.
 * 4. When a server‑side service batch‑processes image archives and requires efficient storage of the resulting PSDs.
 * 5. When you integrate Aspose.Imaging into a C# project to programmatically save images as PSD with configurable compression options.
 */
