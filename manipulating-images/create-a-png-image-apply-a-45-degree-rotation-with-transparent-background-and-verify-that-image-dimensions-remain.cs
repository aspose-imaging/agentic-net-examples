// HOW-TO: Rotate PNG 45 Degrees with Transparent Background While Keeping Size in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.png";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            int width = 200;
            int height = 200;

            using (PngImage image = (PngImage)Image.Create(
                new PngOptions { Source = new FileCreateSource(outputPath, false) },
                width, height))
            {
                int originalWidth = image.Width;
                int originalHeight = image.Height;

                image.Rotate(45f, false, Color.Transparent);

                if (image.Width == originalWidth && image.Height == originalHeight)
                {
                    Console.WriteLine("Dimensions unchanged.");
                }
                else
                {
                    Console.WriteLine("Dimensions changed.");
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
 * 1. When you need to generate a PNG graphic, rotate it 45 degrees with a transparent background, and keep the original width and height for UI layout purposes.
 * 2. When creating game sprites that require a diagonal orientation but must remain the same pixel dimensions to match collision maps.
 * 3. When processing scanned PDF pages saved as PNGs that need a 45‑degree tilt for readability while preserving the page size for downstream OCR.
 * 4. When designing web banners that must be tilted for visual effect yet fit into a fixed‑size container without resizing the image.
 * 5. When running a batch job that rotates multiple PNG files with transparent padding and validates that each file’s dimensions stay unchanged for database indexing.
 */
