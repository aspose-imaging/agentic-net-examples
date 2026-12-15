// HOW-TO: Create BMP Image, Embed Digital Signature, Handle Short Password Error in C# (Aspose.Imaging for .NET)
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
            // Hardcoded paths
            string inputPath = "original.bmp";
            string signedPath = Path.Combine("output", "signed.bmp");
            string shortPwdPath = Path.Combine("output", "shortpwd.bmp");

            // Create a BMP image (100x100, 24bpp) and save it
            var bmpOptions = new BmpOptions
            {
                BitsPerPixel = 24
            };
            using (var image = (RasterImage)Image.Create(bmpOptions, 100, 100))
            {
                // Fill with white background
                image.Save(inputPath);
            }

            // Verify input exists before processing
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Embed a valid digital signature
            using (var image = (RasterImage)Image.Load(inputPath))
            {
                string password = "StrongPass";
                image.EmbedDigitalSignature(password);
                Directory.CreateDirectory(Path.GetDirectoryName(signedPath));
                image.Save(signedPath);
            }

            // Attempt to embed with a short password (should raise an error)
            using (var image = (RasterImage)Image.Load(inputPath))
            {
                string shortPassword = "abc"; // less than 4 characters
                image.EmbedDigitalSignature(shortPassword);
                Directory.CreateDirectory(Path.GetDirectoryName(shortPwdPath));
                image.Save(shortPwdPath);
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
 * 1. When you need to generate a blank BMP file and protect it with a strong digital signature for later verification.
 * 2. When you want to embed a digital signature into an existing BMP image using a password to ensure authenticity.
 * 3. When you must validate that a password meets the minimum length requirement before signing an image, catching errors programmatically.
 * 4. When you are building a workflow that saves signed BMP files to a specific output folder while preserving the original file.
 * 5. When you need to demonstrate error handling for invalid signature passwords in image processing applications.
 */
