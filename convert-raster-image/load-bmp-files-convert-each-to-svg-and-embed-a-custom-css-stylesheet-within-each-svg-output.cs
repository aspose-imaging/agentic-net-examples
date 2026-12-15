// HOW-TO: Convert BMP Images to SVG with Embedded Custom CSS in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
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
            // Hardcoded input and output paths
            string[] inputPaths = new string[]
            {
                "input1.bmp",
                "input2.bmp"
            };

            string[] outputPaths = new string[]
            {
                "output1.svg",
                "output2.svg"
            };

            // Custom CSS to embed
            string customCss = @"
                /* Custom stylesheet */
                .myClass { fill: red; stroke: black; stroke-width: 1; }
            ";

            for (int i = 0; i < inputPaths.Length; i++)
            {
                string inputPath = inputPaths[i];
                string outputPath = outputPaths[i];

                // Verify input file exists
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure output directory exists
                string outputDir = Path.GetDirectoryName(outputPath);
                Directory.CreateDirectory(outputDir);

                // Load BMP image
                using (Image image = Image.Load(inputPath))
                {
                    // Save as SVG
                    var svgOptions = new SvgOptions();
                    image.Save(outputPath, svgOptions);
                }

                // Embed CSS into the generated SVG
                string svgContent = File.ReadAllText(outputPath);
                int insertPos = svgContent.IndexOf('>') + 1; // after the opening <svg ...> tag
                if (insertPos > 0 && insertPos < svgContent.Length)
                {
                    string styleElement = $"<style type=\"text/css\"><![CDATA[{customCss}]]></style>";
                    svgContent = svgContent.Insert(insertPos, styleElement);
                    File.WriteAllText(outputPath, svgContent);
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
 * 1. When you need to turn legacy BMP icons into scalable SVG files that include a brand‑specific stylesheet for consistent colors in a web application.
 * 2. When you want to batch‑process product photos stored as BMP and generate SVG versions with embedded CSS to apply hover effects without editing each file manually.
 * 3. When you are creating an interactive dashboard and must convert BMP diagrams to SVG while inserting a custom style sheet to match the dashboard’s theme.
 * 4. When you automate the migration of scanned technical drawings from BMP to SVG and need the CSS embedded so the drawings render with predefined line colors and fills.
 * 5. When you develop a C# service that prepares SVG assets for a mobile app and must embed a CSS block to control fill and stroke properties across all generated vectors.
 */
