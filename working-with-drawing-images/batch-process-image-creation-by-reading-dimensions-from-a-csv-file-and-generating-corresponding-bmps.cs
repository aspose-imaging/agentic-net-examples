// HOW-TO: Generate Multiple BMP Images from CSV Dimensions Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string csvPath = "input.csv";
            string outputDirectory = "output";

            // Verify input CSV exists
            if (!File.Exists(csvPath))
            {
                Console.Error.WriteLine($"File not found: {csvPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(outputDirectory);

            // Read all lines from CSV
            string[] lines = File.ReadAllLines(csvPath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(',');
                if (parts.Length < 2)
                    continue; // skip malformed lines

                if (!int.TryParse(parts[0].Trim(), out int width))
                    continue;
                if (!int.TryParse(parts[1].Trim(), out int height))
                    continue;

                // Create BMP options
                var bmpOptions = new BmpOptions();
                // You can set additional options here if needed

                // Create image with specified dimensions
                using (Image image = Image.Create(bmpOptions, width, height))
                {
                    // Optionally fill with a solid color (e.g., white)
                    image.Save(Path.Combine(outputDirectory, $"image_{width}x{height}.bmp"));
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
 * 1. When you need to automatically create placeholder BMP files of specific sizes listed in a CSV for UI mock‑ups or testing.
 * 2. When a build pipeline must generate a set of raster images with exact width‑height specifications supplied by a data source.
 * 3. When a reporting tool requires pre‑sized BMP assets for each record and the dimensions are stored in a spreadsheet‑style CSV file.
 * 4. When you want to bulk‑produce bitmap graphics for a game’s sprite sheet based on dimensions defined by designers in a CSV.
 * 5. When an automated script must export a series of blank images for batch processing in downstream image‑analysis workflows.
 */
