// HOW-TO: Convert APNG Animation to 256‑Color GIF in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\animation.apng";
            string outputPath = "Output\\animation.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            using (GifOptions gifOptions = new GifOptions())
            {
                image.Save(outputPath, gifOptions);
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
 * 1. When you need to display an animated PNG on older browsers or email clients that only support GIF, you can convert the APNG to a 256‑color GIF using C# and Aspose.Imaging.
 * 2. When a mobile app requires animated assets in GIF format to reduce file size and ensure compatibility with the platform’s image decoder, this code lets you transform APNG sequences into optimized GIFs.
 * 3. When generating marketing emails that embed animated images, converting APNG files to GIF ensures the animation works across all email clients that do not recognize PNG animation.
 * 4. When building a content‑management system that accepts user‑uploaded APNG files but must store them as GIF for legacy storage constraints, this snippet automates the conversion in a .NET backend.
 * 5. When creating a game asset pipeline that needs to downgrade animated textures to a 256‑color palette for older game engines, the code provides a quick way to export APNG animations as compatible GIF files.
 */
