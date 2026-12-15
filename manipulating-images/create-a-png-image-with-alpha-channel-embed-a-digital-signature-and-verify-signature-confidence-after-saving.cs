// HOW-TO: Create PNG with Alpha Channel and Embed Digital Signature in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/signed.png";
            string password = "Secret123";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Source source = new FileCreateSource(outputPath, false);
            PngOptions options = new PngOptions()
            {
                Source = source,
                ColorType = PngColorType.TruecolorWithAlpha
            };

            int width = 200;
            int height = 200;
            int[] transparentPixels = new int[width * height]; // initialized to 0 (fully transparent)

            using (RasterImage canvas = (RasterImage)Image.Create(options, width, height))
            {
                canvas.SaveArgb32Pixels(new Rectangle(0, 0, width, height), transparentPixels);
                canvas.EmbedDigitalSignature(password);
                canvas.Save();
            }

            if (!File.Exists(outputPath))
            {
                Console.Error.WriteLine($"File not found: {outputPath}");
                return;
            }

            using (RasterImage signedImage = (RasterImage)Image.Load(outputPath))
            {
                bool isSigned = signedImage.IsDigitalSigned(password);
                Console.WriteLine($"Signature verification result: {isSigned}");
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
 * 1. When you need to generate a transparent PNG for a web UI and ensure its authenticity by embedding a password‑protected digital signature.
 * 2. When you want to protect copyrighted graphics by signing the PNG file and later verify the signature before distribution.
 * 3. When an automated reporting system creates PNG charts with alpha transparency and must guarantee that the images have not been tampered with.
 * 4. When a document management workflow stores PNG assets and requires a secure way to confirm the image source using Aspose.Imaging’s digital signature features.
 * 5. When a mobile app downloads PNG icons with transparent backgrounds and the backend validates the signature confidence to prevent malicious image replacement.
 */
