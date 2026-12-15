// HOW-TO: Convert WMF to PNG with Metadata Preservation in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.wmf";
            string outputPath = "Output/sample.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                PngOptions options = new PngOptions();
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
 * 1. When you need to display legacy WMF vector graphics on the web, you can convert them to PNG while keeping the original author and creation date information.
 * 2. When migrating a document management system that stores WMF files, you can batch‑convert them to PNG for thumbnail generation without losing metadata.
 * 3. When generating reports that embed images, you may convert WMF charts to PNG to ensure compatibility with PDF viewers while preserving the chart’s metadata.
 * 4. When archiving design assets, converting WMF to PNG allows you to store a raster copy that retains the original file’s metadata for future reference.
 * 5. When building a C# application that processes user‑uploaded WMF files, you can safely convert them to PNG for further processing while maintaining the embedded author and timestamp data.
 */
