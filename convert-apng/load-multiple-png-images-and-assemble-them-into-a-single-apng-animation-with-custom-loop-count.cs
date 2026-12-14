// HOW-TO: Create APNG Animation From Multiple PNG Images In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath1 = "image1.png";
            string inputPath2 = "image2.png";
            string outputPath = "output\\animation.apng";

            if (!File.Exists(inputPath1))
            {
                Console.Error.WriteLine($"File not found: {inputPath1}");
                return;
            }
            if (!File.Exists(inputPath2))
            {
                Console.Error.WriteLine($"File not found: {inputPath2}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage firstImage = (RasterImage)Image.Load(inputPath1))
            using (RasterImage secondImage = (RasterImage)Image.Load(inputPath2))
            {
                ApngOptions createOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                using (ApngImage apng = (ApngImage)Image.Create(createOptions, firstImage.Width, firstImage.Height))
                {
                    apng.RemoveAllFrames();
                    apng.AddFrame(firstImage);
                    apng.AddFrame(secondImage);
                    apng.Save();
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
 * 1. When you need to merge a series of PNG screenshots into a single APNG animation for a product demo using Aspose.Imaging in C#.
 * 2. When you want to generate lightweight web animations by combining multiple PNG icons into an animated PNG file programmatically.
 * 3. When an application must create a looping APNG from separate PNG frames for a UI element using C#.
 * 4. When you are building a reporting tool that outputs sequential chart PNGs as an animated PNG to illustrate data trends.
 * 5. When you need to automate the creation of an APNG sprite from several PNG assets for game development in .NET.
 */
