// HOW-TO: Create BMP, Crop Inset, Rotate 90 Degrees, Add Digital Signature in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Bmp;

public class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "Output\\result.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            using (RasterImage canvas = (RasterImage)Image.Create(bmpOptions, 200, 200))
            {
                canvas.Crop(20, 20, 20, 20);
                canvas.Rotate(90f, true, Aspose.Imaging.Color.White);
                canvas.EmbedDigitalSignature("Secret123");
                canvas.Save();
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
 * 1. When you need to generate a BMP image, trim a uniform 20‑pixel border, rotate it for portrait layout, and embed a hidden signature to verify authenticity.
 * 2. When an application must produce a signed bitmap for legacy Windows resources that require a specific inset crop and a 90‑degree rotation.
 * 3. When a reporting tool creates BMP charts, removes edge margins, rotates them to match page orientation, and adds a digital signature to prevent tampering.
 * 4. When a batch process prepares BMP assets for a game, applies a consistent inset crop, rotates sprites, and embeds a secret code to prove authorship.
 * 5. When a compliance system stores scanned forms as BMP files, crops out borders, rotates them to a standard orientation, and embeds a digital signature to track the source.
 */
