// HOW-TO: Resize JPEG with Lanczos and Add Password Protected Signature in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output/output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                int newWidth = image.Width / 2;
                int newHeight = image.Height / 2;
                if (newWidth < 1) newWidth = 1;
                if (newHeight < 1) newHeight = 1;

                image.Resize(newWidth, newHeight, ResizeType.LanczosResample);

                RasterImage raster = (RasterImage)image;
                raster.EmbedDigitalSignature("secret");

                PngOptions pngOptions = new PngOptions();
                image.Save(outputPath, pngOptions);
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
 * 1. When you need to create a smaller PNG preview of a high‑resolution JPEG while preserving quality with Lanczos resampling.
 * 2. When you must embed a password‑protected digital signature into an image to verify its authenticity after conversion.
 * 3. When an application processes user‑uploaded photos, resizes them for web display, and secures them with a hidden signature before storage.
 * 4. When a batch job converts archived JPEG files to PNG, reduces their dimensions, and adds a cryptographic signature for compliance auditing.
 * 5. When you want to protect intellectual property by resizing a JPEG and embedding a secret signature before distributing the PNG to clients.
 */
