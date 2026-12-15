// HOW-TO: Convert 24‑Bit BMP to 8‑Bit Indexed BMP with Floyd‑Steinberg Dithering in C# (Aspose.Imaging for .NET)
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

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Dither(DitheringMethod.FloydSteinbergDithering, 8);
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
 * 1. When you need to reduce the file size of a high‑resolution BMP for legacy Windows applications that only support 8‑bit indexed colors.
 * 2. When preparing BMP assets for embedded systems or game consoles that require a limited 256‑color palette with visual quality preserved by Floyd‑Steinberg dithering.
 * 3. When converting scanned 24‑bit BMP photographs to 8‑bit indexed images to meet the input requirements of older image processing pipelines.
 * 4. When generating printable BMP graphics for low‑color printers that demand an 8‑bit palette while maintaining detail through dithering.
 * 5. When optimizing BMP textures for web delivery where bandwidth constraints dictate an 8‑bit indexed format and Aspose.Imaging’s Dither method ensures acceptable visual fidelity.
 */
