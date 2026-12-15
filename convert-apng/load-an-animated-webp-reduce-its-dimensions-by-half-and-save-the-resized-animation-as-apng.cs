// HOW-TO: Resize Animated WebP to Half Size and Save as APNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input/input.webp";
            string outputPath = "output/output.apng";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var webpImage = (WebPImage)Image.Load(inputPath))
            {
                int newWidth = webpImage.Width / 2;
                int newHeight = webpImage.Height / 2;

                webpImage.Resize(newWidth, newHeight);

                var apngOptions = new ApngOptions();
                webpImage.Save(outputPath, apngOptions);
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
 * 1. When you need to shrink an animated WebP banner for faster mobile loading and deliver it as an APNG to browsers that support PNG animation.
 * 2. When converting user‑generated animated WebP stickers to smaller APNG files for inclusion in a chat application that only accepts PNG.
 * 3. When optimizing animated assets for a game by reducing WebP dimensions by 50 % and storing them as APNG to maintain compatibility with the game engine.
 * 4. When creating thumbnail previews of animated WebP files and exporting them as APNG sequences for use in a content management system.
 * 5. When processing a batch of animated WebP images in a .NET service, resizing them to half size and saving them as APNG to meet a client’s size‑restriction policy.
 */
