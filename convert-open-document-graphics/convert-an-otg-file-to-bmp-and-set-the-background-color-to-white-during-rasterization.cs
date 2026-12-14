// HOW-TO: Convert OTG to BMP With White Background In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging;

class Program
{
    static void Main()
    {
        string inputPath = "input.otg";
        string outputPath = "output\\output.bmp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (Image image = Image.Load(inputPath))
            {
                var rasterizationOptions = new VectorRasterizationOptions
                {
                    BackgroundColor = Color.White,
                    PageWidth = image.Width,
                    PageHeight = image.Height
                };

                var bmpOptions = new BmpOptions
                {
                    VectorRasterizationOptions = rasterizationOptions
                };

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                image.Save(outputPath, bmpOptions);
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
 * 1. When a developer needs to embed an OTG vector logo into a Windows application that only supports BMP images, they can rasterize it with a white background using C#.
 * 2. When converting OTG technical drawings to BMP for printing on devices that require a solid white background, this code ensures proper rasterization.
 * 3. When generating thumbnails of OTG files for a web gallery that stores images as BMP, the white background prevents transparent areas from appearing dark.
 * 4. When automating batch conversion of OTG assets to BMP for legacy systems that cannot handle vector formats, the code sets a consistent white canvas.
 * 5. When preparing OTG diagrams for OCR processing that expects BMP input with a uniform background, this routine rasterizes the vector with a white fill.
 */
