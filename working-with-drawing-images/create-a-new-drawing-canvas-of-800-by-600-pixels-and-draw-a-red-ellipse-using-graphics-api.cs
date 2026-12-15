// HOW-TO: Create 800x600 BMP Canvas and Draw Red Ellipse in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Source source = new FileCreateSource(outputPath, false);
            BmpOptions options = new BmpOptions() { Source = source };

            using (BmpImage canvas = (BmpImage)Image.Create(options, 800, 600))
            {
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Color.White);
                Pen redPen = new Pen(Color.Red);
                graphics.DrawEllipse(redPen, new Rectangle(0, 0, 800, 600));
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
 * 1. When you need to generate a BMP placeholder image with a red ellipse for testing UI layouts in a .NET application.
 * 2. When creating custom graphics for a report thumbnail where a simple red oval must be drawn on a white background.
 * 3. When automating the production of diagram assets for documentation that require a fixed‑size canvas and vector‑like shapes using Aspose.Imaging.
 * 4. When a game development tool needs to programmatically create sprite sheets with basic geometric shapes such as an ellipse.
 * 5. When a batch process must add a red ellipse watermark to newly created BMP files before they are uploaded to a server.
 */
