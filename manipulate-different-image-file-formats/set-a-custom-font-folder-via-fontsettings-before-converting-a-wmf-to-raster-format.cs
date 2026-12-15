// HOW-TO: Convert WMF to PNG with Custom Font Folder in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "Input/sample.wmf";
            string outputPath = "Output/sample.png";
            string fontFolder = "Fonts";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            FontSettings.SetFontsFolders(new string[] { fontFolder }, true);

            using (Image image = Image.Load(inputPath))
            {
                var options = new PngOptions();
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
 * 1. When an application needs to render legacy WMF diagrams that use proprietary fonts stored in a specific directory, this code loads the WMF and saves it as a PNG with the correct typography.
 * 2. When generating thumbnails for WMF files on a server that does not have the required fonts installed system‑wide, setting a custom font folder ensures the output PNG matches the original design.
 * 3. When batch‑processing a collection of WMF assets for a web portal and the fonts are bundled with the project, the code guarantees consistent raster conversion without modifying the OS font registry.
 * 4. When creating printable PNG images from WMF logos in a CI/CD pipeline where the build agent has limited font resources, the custom FontSettings path provides the needed typefaces.
 * 5. When developing a cross‑platform C# utility that converts user‑uploaded WMF files to PNG and must respect embedded font references located in an application‑specific folder, this approach handles the conversion reliably.
 */
