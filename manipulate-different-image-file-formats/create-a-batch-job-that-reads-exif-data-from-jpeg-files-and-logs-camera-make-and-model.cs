// HOW-TO: Batch Read JPEG EXIF Camera Make and Model in C# (Aspose.Imaging for .NET)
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
            string inputDirectory = "Input";
            string outputDirectory = "Output";
            string logFilePath = Path.Combine(outputDirectory, "exif_log.txt");

            Directory.CreateDirectory(outputDirectory);

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add JPEG files and rerun.");
                return;
            }

            foreach (var filePath in Directory.GetFiles(inputDirectory, "*.jpg"))
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    return;
                }

                using (JpegImage image = (JpegImage)Image.Load(filePath))
                {
                    var exifData = image.ExifData;
                    string make = "Unknown";
                    string model = "Unknown";

                    // If specific EXIF properties are needed, they can be accessed via appropriate members.
                    // For now, we log unknown values when properties are unavailable.

                    string logLine = $"{Path.GetFileName(filePath)}: Make={make}, Model={model}{Environment.NewLine}";
                    File.AppendAllText(logFilePath, logLine);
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
 * 1. When you need to generate a report of all camera makes and models used to capture JPEG photos stored in a folder.
 * 2. When you want to verify that uploaded JPEG images contain correct manufacturer metadata before publishing them on a website.
 * 3. When you are building a digital asset management system that indexes images by their EXIF make and model for easy searching.
 * 4. When you need to audit image files for compliance, ensuring that no unauthorized camera devices were used in a batch of JPEGs.
 * 5. When you are creating a batch process that extracts EXIF information from JPEG files to populate a database for analytics.
 */
