// HOW-TO: Recover Corrupted TIFF Using Consistent Recovery Mode in C# (Aspose.Imaging for .NET)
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
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output/recovered.tif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image image = Image.Load(inputPath, new LoadOptions
            {
                DataRecoveryMode = DataRecoveryMode.ConsistentRecover,
                DataBackgroundColor = Color.White
            }))
            {
                using (TiffImage tiff = (TiffImage)image)
                {
                    // Further processing can be added here
                    tiff.Save(outputPath);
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
 * 1. When a scanned TIFF file is damaged and you need to restore it before performing image analysis in a .NET application.
 * 2. When you want to automatically fix corrupted multi‑page TIFF documents during a batch import process.
 * 3. When you need to load a partially unreadable TIFF, replace missing pixels with a white background, and save a clean version for archival.
 * 4. When integrating legacy medical imaging data that may contain errors and you must recover the image for display in a C# viewer.
 * 5. When building an automated workflow that validates incoming TIFF files and recovers them with Aspose.Imaging before applying further processing such as OCR or compression.
 */
