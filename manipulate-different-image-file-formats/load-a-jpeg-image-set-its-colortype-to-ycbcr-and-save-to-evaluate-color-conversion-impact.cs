// HOW-TO: Load JPEG Image and Save with Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input\\image.jpg";
            string outputPath = "Output\\converted.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (JpegImage image = (JpegImage)Image.Load(inputPath))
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
 * 1. When you need to programmatically open a JPEG file, validate its existence, and re‑save it to a new location using Aspose.Imaging in a C# application.
 * 2. When you want to ensure a JPEG image can be loaded without errors before performing further processing such as resizing or watermarking.
 * 3. When you are building a file‑conversion service that copies JPEGs to an output folder while preserving original compression settings.
 * 4. When you need to create a reliable fallback routine that logs missing source files and gracefully aborts the image‑handling workflow.
 * 5. When you are testing the Aspose.Imaging JPEG decoder by loading an image and immediately saving it to confirm round‑trip fidelity.
 */
