// HOW-TO: Create BMP with Ten Evenly Spaced Vertical Lines in C# (Aspose.Imaging for .NET)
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

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);
            int width = 200;
            int height = 200;
            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);
                Pen pen = new Pen(Aspose.Imaging.Color.Black, 1);
                int lines = 10;
                for (int i = 1; i <= lines; i++)
                {
                    int x = i * width / (lines + 1);
                    graphics.DrawLine(pen, x, 0, x, height);
                }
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
 * 1. When you need to generate a simple BMP with evenly spaced vertical lines as a background grid using Aspose.Imaging in a C# application.
 * 2. When creating test images to verify image‑processing routines that rely on known vertical line positions in a bitmap.
 * 3. When producing printable ruler markings or barcode guides where ten equally spaced vertical lines must be drawn on a BMP file.
 * 4. When building a custom chart control that requires column separators rendered directly onto a bitmap with the Aspose.Imaging Graphics API.
 * 5. When automating placeholder graphics for documentation or UI mockups that need consistent vertical line spacing in a BMP image.
 */
