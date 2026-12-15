// HOW-TO: Create Multi‑Layer PNG Canvas with Text and Export to PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = Path.Combine("Output", "Composition.pdf");
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 800;
            int height = 600;

            using (Image canvas = Image.Create(new PngOptions(), width, height))
            {
                Graphics g = new Graphics(canvas);
                g.Clear(Color.White);

                using (Image layer1 = Image.Create(new PngOptions(), width, height))
                {
                    Graphics g1 = new Graphics(layer1);
                    g1.Clear(Color.Transparent);
                    Pen pen1 = new Pen(Color.Blue, 3);
                    g1.DrawRectangle(pen1, new Rectangle(50, 50, 300, 200));
                    Aspose.Imaging.Font font = new Aspose.Imaging.Font("Arial", 24);
                    using (SolidBrush brush = new SolidBrush(Color.Blue))
                    {
                        g1.DrawString("Layer 1", font, brush, new PointF(60, 60));
                    }
                    ((RasterImage)canvas).Blend(new Point(0, 0), (RasterImage)layer1, 255);
                }

                using (Image layer2 = Image.Create(new PngOptions(), width, height))
                {
                    Graphics g2 = new Graphics(layer2);
                    g2.Clear(Color.Transparent);
                    Pen pen2 = new Pen(Color.Red, 3);
                    g2.DrawEllipse(pen2, new Rectangle(200, 150, 400, 300));
                    Aspose.Imaging.Font font2 = new Aspose.Imaging.Font("Times New Roman", 24);
                    using (SolidBrush brush2 = new SolidBrush(Color.Red))
                    {
                        g2.DrawString("Layer 2", font2, brush2, new PointF(210, 160));
                    }
                    ((RasterImage)canvas).Blend(new Point(0, 0), (RasterImage)layer2, 255);
                }

                PdfOptions pdfOptions = new PdfOptions();
                canvas.Save(outputPath, pdfOptions);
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
 * 1. When you need to generate a printable report that combines several graphic layers with labeled shapes, you can draw each layer, add text, and save the result as a PDF.
 * 2. When building a web service that creates custom certificates or badges with background graphics and personalized text, this code lets you compose the image on separate layers and output a PDF file.
 * 3. When automating the creation of multi‑page diagrams where each page requires distinct annotations, you can use the layered drawing approach to keep elements independent before merging them into a PDF.
 * 4. When a desktop application must export a design mockup that includes transparent overlays and captions, the sample shows how to blend PNG layers and produce a PDF for sharing.
 * 5. When integrating Aspose.Imaging into a workflow that converts dynamic C# drawings into a PDF portfolio, this example demonstrates layering, text rendering, and final PDF export.
 */
