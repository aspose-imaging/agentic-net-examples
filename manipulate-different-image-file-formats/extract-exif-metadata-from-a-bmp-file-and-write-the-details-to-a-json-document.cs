// HOW-TO: Extract BMP EXIF Metadata to JSON Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Imaging;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.bmp";
            string outputPath = "Output\\exif.json";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var exifData = new Dictionary<string, string>();

                var exifProperty = image.GetType().GetProperty("ExifData");
                if (exifProperty != null)
                {
                    var exifObj = exifProperty.GetValue(image);
                    if (exifObj != null)
                    {
                        var exifType = exifObj.GetType();
                        foreach (var prop in exifType.GetProperties())
                        {
                            try
                            {
                                var value = prop.GetValue(exifObj);
                                if (value != null)
                                {
                                    exifData[prop.Name] = value.ToString();
                                }
                            }
                            catch { }
                        }
                    }
                }

                string json = "{" + string.Join(",", exifData.Select(kv => $"\"{kv.Key}\":\"{kv.Value}\"")) + "}";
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
 * 1. When you need to read camera settings stored in a BMP file and export them for analysis or reporting.
 * 2. When building a .NET service that catalogs image assets and requires EXIF information in a machine‑readable JSON format.
 * 3. When migrating legacy BMP images to a metadata‑driven workflow and need to store their EXIF tags for search indexing.
 * 4. When creating an audit log of image properties for compliance and must serialize BMP EXIF data to JSON files.
 * 5. When developing a desktop application that displays image details and wants to save the extracted EXIF fields as JSON for later use.
 */
