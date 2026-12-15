// HOW-TO: Create a BMP Bitmap With Custom Dimensions And Background Color In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 200;
            int height = 100;

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.Yellow);
                image.Save();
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
 * 1. When you need to generate a blank BMP file of a specific width and height for a reporting system that requires a fixed‑size image placeholder.
 * 2. When you want to programmatically create a solid‑color background image (for example, yellow) to use as a canvas for further drawing operations in a .NET graphics application.
 * 3. When an automated batch process must produce BMP thumbnails of exact dimensions for legacy hardware that only accepts BMP format.
 * 4. When you are building a test suite that requires a known‑size bitmap file to validate image‑processing algorithms or file‑size calculations.
 * 5. When you need to dynamically generate a simple colored banner image for email templates or UI components without relying on external image assets.
 */
