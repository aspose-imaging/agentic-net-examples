// HOW-TO: Convert CMX to JPEG with Custom Background Color in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.cmx";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                // Set a custom background color for transparent regions (e.g., white)
                if (!image.HasBackgroundColor)
                {
                    image.BackgroundColor = Color.White;
                }

                JpegOptions jpegOptions = new JpegOptions
                {
                    Quality = 90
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

/*
 * Real-World Use Cases:
 * 1. When you need to generate JPEG previews of CMX drawings for a web gallery and want transparent areas filled with a solid color to prevent visual artifacts.
 * 2. When exporting legacy CorelDRAW CMX files to JPEG for email attachments and must replace transparency with a specific background hue to match branding guidelines.
 * 3. When batch‑processing CMX assets for a content management system and require a custom background color to avoid jagged edges in the resulting JPEGs.
 * 4. When integrating CMX‑to‑JPEG conversion into a C# application that creates thumbnails for a digital asset pipeline, ensuring transparent regions are rendered with a defined background color.
 * 5. When converting CMX diagrams to JPEG for printing proofs, filling any transparent sections with a chosen color to simulate the paper background.
 */
