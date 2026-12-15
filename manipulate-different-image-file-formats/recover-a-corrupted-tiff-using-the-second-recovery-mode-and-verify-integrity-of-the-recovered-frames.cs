// HOW-TO: Recover Corrupted TIFF Using Consistent Recover Mode in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "corrupted.tif";
        string outputPath = "output/recovered.tif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var loadOptions = new LoadOptions
            {
                DataRecoveryMode = DataRecoveryMode.ConsistentRecover,
                DataBackgroundColor = Color.White
            };

            using (Image image = Image.Load(inputPath, loadOptions))
            {
                TiffImage tiff = image as TiffImage;
                if (tiff == null)
                {
                    Console.Error.WriteLine("Loaded image is not a TIFF.");
                    return;
                }

                int frameIndex = 0;
                foreach (TiffFrame frame in tiff.Frames)
                {
                    if (frame == null)
                    {
                        Console.Error.WriteLine($"Frame {frameIndex} is null.");
                    }
                    else if (frame.Width <= 0 || frame.Height <= 0)
                    {
                        Console.Error.WriteLine($"Frame {frameIndex} has invalid dimensions.");
                    }
                    frameIndex++;
                }

                tiff.Save(outputPath);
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
 * 1. When a document management system receives multi‑page TIFF files that may be partially corrupted, this Aspose.Imaging C# code can automatically recover the image data and keep the file usable.
 * 2. When migrating legacy archives of scanned TIFF images to a new platform, developers can use this snippet to repair broken files before importing them.
 * 3. When building a batch‑processing job that validates the integrity of each frame in a TIFF, the code checks for null frames and invalid dimensions after recovery.
 * 4. When integrating Aspose.Imaging into a C# application that receives TIFF uploads from scanners prone to transmission errors, the ConsistentRecover mode ensures the image can still be displayed.
 * 5. When creating an automated quality‑control pipeline for medical imaging TIFFs, the snippet recovers corrupted files and confirms that every frame has valid size.
 */
