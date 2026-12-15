// HOW-TO: Convert BMP Image To JPEG2000 And Get Output File Size In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output.jp2";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image bmp = Image.Load(inputPath))
            {
                Jpeg2000Options options = new Jpeg2000Options();
                bmp.Save(outputPath, options);
            }

            FileInfo info = new FileInfo(outputPath);
            Console.WriteLine($"Output file size: {info.Length} bytes");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to compress legacy BMP graphics into the high‑efficiency JPEG2000 format for web delivery while confirming the resulting file size.
 * 2. When a desktop application must batch‑convert scanned BMP documents to JP2 to reduce storage costs and log the compressed size.
 * 3. When integrating Aspose.Imaging into a C# service that receives BMP uploads and must store them as JPEG2000 with size validation before saving to a database.
 * 4. When performing automated testing of image conversion pipelines to ensure a BMP to JPEG2000 conversion produces files within expected size limits.
 * 5. When migrating an archival image repository from BMP to JPEG2000 and need a quick C# script to verify each converted file’s byte count.
 */
