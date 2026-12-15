// HOW-TO: Create 300 DPI TIFF with Digital Signature and Verify in C# (Aspose.Imaging for .NET)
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
        try
        {
            // Define paths
            string outputPath = "output/output.tif";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Image parameters
            int width = 1000;
            int height = 1000;
            int dpi = 300;
            string password = "secure123";

            // Create TIFF image
            TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
            using (TiffImage tiffImage = (TiffImage)Image.Create(tiffOptions, width, height))
            {
                // Set resolution
                tiffImage.HorizontalResolution = dpi;
                tiffImage.VerticalResolution = dpi;

                // Embed digital signature
                ((RasterImage)tiffImage).EmbedDigitalSignature(password);

                // Save image
                tiffImage.Save(outputPath, tiffOptions);
            }

            // Verify signature
            using (RasterImage loadedImage = (RasterImage)Image.Load(outputPath))
            {
                bool isSigned = loadedImage.IsDigitalSigned(password);
                Console.WriteLine($"Signature valid: {isSigned}");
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
 * 1. When you need to generate a high‑resolution printable TIFF file and ensure its authenticity by embedding a password‑protected digital signature.
 * 2. When a medical imaging system must store scanned documents at 300 DPI and later verify that they have not been altered.
 * 3. When a legal document workflow requires saving contracts as TIFFs with an embedded signature that can be programmatically validated.
 * 4. When an archival solution must create lossless TIFF images with a known DPI and protect them against tampering using Aspose.Imaging’s digital signature feature.
 * 5. When a desktop application needs to produce a TIFF, embed a secure signature, and confirm the signature after the file is saved to disk.
 */
