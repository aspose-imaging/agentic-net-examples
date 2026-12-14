// HOW-TO: Validate OTG to SVG Conversion Against SVG Schema in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace SvgValidator
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.otg";
                string outputPath = "output.svg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);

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
                settings.ValidationFlags |= XmlSchemaValidationFlags.ProcessInlineSchema;
                settings.ValidationFlags |= XmlSchemaValidationFlags.ProcessSchemaLocation;
                settings.ValidationEventHandler += (sender, e) =>
                {
                    isValid = false;
                    Console.Error.WriteLine($"Validation {e.Severity}: {e.Message}");
                };
                settings.Schemas.Add(null, "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.xsd");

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
}

/*
 * Real-World Use Cases:
 * 1. When you need to ensure an OTG file exported from a vector graphics editor produces a standards‑compliant SVG for web display.
 * 2. When a server‑side C# service must convert proprietary OTG diagrams to SVG and verify they meet the W3C SVG 1.1 schema before storing them.
 * 3. When automated tests require checking that generated SVG files from batch OTG conversions are free of schema errors to prevent rendering issues in browsers.
 * 4. When integrating Aspose.Imaging into a CI pipeline to validate that every SVG output from OTG sources passes XML schema validation before deployment.
 * 5. When a desktop application needs to convert user‑uploaded OTG files to SVG and reject files that do not conform to the official SVG XML schema.
 */
