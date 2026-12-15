// HOW-TO: Create BMP With Outlined Diagonal Line Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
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
        string outputPath = "output.bmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            BmpOptions options = new BmpOptions();
            options.BitsPerPixel = 24;
            options.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(options, 200, 200))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen blackPen = new Pen(Color.Black, 10);
                graphics.DrawLine(blackPen, 20, 20, 180, 180);

                Pen whitePen = new Pen(Color.White, 2);
                graphics.DrawLine(whitePen, 20, 20, 180, 180);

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
 * 1. When you need to generate a BMP file with a highlighted diagonal line for a simple graphics placeholder in a .NET application.
 * 2. When you want to programmatically draw a thick black line with a thin white border to create an outline effect for UI icons or diagrams.
 * 3. When you must produce a 200 × 200 pixel bitmap for testing image processing pipelines that require both background clearing and layered drawing.
 * 4. When you are building a reporting tool that adds a visual separator line to BMP charts and need precise control over line thickness and colors.
 * 5. When you need to export a custom‑styled line graphic to BMP format for legacy systems that only accept 24‑bit bitmap images.
 */
