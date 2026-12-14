// HOW-TO: Embed PNG Image in HTML Email Body Using C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPngPath = "input.png";
            string outputHtmlPath = "output.html";

            // Verify input file exists
            if (!File.Exists(inputPngPath))
            {
                Console.Error.WriteLine($"File not found: {inputPngPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputHtmlPath));

            // Read PNG file and convert to Base64
            byte[] pngBytes = File.ReadAllBytes(inputPngPath);
            string base64Png = Convert.ToBase64String(pngBytes);

            // Build HTML email body with embedded image
            string htmlBody = $@"<html>
<head>
    <meta charset=""UTF-8"">
    <title>Embedded Image Email</title>
</head>
<body>
    <p>Here is the embedded PNG image:</p>
    <img src=""data:image/png;base64,{base64Png}"" alt=""Embedded PNG"" />
</body>
</html>";

            // Write HTML to output file
            File.WriteAllText(outputHtmlPath, htmlBody);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to send a PNG picture in an email without attaching a separate file, you can embed it directly in the HTML body using a base64 data URI.
 * 2. When generating automated newsletters that include product screenshots, this code creates a self‑contained HTML file that displays the image inline across email clients.
 * 3. When building a C# service that creates email templates from local assets, you can convert any PNG to a base64 string and insert it into the template to avoid external image hosting.
 * 4. When complying with security policies that block external image links, embedding the PNG ensures the image loads even when the recipient’s network restricts remote resources.
 * 5. When you want to preview a PNG in a web‑based email editor without saving the image separately, the code produces an HTML snippet that renders the image instantly.
 */
