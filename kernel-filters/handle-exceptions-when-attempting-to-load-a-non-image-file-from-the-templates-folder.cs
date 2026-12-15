// HOW-TO: Handle Non‑Image File Load Errors and Save as TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "templates/nonimage.txt";
            string outputPath = "output/result.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Image image;
            try
            {
                image = Image.Load(inputPath);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to load image: {ex.Message}");
                return;
            }

            if (image is TiffImage tiffImage)
            {
                tiffImage.Save(outputPath);
            }
            else
            {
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
 * 1. When a developer needs to load a user‑supplied file that may not be an image and wants to catch the load exception to prevent the application from crashing.
 * 2. When converting files from a templates folder to a standard TIFF format while automatically skipping non‑image files and reporting the failure.
 * 3. When building a batch image‑processing job that reads files, validates they are images using Aspose.Imaging, and saves the output to a designated directory.
 * 4. When creating an upload service that must verify incoming files are supported image types before converting them to TIFF in C#.
 * 5. When debugging an image conversion workflow and requiring clear error messages for missing files or unsupported formats.
 */
