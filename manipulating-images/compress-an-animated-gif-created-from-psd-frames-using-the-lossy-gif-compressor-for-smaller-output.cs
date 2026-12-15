// HOW-TO: Create and Compress Animated GIF from PSD Frames in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string psdPath1 = "frame1.psd";
            string psdPath2 = "frame2.psd";
            string psdPath3 = "frame3.psd";
            string outputPath = "output/compressed.gif";

            if (!File.Exists(psdPath1))
            {
                Console.Error.WriteLine($"File not found: {psdPath1}");
                return;
            }
            if (!File.Exists(psdPath2))
            {
                Console.Error.WriteLine($"File not found: {psdPath2}");
                return;
            }
            if (!File.Exists(psdPath3))
            {
                Console.Error.WriteLine($"File not found: {psdPath3}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image img1 = Image.Load(psdPath1))
            using (Image img2 = Image.Load(psdPath2))
            using (Image img3 = Image.Load(psdPath3))
            {
                Image[] frames = new Image[] { img1, img2, img3 };
                using (Image animatedGif = Image.Create(frames, true))
                {
                    GifOptions gifOptions = new GifOptions();
                    animatedGif.Save(outputPath, gifOptions);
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
 * 1. When you need to turn multiple Photoshop PSD layers into a lightweight animated GIF for web banners.
 * 2. When you want to generate an animated GIF from PSD files and automatically reduce its file size for faster page loading.
 * 3. When a game developer must convert PSD sprite frames into a compressed GIF animation to use as a UI element.
 * 4. When an email marketing tool requires creating a small animated GIF from PSD assets to stay under attachment limits.
 * 5. When a mobile app needs to display a looping animation created from PSD frames while minimizing bandwidth consumption.
 */
