// HOW-TO: Save JPEG as Grayscale PSD Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Psd;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output/output.psd";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                PsdOptions options = new PsdOptions();
                options.ColorMode = ColorModes.Grayscale;
                image.Save(outputPath, options);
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
 * 1. When you need to convert color JPEG photographs to a monochrome PSD for printing on black‑and‑white presses.
 * 2. When preparing assets for a design workflow that requires grayscale PSD files to reduce file size and simplify layer editing.
 * 3. When creating archival copies of images in a PSD format that must retain only luminance information for compliance with legacy systems.
 * 4. When generating grayscale mockups from user‑uploaded photos in a web application that stores the results as PSD for further editing.
 * 5. When automating batch processing of product images to ensure all PSD outputs use a consistent grayscale color mode for consistent visual quality.
 */
