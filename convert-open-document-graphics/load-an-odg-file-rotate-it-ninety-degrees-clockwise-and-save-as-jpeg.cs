// HOW-TO: Rotate ODG file 90 degrees clockwise and convert to JPEG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.odg";
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                var jpegOptions = new JpegOptions();
                image.Save(outputPath, jpegOptions);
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
 * 1. When a developer needs to display an OpenDocument graphics (ODG) diagram correctly in a web gallery, they can rotate it 90 degrees clockwise and save it as a JPEG thumbnail using Aspose.Imaging for .NET.
 * 2. When an automated report generator must embed rotated ODG charts into PDF or email attachments, the code can re‑orient the image and convert it to JPEG for universal compatibility.
 * 3. When a batch‑processing service processes user‑uploaded ODG files and stores them as JPEGs for faster loading on mobile devices, the rotation step ensures the orientation matches the original layout.
 * 4. When a document‑management system migrates legacy ODG assets to a JPEG archive and needs to correct orientation after scanning, this snippet provides a simple C# solution.
 * 5. When a content‑management workflow requires converting rotated ODG illustrations into JPEGs for SEO‑friendly image indexing, the code handles the rotation and format conversion in one step.
 */
