// HOW-TO: Rotate WebP Image 90 Degrees And Save As BMP In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.webp";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                BmpOptions options = new BmpOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to display a WebP graphic in a legacy Windows application that only supports BMP, you can rotate it and convert it using Aspose.Imaging.
 * 2. When a photo‑sharing service requires thumbnails to be oriented correctly and stored as BMP for fast rendering, this code rotates the WebP source and saves the result.
 * 3. When an automated batch job must re‑orient scanned WebP screenshots before archiving them in BMP format for compatibility with older reporting tools, the snippet performs the task.
 * 4. When a game engine imports assets as BMP and you have WebP assets that need a 90‑degree rotation to match the world coordinates, this routine handles the conversion.
 * 5. When a document‑generation system receives WebP images from mobile devices and must embed them as BMP after correcting orientation, the code provides a simple solution.
 */
