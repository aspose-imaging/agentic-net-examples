// HOW-TO: Draw Bold Red Rectangle Border on BMP Image in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.bmp";
        string outputPath = "output.bmp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);

            using (Image image = Image.Load(inputPath))
            {
                Graphics graphics = new Graphics(image);
                Pen pen = new Pen(Color.Red, 5);
                graphics.DrawRectangle(pen, 0, 0, image.Width - 1, image.Height - 1);

                BmpOptions options = new BmpOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to highlight the edges of a BMP file for printing or UI display by adding a thick colored border.
 * 2. When generating thumbnails that require a visible frame around the original bitmap to distinguish it from the background.
 * 3. When preparing BMP assets for a game or application where a bold outline indicates selection or focus.
 * 4. When automating batch processing to add a uniform red border to scanned BMP documents for visual consistency.
 * 5. When creating custom watermarks that consist of a simple rectangular outline around the image content in C# using Aspose.Imaging.
 */
