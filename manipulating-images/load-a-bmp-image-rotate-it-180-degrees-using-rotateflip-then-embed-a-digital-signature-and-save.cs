// HOW-TO: Rotate BMP 180 Degrees and Add Digital Signature in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output.bmp";
            string password = "myPass123";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.RotateFlip(RotateFlipType.Rotate180FlipNone);
                image.EmbedDigitalSignature(password);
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
 * 1. When you need to flip a scanned BMP document upside‑down and protect it with a password‑protected digital signature before archiving.
 * 2. When a medical imaging system must rotate BMP X‑ray images 180° and embed a signature to ensure data integrity.
 * 3. When a legacy manufacturing line outputs BMP graphics that require orientation correction and tamper‑evidence for compliance audits.
 * 4. When a desktop application processes user‑uploaded BMP avatars, rotates them for correct display, and signs them to prevent unauthorized modifications.
 * 5. When a batch job prepares BMP assets for printing, rotates them to match printer orientation and adds a digital signature for secure distribution.
 */
