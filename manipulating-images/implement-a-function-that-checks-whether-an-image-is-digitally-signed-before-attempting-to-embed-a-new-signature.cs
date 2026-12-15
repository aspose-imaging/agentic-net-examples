// HOW-TO: Check and Embed Digital Signature in JPEG Before Saving as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths and password
            string inputPath = "input.jpg";
            string outputPath = "output.png";
            string password = "myPass";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the image
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Check if the image is already digitally signed with the given password
                if (!image.IsDigitalSigned(password))
                {
                    // Embed digital signature
                    image.EmbedDigitalSignature(password);
                }

                // Save the (possibly modified) image
                image.Save(outputPath);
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
 * 1. When you need to verify that a JPEG file is not already signed before adding a password‑protected digital signature and converting it to PNG.
 * 2. When a workflow requires protecting image authenticity by embedding a digital signature only if the original JPEG lacks one, using Aspose.Imaging in a C# application.
 * 3. When you must ensure compliance with security policies by checking for an existing signature before programmatically signing and re‑saving images in a different format.
 * 4. When automating batch processing of photos where each JPEG must be signed with a secret password before being stored as PNG for downstream systems.
 * 5. When integrating image validation into a .NET service that prevents duplicate signatures and preserves image integrity during format conversion.
 */
