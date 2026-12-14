// HOW-TO: Convert PNG to JPEG with Quality 90 and Auto‑Create README in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.png";
            string outputPath = "Output/sample_converted.jpg";
            string readmePath = "Output/README.md";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(readmePath));

            using (Image image = Image.Load(inputPath))
            {
                using (JpegOptions jpegOptions = new JpegOptions())
                {
                    jpegOptions.Quality = 90;
                    image.Save(outputPath, jpegOptions);
                }
            }

            string readmeContent = @"# Image Conversion Guide

This README provides steps to convert a PNG image to JPEG using Aspose.Imaging for .NET.

## Steps
1. Ensure the input image exists at the path specified in the code (`Input/sample.png`).
2. The program checks for the file and aborts if it is missing.
3. The output directory is created automatically if it does not exist.
4. The image is loaded with `Image.Load`.
5. A `JpegOptions` object is created and its `Quality` is set to 90.
6. The image is saved using `image.Save(outputPath, jpegOptions);`.
7. A README file is generated at `Output/README.md` containing these instructions.

## Code Overview
- All paths are hard‑coded strings.
- File existence is validated with `File.Exists`.
- Output directories are created with `Directory.CreateDirectory`.
- The entire operation is wrapped in a `try/catch` to report errors without crashing.";
            File.WriteAllText(readmePath, readmeContent);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to batch‑convert PNG images to JPEG for web‑optimized delivery while specifying a quality level.
 * 2. When an automated build or CI pipeline must generate JPEG files from PNG sources and ensure the output directories exist.
 * 3. When a desktop or server application has to verify that the input PNG file is present before performing the conversion to avoid errors.
 * 4. When you want to programmatically generate a README file that documents the conversion steps alongside the produced JPEG.
 * 5. When integrating Aspose.Imaging into a C# service that handles image format changes and logs the process without crashing.
 */
