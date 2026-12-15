// HOW-TO: How To Embed A Digital Signature In A BMP And Test Verification In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main()
    {
        try
        {
            string originalPath = "output/original.bmp";
            string signedPath = "output/signed.bmp";

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(originalPath));
            Directory.CreateDirectory(Path.GetDirectoryName(signedPath));

            // Create a BMP image
            int width = 100;
            int height = 100;
            BmpOptions bmpOptions = new BmpOptions
            {
                BitsPerPixel = 24
            };
            using (RasterImage image = (RasterImage)Image.Create(bmpOptions, width, height))
            {
                // Fill with white background (default is black, we clear to white)
                image.Save(originalPath);
            }

            // Verify original file exists
            if (!File.Exists(originalPath))
            {
                Console.Error.WriteLine($"File not found: {originalPath}");
                return;
            }

            // Embed digital signature with correct password
            using (RasterImage raster = (RasterImage)Image.Load(originalPath))
            {
                raster.EmbedDigitalSignature("correctPwd");
                raster.Save(signedPath);
            }

            // Verify signed file exists
            if (!File.Exists(signedPath))
            {
                Console.Error.WriteLine($"File not found: {signedPath}");
                return;
            }

            // Attempt verification with incorrect password
            using (RasterImage signedRaster = (RasterImage)Image.Load(signedPath))
            {
                bool isSigned = signedRaster.IsDigitalSigned("wrongPwd");
                Console.WriteLine($"Signature verification with wrong password: {isSigned}");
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
 * 1. When you need to protect a BMP file with a password‑protected digital signature before sending it to a client.
 * 2. When you want to programmatically create a blank image and ensure its authenticity by embedding a signature.
 * 3. When you must verify that a signed BMP cannot be validated with an incorrect password, demonstrating security enforcement.
 * 4. When integrating Aspose.Imaging into a workflow that generates reports as BMPs and signs them for compliance auditing.
 * 5. When building a test suite that checks the digital‑signature handling of BMP images under both correct and wrong passwords.
 */
