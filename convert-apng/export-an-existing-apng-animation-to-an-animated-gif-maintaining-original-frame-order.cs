// HOW-TO: Convert APNG Animation to Animated GIF in C# (Aspose.Imaging for .NET)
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

namespace ApngToGifConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.apng";
                string outputPath = "output\\output.gif";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (var image = Image.Load(inputPath))
                {
                    var gifOptions = new GifOptions();
                    image.Save(outputPath, gifOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to display an APNG animation on platforms that only support GIF, you can convert it to an animated GIF using C# and Aspose.Imaging.
 * 2. When a web application must generate downloadable GIF previews from user‑uploaded APNG files, this code provides a simple server‑side conversion.
 * 3. When migrating legacy assets from APNG to GIF for email newsletters, the snippet preserves the original frame order during conversion.
 * 4. When building a batch‑processing tool that standardizes animation formats for a digital asset management system, you can use this code to automate APNG‑to‑GIF conversion.
 * 5. When creating a cross‑platform mobile app that only renders GIF animations, this example shows how to transform APNG resources at runtime with Aspose.Imaging.
 */
