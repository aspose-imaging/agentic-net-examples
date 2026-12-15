// HOW-TO: Read JPEG EXIF Resolution and Save to Text File in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.txt";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir);

            using (JpegImage image = (JpegImage)Image.Load(inputPath))
            {
                var exif = image.ExifData;
                if (exif != null)
                {
                    string xRes = exif.XResolution?.ToString() ?? "0";
                    string yRes = exif.YResolution?.ToString() ?? "0";
                    string record = $"XResolution={xRes},YResolution={yRes}";
                    File.WriteAllText(outputPath, record);
                }
                else
                {
                    Console.Error.WriteLine("No EXIF data found.");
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
 * 1. When you need to extract the DPI values from uploaded JPEG photos to record them in a product catalog database.
 * 2. When a web service must validate image resolution before resizing or printing by reading EXIF XResolution and YResolution.
 * 3. When migrating legacy image metadata into a new system and you need to export JPEG resolution tags to a CSV or text file.
 * 4. When building a photo‑management app that logs each image’s original resolution for audit trails or compliance reporting.
 * 5. When creating a batch process that reads JPEG EXIF resolution data to generate metadata files for downstream image‑processing pipelines.
 */
