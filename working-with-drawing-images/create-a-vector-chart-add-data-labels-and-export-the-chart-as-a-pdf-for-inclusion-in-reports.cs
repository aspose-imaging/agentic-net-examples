// HOW-TO: Create Bar Chart with Data Labels and Export to PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        string outputPath = "Output/Chart.pdf";
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        string tempPath = "Output/temp.png";
        Directory.CreateDirectory(Path.GetDirectoryName(tempPath));

        try
        {
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Create(new PngOptions { Source = new FileCreateSource(tempPath, false) }, 800, 600))
            {
                Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Aspose.Imaging.Pen blackPen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Black, 2);
                graphics.DrawLine(blackPen, new Aspose.Imaging.Point(50, 550), new Aspose.Imaging.Point(750, 550));
                graphics.DrawLine(blackPen, new Aspose.Imaging.Point(50, 550), new Aspose.Imaging.Point(50, 50));

                int[] data = { 100, 200, 150, 300, 250 };
                int barCount = data.Length;
                int barWidth = 100;
                int spacing = 20;
                int originX = 70;
                int originY = 550;

                for (int i = 0; i < barCount; i++)
                {
                    int barHeight = data[i];
                    int x = originX + i * (barWidth + spacing);
                    int y = originY - barHeight;
                    Aspose.Imaging.Rectangle barRect = new Aspose.Imaging.Rectangle(x, y, barWidth, barHeight);
                    using (SolidBrush brush = new SolidBrush(Aspose.Imaging.Color.Blue))
                    {
                        graphics.FillRectangle(brush, barRect);
                    }

                    Aspose.Imaging.Font font = new Aspose.Imaging.Font("Arial", 12);
                    string label = data[i].ToString();
                    graphics.DrawString(label, font, new SolidBrush(Aspose.Imaging.Color.Black), new Aspose.Imaging.Point(x + barWidth / 2 - 10, y - 20));
                }

                image.Save(outputPath, new PdfOptions());
            }

            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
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
 * 1. When you need to generate a sales‑by‑region bar chart using Aspose.Imaging in C# and embed the chart with data labels into a PDF report for stakeholders.
 * 2. When an automated nightly job must create performance‑metrics bar charts with value labels and save them as PDF files for archival using Aspose.Imaging.
 * 3. When a desktop application requires dynamic bar chart images that include data labels and must be exported to PDF for printing without manual intervention.
 * 4. When a financial system needs to produce PDF statements containing annotated bar graphs of quarterly earnings directly from C# code.
 * 5. When a documentation generator has to add visual bar charts with data labels to PDF manuals programmatically.
 */
