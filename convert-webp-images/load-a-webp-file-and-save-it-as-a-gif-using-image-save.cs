// HOW-TO: Convert WebP Image to Animated GIF Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.webp";
            string outputPath = "output/output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var options = new GifOptions();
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
 * 1. When you need to display a WebP graphic on older browsers that only support GIF, you can convert the WebP file to a GIF with Aspose.Imaging in C#.
 * 2. When an email system requires GIF attachments but your source images are in WebP, this code lets you transform the images before sending.
 * 3. When a mobile app stores user‑generated pictures as WebP to save space, but the backend service expects GIF for legacy processing, you can use this conversion routine.
 * 4. When creating animated slideshows that must be exported as GIF for compatibility with presentation software, you can load WebP frames and save them as a GIF using Aspose.Imaging.
 * 5. When a content‑management workflow needs to generate GIF thumbnails from WebP assets for quick preview, this snippet provides a simple C# solution.
 */
