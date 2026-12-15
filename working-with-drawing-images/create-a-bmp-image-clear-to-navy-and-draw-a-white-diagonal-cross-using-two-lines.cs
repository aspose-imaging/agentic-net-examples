// HOW-TO: Create BMP Image with Navy Background and White Diagonal Cross in C# (Aspose.Imaging for .NET)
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

            int width = 200;
            int height = 200;

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.Navy);

                Pen pen = new Pen(Color.White, 5);
                graphics.DrawLine(pen, 0, 0, width - 1, height - 1);
                graphics.DrawLine(pen, 0, height - 1, width - 1, 0);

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
 * 1. When you need to generate a simple flag‑style BMP file programmatically for a UI placeholder.
 * 2. When you want to create a custom watermark consisting of a diagonal cross over a solid background in C#.
 * 3. When you are building a test image to verify that BMP rendering and line drawing work correctly in an imaging pipeline.
 * 4. When you need to produce a low‑resolution bitmap for a game sprite or icon that uses a navy background and white cross.
 * 5. When you are automating the creation of printable templates that require a navy canvas with a white X mark.
 */
