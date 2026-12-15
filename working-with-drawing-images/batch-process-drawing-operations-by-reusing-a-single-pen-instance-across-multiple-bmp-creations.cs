// HOW-TO: Reuse a Single Pen to Batch Create BMP Images in C# (Aspose.Imaging for .NET)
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
            // Reuse a single Pen instance
            Pen pen = new Pen(Color.Blue, 2);

            string[] outputPaths = { "output1.bmp", "output2.bmp", "output3.bmp" };
            foreach (string outputPath in outputPaths)
            {
                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                // Create BMP image bound to the output file
                BmpOptions bmpOptions = new BmpOptions();
                bmpOptions.Source = new FileCreateSource(outputPath, false);

                using (Image image = Image.Create(bmpOptions, 200, 200))
                {
                    Graphics graphics = new Graphics(image);
                    graphics.Clear(Color.White);
                    graphics.DrawLine(pen, 10, 10, 190, 190);
                    image.Save(); // Save to bound file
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
 * 1. When generating a series of identical line‑drawn diagrams (e.g., floor plans) you can reuse one Pen object to reduce memory overhead while creating multiple BMP files.
 * 2. When an application needs to export thumbnails with a consistent border style, reusing the Pen across each BMP speeds up the batch rendering process.
 * 3. When automating the production of report charts that share the same line color and thickness, a single Pen instance simplifies the code and improves performance.
 * 4. When a server‑side service creates many placeholder images for user uploads, using one Pen for all BMP creations minimizes object allocations.
 * 5. When a game development tool generates level‑map overlays with the same line style, reusing the Pen ensures consistent appearance across all generated BMP assets.
 */
