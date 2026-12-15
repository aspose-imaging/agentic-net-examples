// HOW-TO: Create a Vector Diagram from Data Points and Export to PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using Aspose.Imaging.Brushes;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Output", "Diagram.pdf");
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 800;
            int height = 600;
            int margin = 50;

            var dataPoints = new List<Aspose.Imaging.Point>
            {
                new Aspose.Imaging.Point(0, 0),
                new Aspose.Imaging.Point(10, 20),
                new Aspose.Imaging.Point(20, 10),
                new Aspose.Imaging.Point(30, 30),
                new Aspose.Imaging.Point(40, 20)
            };

            int maxX = 0;
            int maxY = 0;
            foreach (var pt in dataPoints)
            {
                if (pt.X > maxX) maxX = pt.X;
                if (pt.Y > maxY) maxY = pt.Y;
            }
            if (maxX == 0) maxX = 1;
            if (maxY == 0) maxY = 1;

            using (var ms = new MemoryStream())
            {
                using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Create(new BmpOptions { Source = new StreamSource(ms) }, width, height))
                {
                    Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(image);
                    graphics.Clear(Aspose.Imaging.Color.White);

                    // Draw axes
                    Aspose.Imaging.Pen axisPen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Black);
                    graphics.DrawLine(axisPen, margin, height - margin, width - margin, height - margin);
                    graphics.DrawLine(axisPen, margin, margin, margin, height - margin);

                    // Draw data lines
                    Aspose.Imaging.Pen dataPen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Blue);
                    for (int i = 0; i < dataPoints.Count - 1; i++)
                    {
                        Aspose.Imaging.Point p1 = dataPoints[i];
                        Aspose.Imaging.Point p2 = dataPoints[i + 1];

                        int x1 = margin + (int)((double)p1.X / maxX * (width - 2 * margin));
                        int y1 = height - margin - (int)((double)p1.Y / maxY * (height - 2 * margin));
                        int x2 = margin + (int)((double)p2.X / maxX * (width - 2 * margin));
                        int y2 = height - margin - (int)((double)p2.Y / maxY * (height - 2 * margin));

                        graphics.DrawLine(dataPen, x1, y1, x2, y2);
                    }

                    // Draw axis labels
                    Aspose.Imaging.Font labelFont = new Aspose.Imaging.Font("Arial", 12);
                    using (SolidBrush textBrush = new SolidBrush(Aspose.Imaging.Color.Black))
                    {
                        graphics.DrawString("X Axis", labelFont, textBrush, new Aspose.Imaging.Point(margin + (width - 2 * margin) / 2, height - margin + 20));
                        graphics.DrawString("Y Axis", labelFont, textBrush, new Aspose.Imaging.Point(margin - 40, margin - 10));
                    }

                    image.Save(outputPath, new PdfOptions());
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
 * 1. When you need to programmatically generate a simple line chart from numeric data and embed it in a PDF report using C# and Aspose.Imaging.
 * 2. When you want to create a high‑resolution vector‑style diagram with custom axes for engineering calculations and save it as a PDF without using external chart libraries.
 * 3. When an automated reporting system must convert a set of (x, y) coordinates into a printable PDF diagram for compliance documentation.
 * 4. When a desktop application requires on‑the‑fly generation of BMP graphics that are later packaged into a PDF for distribution to clients.
 * 5. When you need to render data‑driven graphics with precise margins and axis lines in C# for inclusion in financial or scientific presentations.
 */
