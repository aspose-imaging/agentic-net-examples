// HOW-TO: How To Convert WebP To GIF And Verify Output In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "input.webp";
            string outputPath = "output/output.gif";

            // Validate input file existence
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the WebP image
            using (WebPImage webpImage = (WebPImage)Image.Load(inputPath))
            {
                // Save as GIF using default GifOptions
                webpImage.Save(outputPath, new GifOptions());
            }

            // Verify that the GIF file was created
            if (File.Exists(outputPath))
            {
                Console.WriteLine("GIF file created successfully.");
            }
            else
            {
                Console.Error.WriteLine("Failed to create GIF file.");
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
 * 1. When you need to convert user‑uploaded WebP images to GIF for compatibility with older browsers in a C# web application.
 * 2. When an automated image‑processing pipeline must generate GIF thumbnails from WebP assets and confirm the files were created successfully.
 * 3. When migrating a media library from WebP to GIF format and you want to programmatically verify each conversion using Aspose.Imaging in .NET.
 * 4. When building a desktop tool that transforms animated WebP files into GIFs and needs to ensure the output file exists before further processing.
 * 5. When integrating image conversion into a CI/CD workflow to test that WebP to GIF conversion succeeds without errors in a C# build script.
 */
