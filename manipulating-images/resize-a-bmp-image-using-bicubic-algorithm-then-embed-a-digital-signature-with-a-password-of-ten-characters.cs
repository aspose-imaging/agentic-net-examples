// HOW-TO: Resize BMP With Nearest Neighbor And Add Password Protected Digital Signature In C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output\\resized_signed.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                int newWidth = image.Width * 2;
                int newHeight = image.Height * 2;

                image.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);
                image.EmbedDigitalSignature("TenCharPwd");

                BmpOptions options = new BmpOptions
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
 * 1. When you need to double the dimensions of a BMP file for high‑resolution printing while ensuring the image can be authenticated with a password‑protected digital signature.
 * 2. When a desktop application must batch‑process scanned BMP documents, enlarge them for better readability, and embed a secure signature to prevent tampering.
 * 3. When a medical imaging system stores BMP scans and requires both size scaling for display on larger monitors and a cryptographic signature to verify patient data integrity.
 * 4. When a game developer wants to upscale legacy BMP textures and embed a password‑protected signature to protect intellectual property during distribution.
 * 5. When an archival tool converts small BMP assets to larger sizes for digital preservation and adds a ten‑character password signature to certify the source of each file.
 */
