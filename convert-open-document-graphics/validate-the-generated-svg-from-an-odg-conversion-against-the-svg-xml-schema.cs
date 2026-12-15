// HOW-TO: Validate SVG Generated From ODG Conversion Using C# And Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using System.Xml;
using System.Xml.Schema;

class Program
{
    static void Main()
    {
        string inputPath = "input/input.odg";
        string outputPath = "output/output.svg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                var options = new SvgOptions();
                image.Save(outputPath, options);
            }

            bool isValid = true;
            var settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema
            };
            settings.Schemas.Add(null, "http://www.w3.org/2000/svg");
            settings.ValidationEventHandler += (sender, e) =>
            {
                isValid = false;
                Console.Error.WriteLine($"Validation {e.Severity}: {e.Message}");
            };

            using (var reader = XmlReader.Create(outputPath, settings))
            {
                while (reader.Read()) { }
            }

            if (isValid)
            {
                Console.WriteLine("SVG validation succeeded.");
            }
            else
            {
                Console.WriteLine("SVG validation failed.");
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
 * 1. When you need to ensure that an SVG file produced from an OpenDocument Graphic (ODG) meets the official SVG XML schema before publishing it on a website.
 * 2. When a batch conversion tool must automatically convert ODG diagrams to SVG and verify their validity to prevent rendering errors in browsers.
 * 3. When integrating Aspose.Imaging into a C# application that generates SVG assets and you want to catch malformed SVG output early in the pipeline.
 * 4. When performing quality assurance on exported graphics from a design workflow, checking that each SVG conforms to the W3C schema to satisfy compliance audits.
 * 5. When building a server‑side service that receives ODG files, converts them to SVG, and needs to reject any SVG that fails schema validation to maintain data integrity.
 */
