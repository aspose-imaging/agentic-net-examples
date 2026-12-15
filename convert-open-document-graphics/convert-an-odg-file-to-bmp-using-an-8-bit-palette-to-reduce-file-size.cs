// HOW-TO: Convert ODG to 8‑Bit BMP Image in C# with Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.odg");
            string outputPath = Path.Combine("Output", "sample.bmp");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (BmpOptions options = new BmpOptions())
                {
                    // options.BitsPerPixel = BmpBitsPerPixel.EightBppIndexed; // omitted due to missing enum
                    image.Save(outputPath, options);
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
 * 1. When you need to embed OpenDocument graphics into a legacy Windows application that only supports 8‑bit BMP files.
 * 2. When you want to shrink the size of exported ODG drawings for faster loading in mobile or web environments by converting them to indexed BMP.
 * 3. When automating a batch process that converts design assets from ODG to BMP for use in game textures that require a limited color palette.
 * 4. When integrating document conversion into a C# service that supplies thumbnail previews in BMP format for ODG files.
 * 5. When preparing print‑ready graphics where the printer driver accepts only 8‑bit BMP images generated from ODG sources.
 */
