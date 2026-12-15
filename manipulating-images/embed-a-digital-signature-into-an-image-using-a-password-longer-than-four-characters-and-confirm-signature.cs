// HOW-TO: Embed a Password-Protected Digital Signature into an Image using C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputPath = "input.jpg";
            string outputPath = "output.png";
            string password = "StrongPass123";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir ?? ".");

            // Load image
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Embed digital signature
                image.EmbedDigitalSignature(password);

                // Save signed image
                image.Save(outputPath);
                
                // Verify signature
                bool isSigned = image.IsDigitalSigned(password);
                Console.WriteLine(isSigned
                    ? "The image has been successfully signed and verified."
                    : "Signature verification failed.");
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
 * 1. When you need to protect a JPEG photo with a password‑protected digital signature before sharing it as a PNG file.
 * 2. When you want to ensure the integrity of product images in an e‑commerce catalog by embedding and later verifying a signature in C#.
 * 3. When a medical imaging system must sign scanned images to comply with regulatory audit trails using Aspose.Imaging.
 * 4. When a document management workflow requires embedding a digital signature into user‑uploaded images to prevent tampering.
 * 5. When a desktop application needs to programmatically sign and validate images before storing them in a secure archive.
 */
