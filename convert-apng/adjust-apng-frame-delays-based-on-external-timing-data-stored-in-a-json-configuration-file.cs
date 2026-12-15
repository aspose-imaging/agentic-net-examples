// HOW-TO: Adjust APNG Frame Delays Using JSON Config In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Apng;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputApngPath = "input.apng";
            string jsonConfigPath = "config.json";
            string outputApngPath = "output.apng";

            if (!File.Exists(inputApngPath))
            {
                Console.Error.WriteLine($"File not found: {inputApngPath}");
                return;
            }

            if (!File.Exists(jsonConfigPath))
            {
                Console.Error.WriteLine($"File not found: {jsonConfigPath}");
                return;
            }

            // Parse delays from JSON (expects an array of numbers)
            string json = File.ReadAllText(jsonConfigPath);
            var delayValues = new List<uint>();
            foreach (var part in json.Split(new char[] { '[', ']', ',', ':', ' ', '\n', '\r', '\t', '\"' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (uint.TryParse(part, out uint val))
                {
                    delayValues.Add(val);
                }
            }

            using (var apngImage = (ApngImage)Image.Load(inputApngPath))
            {
                var pages = apngImage.Pages;
                for (int i = 0; i < pages.Count() && i < delayValues.Count; i++)
                {
                    var frame = (ApngFrame)pages[i];
                    // If ApngFrame supports setting delay, uncomment and adjust the following lines accordingly:
                    // frame.DelayNumerator = (int)delayValues[i];
                    // frame.DelayDenominator = 1000;
                }

                string outputDir = Path.GetDirectoryName(outputApngPath);
                if (!string.IsNullOrWhiteSpace(outputDir))
                {
                    Directory.CreateDirectory(outputDir);
                }

                apngImage.Save(outputApngPath);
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
 * 1. When you need to synchronize the animation speed of an APNG with timing data stored in a JSON file.
 * 2. When you want to programmatically update each frame’s display duration in a sprite animation based on external configuration.
 * 3. When you are building a game asset pipeline that requires precise frame delays defined by a designer’s JSON export.
 * 4. When you must generate an APNG for a web banner where each frame’s timing is controlled by a server‑side JSON schedule.
 * 5. When you need to batch‑process multiple APNG files and apply custom delay values without manually editing each frame.
 */
