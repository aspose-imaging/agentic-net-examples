// HOW-TO: Create TIFF, Embed Digital Signature and Rotate Image 45 Degrees in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.tif";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
            tiffOptions.Source = new FileCreateSource(outputPath, false);

            using (RasterImage image = (RasterImage)Image.Create(tiffOptions, 200, 200))
            {
                image.EmbedDigitalSignature("password");
                var gray = Color.FromArgb(255, 128, 128, 128);
                image.Rotate(45f, true, gray);
                image.Save();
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
 * 1. When you need to generate a secure TIFF document that can be verified later, you can embed a digital signature directly into the image using Aspose.Imaging for .NET.
 * 2. When a scanned form must be oriented at a specific angle for printing or archival, you can rotate the TIFF by 45 degrees while filling empty space with a gray background.
 * 3. When an application creates thumbnails or watermarked images and must protect them against tampering, embedding a password‑protected signature ensures integrity.
 * 4. When integrating with legacy systems that only accept TIFF files, you can programmatically create the file, apply rotation, and save it without external tools.
 * 5. When automating batch processing of medical or legal images that require both orientation correction and cryptographic verification, this code handles both steps in a single workflow.
 */
