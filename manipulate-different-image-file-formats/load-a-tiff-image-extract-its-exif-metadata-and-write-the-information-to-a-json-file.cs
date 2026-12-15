// HOW-TO: Extract TIFF Exif Metadata and Save as JSON in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.Tiff;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output\\metadata.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                TiffImage tiff = image as TiffImage;
                if (tiff == null)
                {
                    Console.Error.WriteLine("Loaded image is not a TIFF.");
                    return;
                }

                var exifData = tiff.ExifData;
                string json;
                if (exifData != null)
                {
                    string escaped = exifData.ToString()
                        .Replace("\\", "\\\\")
                        .Replace("\"", "\\\"");
                    json = $"{{\"ExifData\":\"{escaped}\"}}";
                }
                else
                {
                    json = "{}";
                }

                File.WriteAllText(outputPath, json);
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
 * 1. When you need to read camera or scanner EXIF tags from a TIFF file and store them in a JSON document for downstream analysis.
 * 2. When a digital asset management system must catalog TIFF images by their metadata and requires a C# routine to export the EXIF information.
 * 3. When a web service receives TIFF uploads and you must serialize their EXIF data to JSON for logging or API responses.
 * 4. When building a batch processing tool that validates TIFF files and records their metadata in a structured JSON file for compliance reporting.
 * 5. When integrating Aspose.Imaging into a C# application to extract TIFF EXIF details and share them with other components that consume JSON configuration files.
 */
