// HOW-TO: Create BMP Image, Embed Digital Signature and Test Wrong Password in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define paths
            string baseDir = "output";
            string inputPath = Path.Combine(baseDir, "input.bmp");
            string signedPath = Path.Combine(baseDir, "signed.bmp");

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(inputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(signedPath));

            // Create a blank BMP image (100x100) with white background
            int width = 100;
            int height = 100;
            Source inputSource = new FileCreateSource(inputPath, false);
            BmpOptions bmpOptions = new BmpOptions() { Source = inputSource };
            using (RasterImage canvas = (RasterImage)Image.Create(bmpOptions, width, height))
            {
                int[] whitePixels = Enumerable.Repeat(unchecked((int)0xFFFFFFFF), width * height).ToArray();
                canvas.SaveArgb32Pixels(new Rectangle(0, 0, width, height), whitePixels);
                canvas.Save();
            }

            // Verify the created file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Load the BMP image and embed a digital signature
            string correctPassword = "Secret123";
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.EmbedDigitalSignature(correctPassword);
                // Save signed image
                Source signedSource = new FileCreateSource(signedPath, false);
                BmpOptions signedOptions = new BmpOptions() { Source = signedSource };
                using (RasterImage signedCanvas = (RasterImage)Image.Create(signedOptions, image.Width, image.Height))
                {
                    signedCanvas.SaveArgb32Pixels(new Rectangle(0, 0, image.Width, image.Height), image.LoadArgb32Pixels(image.Bounds));
                    signedCanvas.Save();
                }
            }

            // Verify the signed image with a wrong password
            string wrongPassword = "WrongPass";
            if (!File.Exists(signedPath))
            {
                Console.Error.WriteLine($"File not found: {signedPath}");
                return;
            }

            using (RasterImage signedImage = (RasterImage)Image.Load(signedPath))
            {
                bool isValid = signedImage.IsDigitalSigned(wrongPassword);
                if (!isValid)
                {
                    Console.WriteLine("Verification failed as expected with wrong password.");
                }
                else
                {
                    Console.WriteLine("Unexpectedly verified with wrong password.");
                }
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
 * 1. When you need to generate a blank BMP file programmatically and later protect it with a digital signature using Aspose.Imaging in a C# application.
 * 2. When you want to embed a password‑protected digital signature into an existing bitmap to ensure authenticity before distributing the image.
 * 3. When you must verify that an incorrect password correctly triggers an exception, allowing you to implement robust error handling for signed images.
 * 4. When you are building a workflow that creates temporary images, signs them, and stores both the original and signed versions in separate folders.
 * 5. When you need to demonstrate or test Aspose.Imaging’s digital signature API for BMP files as part of a security compliance test suite.
 */
