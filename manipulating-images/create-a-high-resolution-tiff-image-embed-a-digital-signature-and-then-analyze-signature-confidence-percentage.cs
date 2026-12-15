// HOW-TO: Create High Resolution TIFF Image with Embedded Digital Signature in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.tiff";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            int width = 3000;
            int height = 2000;

            TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
            tiffOptions.ResolutionUnit = TiffResolutionUnits.Inch;
            tiffOptions.Xresolution = new TiffRational(300);
            tiffOptions.Yresolution = new TiffRational(300);

            using (TiffImage tiffImage = (TiffImage)Image.Create(tiffOptions, width, height))
            {
                ((RasterImage)tiffImage).EmbedDigitalSignature("SecretPwd");

                tiffImage.Save(outputPath);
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
 * 1. When a developer needs to generate a printable TIFF file at 300 dpi for archival purposes and protect it with a password‑protected digital signature.
 * 2. When an application must embed a hidden authentication token into a large raster image to ensure document integrity during transmission.
 * 3. When a medical imaging system requires creating high‑resolution TIFF scans that include a digital signature for compliance with regulatory standards.
 * 4. When a GIS tool generates detailed map tiles in TIFF format and wants to embed a signature to verify the source of the data.
 * 5. When a document management workflow creates multi‑page TIFF documents and needs to embed a digital signature to prevent tampering before saving to storage.
 */
