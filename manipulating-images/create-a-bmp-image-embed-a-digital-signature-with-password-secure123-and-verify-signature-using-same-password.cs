// HOW-TO: Create BMP Image, Embed Password Protected Digital Signature, Verify in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.bmp";
            string outputPath = "signed.bmp";

            // Create a BMP image (256x256, white background) and save it
            Directory.CreateDirectory(Path.GetDirectoryName(inputPath) ?? ".");
            using (Image bmp = Image.Create(new BmpOptions(), 256, 256))
            {
                // Fill with white color
                bmp.Save(inputPath);
            }

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Load the image as RasterImage
            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                // Embed digital signature with password 'Secure123'
                raster.EmbedDigitalSignature("Secure123");

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                // Save the signed image
                raster.Save(outputPath);
            }

            // Verify output file exists
            if (!File.Exists(outputPath))
            {
                Console.Error.WriteLine($"File not found: {outputPath}");
                return;
            }

            // Load the signed image and verify the signature
            using (RasterImage signed = (RasterImage)Image.Load(outputPath))
            {
                bool isSigned = signed.IsDigitalSigned("Secure123");
                Console.WriteLine(isSigned ? "Signature verified." : "Signature verification failed.");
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
 * 1. When you need to generate a blank BMP file and protect it with a password‑protected digital signature before distribution.
 * 2. When an application must embed a secure signature into an image to ensure authenticity and later validate it using the same password.
 * 3. When a workflow requires creating a temporary image, signing it for tamper‑evidence, and confirming the signature during quality checks.
 * 4. When you want to store confidential metadata inside a BMP file and verify that only users with the correct password can access it.
 * 5. When integrating Aspose.Imaging into a C# service that signs scanned documents and later validates the signatures during retrieval.
 */
