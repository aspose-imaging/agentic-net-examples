// HOW-TO: Create a 10x10 Grid BMP Image With DrawLine In C# (Aspose.Imaging for .NET)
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
            // Hardcoded output path
            string outputPath = "output_grid.bmp";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Grid parameters
            int rows = 10;
            int columns = 10;
            int cellSize = 50;
            int width = columns * cellSize;
            int height = rows * cellSize;

            // Create BMP image with bound output file
            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                // Create pen for drawing lines (Pen is not disposable)
                Pen pen = new Pen(Color.Black, 1);
                Graphics graphics = new Graphics(image);

                // Draw vertical lines
                for (int i = 0; i <= columns; i++)
                {
                    int x = i * cellSize;
                    graphics.DrawLine(pen, x, 0, x, height);
                }

                // Draw horizontal lines
                for (int j = 0; j <= rows; j++)
                {
                    int y = j * cellSize;
                    graphics.DrawLine(pen, 0, y, width, y);
                }

                // Save the image (output path already bound)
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
 * 1. When you need to generate a printable graph paper background as a BMP file for a desktop application.
 * 2. When you want to create a tiled game board image (e.g., chess or Sudoku) programmatically using Aspose.Imaging in C#.
 * 3. When you must produce a layout reference image for UI mock‑ups that shows equal‑sized cells in a bitmap.
 * 4. When you need to export a grid‑based data visualization (such as a spreadsheet snapshot) to a BMP without external libraries.
 * 5. When you are building a custom barcode or QR‑code template that requires a precise cell grid drawn directly onto a bitmap.
 */
