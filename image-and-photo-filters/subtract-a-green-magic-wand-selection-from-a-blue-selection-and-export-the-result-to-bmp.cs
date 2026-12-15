// HOW-TO: Subtract Green Magic Wand Selection From Blue Area And Save As BMP In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir))
                Directory.CreateDirectory(outputDir);

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Example points: blue selection at (100,100), green selection at (10,10)
                MagicWandTool.Select(image, new MagicWandSettings(100, 100))
                    .Subtract(new MagicWandSettings(10, 10))
                    .Apply();

                image.Save(outputPath, new BmpOptions());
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
 * 1. When you need to remove a green‑colored object from a blue background in a PNG image and export the cleaned result as a BMP file using Aspose.Imaging for .NET.
 * 2. When you want to create a mask that subtracts one region selected by the Magic Wand tool from another region before saving the final image in a lossless BMP format.
 * 3. When you are building an automated image‑processing pipeline that isolates and discards unwanted green elements from scanned graphics while preserving the remaining blue content.
 * 4. When you must programmatically edit screenshots, eliminating green UI highlights that overlap a blue panel, and store the output as a BMP for further analysis.
 * 5. When you are converting PNG assets to BMP after performing selective subtraction of colors, ensuring the resulting file meets legacy system requirements.
 */
