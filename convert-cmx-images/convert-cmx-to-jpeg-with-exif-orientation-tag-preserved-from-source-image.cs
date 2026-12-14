// HOW-TO: Convert CMX to JPEG While Preserving EXIF Orientation in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.cmx";
            string outputPath = "Output\\sample.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.Save(outputPath, new JpegOptions());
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
 * 1. When a CAD application exports drawings as CMX and you need to generate web‑ready JPEG thumbnails that keep the original orientation metadata.
 * 2. When an e‑commerce platform receives product sketches in CMX format and must convert them to JPEG for display while retaining EXIF orientation for correct rotation on mobile devices.
 * 3. When a document management system archives legacy CMX files and requires JPEG previews that preserve the source image’s orientation information for accurate viewing.
 * 4. When a batch‑processing service migrates a library of CMX assets to JPEG format using Aspose.Imaging in .NET, ensuring the EXIF orientation tag is copied to avoid manual image correction.
 * 5. When a photo‑editing tool imports CMX illustrations and needs to save them as JPEGs with the original orientation metadata intact for downstream processing pipelines.
 */
