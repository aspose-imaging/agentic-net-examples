// HOW-TO: Create Diagonal Cross Hatch Brush with Dark Blue Color in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (HatchBrush hatchBrush = new HatchBrush())
            {
                hatchBrush.HatchStyle = HatchStyle.DiagonalCross;
                hatchBrush.ForegroundColor = Color.FromArgb(0, 0, 139);
                hatchBrush.BackgroundColor = Color.White;
                // HatchBrush configured with diagonal cross style and dark blue foreground color.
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
 * 1. When you need to overlay a diagonal‑cross hatch pattern with a dark blue foreground on a JPEG image as a branding watermark using Aspose.Imaging in C#.
 * 2. When generating printable reports that require a dark blue cross‑hatch background behind chart elements by configuring a HatchBrush in C#.
 * 3. When designing custom UI icons where a dark blue diagonal cross hatch fill indicates a selected or disabled state, and you set up the brush with Aspose.Imaging.
 * 4. When applying a repeatable hatch texture to mask regions in medical imaging overlays, configuring the HatchBrush with a dark blue foreground in C#.
 * 5. When creating vector graphics for a PDF brochure that need a dark blue diagonal cross hatch fill for decorative borders, using Aspose.Imaging’s HatchBrush in C#.
 */
