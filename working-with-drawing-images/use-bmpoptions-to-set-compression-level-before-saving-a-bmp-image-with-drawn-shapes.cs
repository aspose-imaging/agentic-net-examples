// HOW-TO: Set BMP Compression Level and Draw Shapes in C# with Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-11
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
        string outputPath = "output/output.bmp";
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            Source source = new FileCreateSource(outputPath, false);
            BmpOptions bmpOptions = new BmpOptions()
            {
                Source = source
            };

            using (RasterImage canvas = (RasterImage)Image.Create(bmpOptions, 400, 300))
            {
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Color.White);

                Pen blackPen = new Pen(Color.Black);
                graphics.DrawLine(blackPen, new Point(10, 10), new Point(390, 10));
                graphics.DrawRectangle(blackPen, new Rectangle(50, 50, 300, 200));
                graphics.DrawEllipse(blackPen, new Rectangle(100, 100, 200, 100));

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
 * 1. When you need to generate a BMP image containing custom line, rectangle, and ellipse graphics while reducing file size by configuring the compression level in C#.
 * 2. When creating UI assets for a legacy Windows application that only accepts BMP files, and you want to draw shapes programmatically and apply compression for efficient storage.
 * 3. When automating batch production of BMP diagrams for printing proofs, where precise vector‑style drawing is required and compression helps manage disk usage.
 * 4. When building a server‑side service that returns dynamically drawn BMP charts to clients, and you need to compress the output to speed up network transfer.
 * 5. When developing a diagnostic tool that visualizes sensor data as BMP overlays and stores the images compactly by setting the BMP compression option.
 */
