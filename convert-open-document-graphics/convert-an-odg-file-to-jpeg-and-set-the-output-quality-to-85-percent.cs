// HOW-TO: Convert ODG to JPEG With Quality 85 In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace OdgToJpegConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.odg";
                string outputPath = "output.jpg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                using (Image image = Image.Load(inputPath))
                {
                    var jpegOptions = new JpegOptions
                    {
                        Quality = 85
                    };
                    image.Save(outputPath, jpegOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a developer needs to generate web‑ready JPEG previews of OpenDocument graphics (ODG) files with a specific compression level for faster page loads.
 * 2. When building a document‑management system that automatically converts user‑uploaded ODG drawings to JPEG thumbnails at 85 % quality for consistent visual representation.
 * 3. When creating a batch‑processing tool that processes a folder of ODG files and saves them as high‑quality JPEG images for archival or printing purposes.
 * 4. When integrating an ASP.NET API that receives ODG files and returns JPEG images with controlled quality to meet client‑side bandwidth constraints.
 * 5. When developing a desktop utility that validates the existence of an ODG file, converts it to JPEG, and ensures the output directory is created without manual intervention.
 */
