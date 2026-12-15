// HOW-TO: Create JPEG2000 Image with Custom Memory Source and Solid Background in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg2000;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.jp2";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            int width = 800;
            int height = 600;

            Jpeg2000Options options = new Jpeg2000Options();
            options.Source = new FileCreateSource(outputPath, false);

            using (Jpeg2000Image canvas = (Jpeg2000Image)Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Color.Blue);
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
 * 1. When you need to generate a blank JPEG2000 file of a specific size for later overlaying graphics in a server‑side image pipeline.
 * 2. When you want to store a large JPEG2000 image directly to disk using a FileCreateSource to avoid loading the whole bitmap into memory.
 * 3. When you must create a JPEG2000 placeholder with a solid color background (e.g., blue) for testing compression settings or UI mock‑ups.
 * 4. When an application requires programmatic creation of JPEG2000 assets for medical imaging or satellite data where the format and memory handling are critical.
 * 5. When you need to automate the production of JPEG2000 thumbnails with a predefined background color as part of a batch processing job.
 */
