// HOW-TO: Verify PNG Mask Inversion for White and Black Images in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = "output";
            string whiteImagePath = Path.Combine(baseDir, "white.png");
            string blackImagePath = Path.Combine(baseDir, "black.png");
            string whiteInvertedPath = Path.Combine(baseDir, "white_inverted.png");
            string blackInvertedPath = Path.Combine(baseDir, "black_inverted.png");

            Directory.CreateDirectory(Path.GetDirectoryName(whiteImagePath));
            Directory.CreateDirectory(Path.GetDirectoryName(blackImagePath));
            Directory.CreateDirectory(Path.GetDirectoryName(whiteInvertedPath));
            Directory.CreateDirectory(Path.GetDirectoryName(blackInvertedPath));

            // Create white image
            if (!File.Exists(whiteImagePath))
            {
                using (RasterImage whiteImg = (RasterImage)Image.Create(
                    new PngOptions
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        Source = new FileCreateSource(whiteImagePath, false)
                    }, 10, 10))
                {
                    int[] whitePixels = Enumerable.Repeat(Aspose.Imaging.Color.White.ToArgb(), 100).ToArray();
                    whiteImg.SaveArgb32Pixels(new Rectangle(0, 0, 10, 10), whitePixels);
                    whiteImg.Save();
                }
            }

            // Create black image
            if (!File.Exists(blackImagePath))
            {
                using (RasterImage blackImg = (RasterImage)Image.Create(
                    new PngOptions
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        Source = new FileCreateSource(blackImagePath, false)
                    }, 10, 10))
                {
                    int[] blackPixels = Enumerable.Repeat(Aspose.Imaging.Color.Black.ToArgb(), 100).ToArray();
                    blackImg.SaveArgb32Pixels(new Rectangle(0, 0, 10, 10), blackPixels);
                    blackImg.Save();
                }
            }

            // Test inversion on white mask
            if (!File.Exists(whiteImagePath))
            {
                Console.Error.WriteLine($"File not found: {whiteImagePath}");
                return;
            }
            using (RasterImage imgWhite = (RasterImage)Image.Load(whiteImagePath))
            {
                MagicWandTool.Select(imgWhite, new MagicWandSettings(0, 0))
                    .Invert()
                    .Apply();
                imgWhite.Save(whiteInvertedPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
            }
            if (!File.Exists(whiteInvertedPath))
            {
                Console.Error.WriteLine($"File not found: {whiteInvertedPath}");
                return;
            }
            using (RasterImage resultWhite = (RasterImage)Image.Load(whiteInvertedPath))
            {
                var rect = new Rectangle(0, 0, resultWhite.Width, resultWhite.Height);
                int[] pixels = resultWhite.LoadArgb32Pixels(rect);
                bool allBlack = pixels.All(p => p == Aspose.Imaging.Color.Black.ToArgb());
                Console.WriteLine(allBlack ? "TestWhiteInversionPassed" : "TestWhiteInversionFailed");
            }

            // Test inversion on black mask
            if (!File.Exists(blackImagePath))
            {
                Console.Error.WriteLine($"File not found: {blackImagePath}");
                return;
            }
            using (RasterImage imgBlack = (RasterImage)Image.Load(blackImagePath))
            {
                MagicWandTool.Select(imgBlack, new MagicWandSettings(0, 0))
                    .Invert()
                    .Apply();
                imgBlack.Save(blackInvertedPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
            }
            if (!File.Exists(blackInvertedPath))
            {
                Console.Error.WriteLine($"File not found: {blackInvertedPath}");
                return;
            }
            using (RasterImage resultBlack = (RasterImage)Image.Load(blackInvertedPath))
            {
                var rect = new Rectangle(0, 0, resultBlack.Width, resultBlack.Height);
                int[] pixels = resultBlack.LoadArgb32Pixels(rect);
                bool allWhite = pixels.All(p => p == Aspose.Imaging.Color.White.ToArgb());
                Console.WriteLine(allWhite ? "TestBlackInversionPassed" : "TestBlackInversionFailed");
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
 * 1. When you need to ensure that a mask inversion routine correctly flips a completely white mask to black in automated tests.
 * 2. When validating that inverting a fully black mask produces a fully white mask before applying transparency effects in PNG files.
 * 3. When building CI pipelines that must confirm Aspose.Imaging’s MagicWand mask operations behave predictably for extreme mask values.
 * 4. When creating image processing libraries that rely on accurate mask handling for compositing or watermarking in .NET applications.
 * 5. When debugging issues where mask inversion leads to unexpected pixel data in high‑contrast images saved as PNG.
 */
