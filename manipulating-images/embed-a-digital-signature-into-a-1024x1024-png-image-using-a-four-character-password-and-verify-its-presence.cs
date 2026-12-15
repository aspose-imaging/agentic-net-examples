// HOW-TO: Embed and Verify a Password Protected Digital Signature in PNG Using C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths and password
            string inputPath = "input.png";
            string outputPath = "output/signed.png";
            string password = "abcd";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load image, embed signature, and save
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.EmbedDigitalSignature(password);
                image.Save(outputPath);
            }

            // Load the signed image and verify the signature
            using (RasterImage signedImage = (RasterImage)Image.Load(outputPath))
            {
                bool isSigned = signedImage.IsDigitalSigned(password);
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
 * 1. When you need to protect a PNG logo from unauthorized modifications by embedding a password‑protected digital signature that can be programmatically verified.
 * 2. When delivering confidential graphics to a client, you can sign the image with a four‑character password and later confirm its integrity before use.
 * 3. When implementing a workflow that automatically stamps product images with a hidden signature to detect tampering during distribution.
 * 4. When storing PNG assets in a version‑controlled repository, you can embed a digital signature to ensure each file matches the expected content during CI builds.
 * 5. When building a C# application that validates the authenticity of user‑uploaded PNG files by checking for a known password‑based digital signature.
 */
