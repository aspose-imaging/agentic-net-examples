// HOW-TO: Create BMP with Rotated Rectangle and Ellipse in C# (Aspose.Imaging for .NET)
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
        string outputPath = "Output/output.bmp";
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        try
        {
            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);
            using (Image image = Image.Create(options, 400, 300))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);
                Pen pen = new Pen(Color.Blue, 3);
                graphics.DrawEllipse(pen, new Rectangle(50, 50, 200, 100));
                graphics.RotateTransform(45);
                Pen pen2 = new Pen(Color.Red, 2);
                graphics.DrawRectangle(pen2, new Rectangle(100, 100, 150, 150));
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
 * 1. When you need to generate a BMP report graphic that shows an ellipse and a rotated rectangle for a custom dashboard in a .NET application.
 * 2. When you want to programmatically create a bitmap thumbnail with geometric shapes to use as a placeholder image in a Windows Forms UI.
 * 3. When you must produce a rotated logo overlay on a BMP background for printing labels in an automated manufacturing system.
 * 4. When you are building a server‑side service that creates BMP diagrams with specific angles for engineering documentation.
 * 5. When you need to test image‑processing pipelines by creating a BMP file containing both an ellipse and a transformed rectangle using Aspose.Imaging for .NET.
 */
