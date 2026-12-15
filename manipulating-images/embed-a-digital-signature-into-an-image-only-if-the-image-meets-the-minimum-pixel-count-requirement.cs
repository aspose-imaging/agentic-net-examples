// HOW-TO: Embed Digital Signature into Image Only If Minimum Size Met in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.jpg";
        string outputPath = "output.png";
        string password = "myPass";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (image.Width < 8 || image.Height < 8 || (long)image.Width * image.Height < 16384)
                {
                    Console.Error.WriteLine("Image does not meet the minimum size requirements (at least 8x8 pixels and 16384 total pixels).");
                    return;
                }

                image.EmbedDigitalSignature(password);

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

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
 * 1. When you need to protect a JPEG or PNG file with a password‑protected digital signature but only for images that are at least 8 × 8 pixels and contain 16 384 pixels or more.
 * 2. When an application must verify that uploaded user photos meet a minimum resolution before embedding a cryptographic signature for tamper‑evidence.
 * 3. When generating secure product catalog images where only high‑resolution pictures should be signed to prevent unauthorized modifications.
 * 4. When complying with regulatory standards that require digital signatures on medical scans, but the signature should be applied only to images that satisfy a defined pixel count threshold.
 * 5. When building a batch‑processing tool that skips small icons and embeds a password‑protected signature into larger raster images before saving them as PNG.
 */
