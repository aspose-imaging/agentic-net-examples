// HOW-TO: Increase Brightness of Multiple PSD Files and Save as PNG in C# (Aspose.Imaging for .NET)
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
            // Hardcoded input PSD files
            string[] inputPaths = new string[]
            {
                @"C:\Images\Input1.psd",
                @"C:\Images\Input2.psd",
                @"C:\Images\Input3.psd"
            };

            // Corresponding output PNG files
            string[] outputPaths = new string[]
            {
                @"C:\Images\Output1.png",
                @"C:\Images\Output2.png",
                @"C:\Images\Output3.png"
            };

            int brightnessIncrease = 50; // value between -255 and 255

            for (int i = 0; i < inputPaths.Length; i++)
            {
                string inputPath = inputPaths[i];
                string outputPath = outputPaths[i];

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure the output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Load PSD as RasterImage (PSD files are loaded as RasterImage)
                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    // Apply brightness adjustment
                    image.AdjustBrightness(brightnessIncrease);

                    // Save as PNG
                    var pngOptions = new PngOptions();
                    image.Save(outputPath, pngOptions);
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
 * 1. When you need to batch‑process Photoshop PSD files to make them brighter before publishing them as web‑ready PNG images.
 * 2. When an e‑commerce platform must automatically enhance product mockups stored as PSDs and generate lighter PNG thumbnails for the storefront.
 * 3. When a digital‑asset pipeline requires converting a series of PSD designs to PNG while applying a uniform brightness boost for better visibility on mobile devices.
 * 4. When a photo‑editing application wants to programmatically adjust the exposure of multiple PSD files and export the results as PNG for further processing.
 * 5. When a marketing automation script must prepare brightened PNG versions of PSD banners for email campaigns without manual editing.
 */
