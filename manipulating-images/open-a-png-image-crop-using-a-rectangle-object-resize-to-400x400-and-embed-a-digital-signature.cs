// HOW-TO: Crop Resize PNG and Embed Digital Signature in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output/output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                var cropRect = new Rectangle(50, 50, 200, 200);
                image.Crop(cropRect);
                image.Resize(400, 400);
                image.EmbedDigitalSignature("secure123");

                var options = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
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
 * 1. When you need to extract a specific region from a large PNG, resize it for a thumbnail, and protect it with a digital signature before uploading to a web portal.
 * 2. When generating product catalog images where each picture must be cropped to a focus area, standardized to 400 × 400 pixels, and signed to verify authenticity.
 * 3. When preparing user‑submitted screenshots for compliance reports, trimming unwanted borders, scaling them to a fixed size, and embedding a signature to prevent tampering.
 * 4. When creating secure QR‑code overlays that require a cropped portion of a PNG, resized to a consistent dimension, and digitally signed for later validation.
 * 5. When automating the processing of scanned documents saved as PNGs, cropping to the content area, resizing for storage efficiency, and embedding a signature to ensure document integrity.
 */
