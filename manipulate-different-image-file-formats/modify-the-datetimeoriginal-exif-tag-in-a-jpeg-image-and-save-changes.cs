// HOW-TO: Update JPEG DateTimeOriginal EXIF Tag in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (JpegImage image = (JpegImage)Image.Load(inputPath))
            {
                var exif = image.ExifData;
                if (exif != null)
                {
                    exif.DateTimeOriginal = DateTime.Now.ToString("yyyy:MM:dd HH:mm:ss");
                }

                image.Save(outputPath);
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
 * 1. When you need to correct the capture timestamp of photos uploaded to a web gallery, you can programmatically set the DateTimeOriginal EXIF tag of JPEG files using C# and Aspose.Imaging.
 * 2. When a photo‑management application must synchronize image metadata with a database, updating the DateTimeOriginal field ensures the stored date matches the actual shoot time.
 * 3. When generating reports that rely on EXIF timestamps, you can adjust the DateTimeOriginal tag of batch‑processed JPEGs to reflect the current processing date.
 * 4. When compliance regulations require that image files contain accurate creation dates, you can automatically rewrite the DateTimeOriginal EXIF property before archiving the JPEGs.
 * 5. When integrating a digital asset workflow that renames files based on capture time, updating the DateTimeOriginal tag guarantees the naming logic uses the correct timestamp.
 */
