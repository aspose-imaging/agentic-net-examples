// HOW-TO: Rotate DICOM Image 90 Degrees Clockwise and Save as GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.dcm";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (DicomImage image = (DicomImage)Image.Load(inputPath))
            {
                image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                image.Save(outputPath, new GifOptions());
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
 * 1. When a medical imaging viewer needs to show a DICOM scan as a GIF after rotating it to the correct orientation for web display.
 * 2. When converting radiology DICOM files to a web‑compatible GIF format while applying a 90‑degree clockwise rotation for consistent presentation.
 * 3. When generating thumbnail GIFs from DICOM images for a patient portal that only supports GIF thumbnails and requires proper orientation.
 * 4. When preprocessing DICOM images for a machine‑learning model that expects GIF inputs rotated uniformly by 90 degrees.
 * 5. When automating batch processing of DICOM studies to create rotated GIFs for archival reports or presentations.
 */
