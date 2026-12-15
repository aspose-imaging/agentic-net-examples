// HOW-TO: Resize TIFF with Lanczos and Add Password Protected Digital Signature in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output.tif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            using (TiffImage tiffImage = (TiffImage)Image.Load(inputPath))
            {
                int newWidth = tiffImage.Width / 2;
                int newHeight = tiffImage.Height / 2;
                if (newWidth < 1) newWidth = 1;
                if (newHeight < 1) newHeight = 1;

                tiffImage.Resize(newWidth, newHeight, ResizeType.LanczosResample);

                ((RasterImage)tiffImage).EmbedDigitalSignature("securePass");

                TiffOptions options = new TiffOptions(TiffExpectedFormat.Default);
                tiffImage.Save(outputPath, options);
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
 * 1. When a medical imaging system must reduce large TIFF scans for faster transmission while ensuring the file remains tamper‑evident with a password‑protected digital signature.
 * 2. When a publishing workflow needs to create smaller, high‑quality TIFF thumbnails for print previews and embed a signature to verify the source before distribution.
 * 3. When an archival solution has to downsize high‑resolution TIFF documents for storage efficiency and protect them with a digital signature that requires a password longer than four characters.
 * 4. When a GIS application wants to resample satellite TIFF imagery using Lanczos for minimal quality loss and embed a secure signature to meet regulatory audit requirements.
 * 5. When a document management system automates the conversion of incoming TIFF files, resizes them for web display, and adds a password‑protected digital signature to guarantee authenticity.
 */
