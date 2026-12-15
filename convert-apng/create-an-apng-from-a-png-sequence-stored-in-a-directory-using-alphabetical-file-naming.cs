// HOW-TO: Create Animated PNG From Sequential PNG Files In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFile1 = "input_images\\frame1.png";
            string inputFile2 = "input_images\\frame2.png";
            string inputFile3 = "input_images\\frame3.png";
            string outputPath = "output\\animation.apng";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            if (!File.Exists(inputFile1)) { Console.Error.WriteLine($"File not found: {inputFile1}"); return; }
            if (!File.Exists(inputFile2)) { Console.Error.WriteLine($"File not found: {inputFile2}"); return; }
            if (!File.Exists(inputFile3)) { Console.Error.WriteLine($"File not found: {inputFile3}"); return; }

            using (RasterImage img1 = (RasterImage)Image.Load(inputFile1))
            using (RasterImage img2 = (RasterImage)Image.Load(inputFile2))
            using (RasterImage img3 = (RasterImage)Image.Load(inputFile3))
            {
                int width = img1.Width;
                int height = img1.Height;

                ApngOptions options = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false),
                    DefaultFrameTime = 100,
                    ColorType = PngColorType.TruecolorWithAlpha
                };

                using (ApngImage apng = (ApngImage)Image.Create(options, width, height))
                {
                    apng.RemoveAllFrames();
                    apng.AddFrame(img1);
                    apng.AddFrame(img2);
                    apng.AddFrame(img3);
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
 * 1. When you need to generate an animated PNG for a website banner by stitching together a series of PNG frames stored in a folder.
 * 2. When you want to create a lightweight, lossless animation for a mobile app’s onboarding tutorial using sequentially named PNG images.
 * 3. When you are converting a set of PNG screenshots into an APNG to illustrate a step‑by‑step process in documentation.
 * 4. When you need to produce an animated product preview that preserves transparency by combining PNG assets into a single APNG file.
 * 5. When you are building a game UI and require an APNG sprite animation generated from individual PNG frames at a specific frame delay.
 */
