// HOW-TO: Create 400x400 Yellow BMP Image from FileStream in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Source source = new FileCreateSource(outputPath, false);
            BmpOptions options = new BmpOptions() { Source = source };

            using (RasterImage canvas = (RasterImage)Image.Create(options, 400, 400))
            {
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Color.Yellow);
                canvas.Save();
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
 * 1. When you need to generate a solid‑color BMP thumbnail for a reporting dashboard without loading an existing image.
 * 2. When an application must create a blank canvas of a specific size to draw graphics programmatically, such as a game level background.
 * 3. When a service has to produce a BMP file on the fly for legacy hardware that only accepts uncompressed bitmap images.
 * 4. When you want to automate the creation of a colored placeholder image for missing product photos in an e‑commerce site.
 * 5. When a batch process must generate a fixed‑size BMP file to serve as a base layer for further drawing operations using Aspose.Imaging.
 */
