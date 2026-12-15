---
name: convert-cdr
description: C# examples for Convert CDR using Aspose.Imaging for .NET
language: csharp
framework: net9.0
parent: ../agents.md
---

# AGENTS - Convert CDR

## Persona

You are a C# developer specializing in image processing using Aspose.Imaging for .NET,
working within the **Convert CDR** category.
This folder contains standalone C# examples for Convert CDR operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;` (30/30 files)
- `using System.IO;` (30/30 files)
- `using Aspose.Imaging;` (30/30 files) ← category-specific
- `using Aspose.Imaging.ImageOptions;` (30/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Cdr;` (6/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Pdf;` (5/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Psd;` (4/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Png;` (3/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Tiff.Enums;` (2/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Jpeg;` (2/30 files) ← category-specific
- `using System.Threading.Tasks;` (1/30 files)
- `using Aspose.Imaging.Sources;` (1/30 files) ← category-specific
- `using Aspose.Imaging.Exif;` (1/30 files) ← category-specific

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-a-single-page-cdr-file-and-save-it-as-a-high-quality-jpg-using-c.cs](./load-a-single-page-cdr-file-and-save-it-as-a-high-quality-jpg-using-c.cs) | `JpegOptions` | Load a single‑page CDR file and save it as a high‑quality JPG using C#. |
| [convert-a-single-page-cdr-file-to-png-while-preserving-transparency-with-a-c-snippet.cs](./convert-a-single-page-cdr-file-to-png-while-preserving-transparency-with-a-c-snippet.cs) | `PngOptions` | Convert a single‑page CDR file to PNG while preserving transparency with a C# sn... |
| [transform-a-single-page-cdr-document-into-a-pdf-embedding-vector-data-via-c-code.cs](./transform-a-single-page-cdr-document-into-a-pdf-embedding-vector-data-via-c-code.cs) | `PdfOptions` | Transform a single‑page CDR document into a PDF, embedding vector data via C# co... |
| [export-a-single-page-cdr-file-to-psd-format-maintaining-layers-using-c.cs](./export-a-single-page-cdr-file-to-psd-format-maintaining-layers-using-c.cs) | `PsdOptions`, `PsdVectorizationOptions`, `VectorRasterizationOptions` | Export a single‑page CDR file to PSD format, maintaining layers using C#. |
| [load-a-multi-page-cdr-file-and-generate-separate-pdf-pages-for-each-vector-page-in-c.cs](./load-a-multi-page-cdr-file-and-generate-separate-pdf-pages-for-each-vector-page-in-c.cs) | `MultiPageOptions`, `PdfOptions`, `VectorRasterizationOptions` | Load a multi‑page CDR file and generate separate PDF pages for each vector page ... |
| [convert-each-page-of-a-multi-page-cdr-document-into-individual-psd-files-preserving-color-depth-in-c.cs](./convert-each-page-of-a-multi-page-cdr-document-into-individual-psd-files-preserving-color-depth-in-c.cs) | `MultiPageOptions`, `PsdOptions`, `VectorRasterizationOptions` | Convert each page of a multi‑page CDR document into individual PSD files preserv... |
| [batch-convert-a-folder-of-cdr-files-to-jpg-images-with-default-settings-using-c.cs](./batch-convert-a-folder-of-cdr-files-to-jpg-images-with-default-settings-using-c.cs) | `JpegOptions` | Batch convert a folder of CDR files to JPG images with default settings using C#... |
| [batch-export-cdr-files-to-png-format-by-iterating-through-a-directory-with-c-loops.cs](./batch-export-cdr-files-to-png-format-by-iterating-through-a-directory-with-c-loops.cs) | `PngOptions` | Batch export CDR files to PNG format by iterating through a directory with C# lo... |
| [combine-multiple-cdr-documents-into-a-single-pdf-preserving-page-order-via-c.cs](./combine-multiple-cdr-documents-into-a-single-pdf-preserving-page-order-via-c.cs) | `PdfOptions` | Combine multiple CDR documents into a single PDF, preserving page order via C#. |
| [batch-transform-a-collection-of-cdr-files-into-separate-psd-files-retaining-original-layer-structure-in-c.cs](./batch-transform-a-collection-of-cdr-files-into-separate-psd-files-retaining-original-layer-structure-in-c.cs) | `PsdOptions`, `PsdVectorizationOptions`, `VectorRasterizationOptions` | Batch transform a collection of CDR files into separate PSD files, retaining ori... |
| [wrap-cdr-to-jpg-conversion-in-try-catch-blocks-to-log-runtime-exceptions-in-c.cs](./wrap-cdr-to-jpg-conversion-in-try-catch-blocks-to-log-runtime-exceptions-in-c.cs) | `JpegOptions` | Wrap CDR‑to‑JPG conversion in try‑catch blocks to log runtime exceptions in C#. |
| [verify-that-a-jpg-file-created-from-cdr-conversion-exists-and-has-non-zero-size-in-c.cs](./verify-that-a-jpg-file-created-from-cdr-conversion-exists-and-has-non-zero-size-in-c.cs) | `JpegOptions` | Verify that a JPG file created from CDR conversion exists and has non‑zero size ... |
| [set-jpeg-quality-to-90-before-saving-a-cdr-conversion-to-jpg-using-c-options.cs](./set-jpeg-quality-to-90-before-saving-a-cdr-conversion-to-jpg-using-c-options.cs) | `JpegOptions` | Set JPEG quality to 90 before saving a CDR conversion to JPG using C# options. |
| [adjust-png-compression-to-maximum-while-converting-a-cdr-file-to-png-in-c.cs](./adjust-png-compression-to-maximum-while-converting-a-cdr-file-to-png-in-c.cs) | `CdrImage`, `PngOptions` | Adjust PNG compression to maximum while converting a CDR file to PNG in C#. |
| [define-custom-pdf-page-size-a4-when-converting-a-multi-page-cdr-document-to-pdf-using-c.cs](./define-custom-pdf-page-size-a4-when-converting-a-multi-page-cdr-document-to-pdf-using-c.cs) | `PdfOptions`, `VectorRasterizationOptions` | Define custom PDF page size A4 when converting a multi‑page CDR document to PDF ... |
| [specify-16-bit-color-depth-for-psd-output-when-converting-a-cdr-file-to-psd-in-c.cs](./specify-16-bit-color-depth-for-psd-output-when-converting-a-cdr-file-to-psd-in-c.cs) | `PsdOptions` | Specify 16‑bit color depth for PSD output when converting a CDR file to PSD in C... |
| [convert-a-cdr-file-from-a-memory-stream-directly-to-jpg-without-intermediate-files-in-c.cs](./convert-a-cdr-file-from-a-memory-stream-directly-to-jpg-without-intermediate-files-in-c.cs) | `JpegOptions` | Convert a CDR file from a memory stream directly to JPG without intermediate fil... |
| [convert-a-cdr-file-from-a-byte-array-to-png-and-output-to-a-memory-stream-in-c.cs](./convert-a-cdr-file-from-a-byte-array-to-png-and-output-to-a-memory-stream-in-c.cs) | `PngOptions` | Convert a CDR file from a byte array to PNG and output to a memory stream in C#. |
| [use-asynchronous-methods-to-convert-a-cdr-file-to-pdf-improving-ui-responsiveness-in-c.cs](./use-asynchronous-methods-to-convert-a-cdr-file-to-pdf-improving-ui-responsiveness-in-c.cs) | `PdfOptions` | Use asynchronous methods to convert a CDR file to PDF, improving UI responsivene... |
| [implement-progress-reporting-while-batch-converting-cdr-files-to-jpg-updating-a-console-progress-bar-in-c.cs](./implement-progress-reporting-while-batch-converting-cdr-files-to-jpg-updating-a-console-progress-bar-in-c.cs) | `JpegOptions` | Implement progress reporting while batch converting CDR files to JPG, updating a... |
| [apply-a-custom-jpeg-encoder-setting-to-embed-exif-metadata-during-cdr-to-jpg-conversion-in-c.cs](./apply-a-custom-jpeg-encoder-setting-to-embed-exif-metadata-during-cdr-to-jpg-conversion-in-c.cs) | `CdrImage`, `JpegOptions` | Apply a custom JPEG encoder setting to embed EXIF metadata during CDR‑to‑JPG con... |
| [preserve-alpha-channel-when-converting-a-cdr-file-to-png-by-configuring-png-options-in-c.cs](./preserve-alpha-channel-when-converting-a-cdr-file-to-png-by-configuring-png-options-in-c.cs) | `PngOptions`, `RasterImage` | Preserve alpha channel when converting a CDR file to PNG by configuring PNG opti... |
| [generate-a-pdf-with-embedded-fonts-when-converting-a-cdr-file-to-pdf-using-c.cs](./generate-a-pdf-with-embedded-fonts-when-converting-a-cdr-file-to-pdf-using-c.cs) | `PdfOptions`, `VectorRasterizationOptions` | Generate a PDF with embedded fonts when converting a CDR file to PDF using C#. |
| [retain-layer-groups-when-exporting-a-cdr-file-to-psd-by-enabling-layer-preservation-in-c.cs](./retain-layer-groups-when-exporting-a-cdr-file-to-psd-by-enabling-layer-preservation-in-c.cs) | `PsdOptions`, `PsdVectorizationOptions`, `VectorRasterizationOptions` | Retain layer groups when exporting a CDR file to PSD by enabling layer preservat... |
| [resize-a-cdr-to-jpg-conversion-output-to-1024-768-pixels-during-saving-in-c.cs](./resize-a-cdr-to-jpg-conversion-output-to-1024-768-pixels-during-saving-in-c.cs) | `JpegOptions`, `VectorRasterizationOptions` | Resize a CDR‑to‑JPG conversion output to 1024×768 pixels during saving in C#. |
| [apply-lossless-compression-to-a-cdr-to-png-conversion-while-maintaining-original-dimensions-in-c.cs](./apply-lossless-compression-to-a-cdr-to-png-conversion-while-maintaining-original-dimensions-in-c.cs) | `PngOptions` | Apply lossless compression to a CDR‑to‑PNG conversion while maintaining original... |
| [set-pdf-version-to-1-7-for-compatibility-when-converting-a-cdr-file-to-pdf-in-c.cs](./set-pdf-version-to-1-7-for-compatibility-when-converting-a-cdr-file-to-pdf-in-c.cs) | `PdfOptions` | Set PDF version to 1.7 for compatibility when converting a CDR file to PDF in C#... |
| [set-psd-resolution-to-300-dpi-for-print-quality-when-converting-a-cdr-file-in-c.cs](./set-psd-resolution-to-300-dpi-for-print-quality-when-converting-a-cdr-file-in-c.cs) | `PsdOptions` | Set PSD resolution to 300 DPI for print quality when converting a CDR file in C#... |
| [ensure-fonts-are-embedded-in-the-pdf-output-when-converting-a-cdr-file-with-embedded-fonts-using-c.cs](./ensure-fonts-are-embedded-in-the-pdf-output-when-converting-a-cdr-file-with-embedded-fonts-using-c.cs) | `PdfOptions` | Ensure fonts are embedded in the PDF output when converting a CDR file with embe... |
| [batch-convert-cdr-files-to-jpg-naming-each-output-with-the-original-filename-plus-timestamp-in-c.cs](./batch-convert-cdr-files-to-jpg-naming-each-output-with-the-original-filename-plus-timestamp-in-c.cs) | `JpegOptions` | Batch convert CDR files to JPG, naming each output with the original filename pl... |

## Category Statistics
- Total examples: 30
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `CdrImage`
- `CdrLoadOptions`
- `CdrRasterizationOptions`
- `JpegImage`
- `JpegOptions`
- `LoadOptions`
- `MultiPageOptions`
- `PdfCoreOptions`
- `PdfOptions`
- `PngOptions`
- `PsdOptions`
- `PsdVectorizationOptions`
- `RasterImage`
- `VectorRasterizationOptions`

## Failed Tasks

All tasks passed ✅



## Use Cases
- When you need to shrink CorelDRAW files for web delivery, you can **convert CDR to PNG with maximum compression in C#** by setting `PngOptions.CompressionLevel` to the highest value, as shown in the “adjust‑png‑compression‑to‑maximum‑while‑converting‑a‑cdr‑file‑to‑png‑in‑c.cs” example.  
- If preserving every pixel is critical—such as for archival of design assets—you can perform a **CDR to PNG lossless compression using Aspose.Imaging C#** by using `PngOptions` with `CompressionLevel = 0` and disabling any color reduction, demonstrated in the “apply‑lossless‑compression‑to‑a‑cdr‑to‑png‑conversion‑while‑maintaining‑original‑dimensions‑in‑c.cs” snippet.  
- For automated pipelines that generate product thumbnails, the **batch convert CDR files to JPG with timestamped filenames in C#** pattern lets you iterate over a folder, convert each `.cdr` to `.jpg`, and append `DateTime.Now:yyyyMMddHHmmss` to the output name, as illustrated in the “batch‑convert‑cdr‑files‑to‑jpg‑naming‑each‑output‑with‑the‑original‑filename‑plus‑timestamp‑in‑c.cs” file.  
- When a design team needs to hand off layered artwork to Photoshop, the **convert CDR to PSD retaining original layer structure C#** approach uses `PsdOptions` and the `ExportLayers` flag to keep each CorelDRAW layer intact, which is the core of the “batch‑transform‑a‑collection‑of‑cdr‑files‑into‑separate‑psd‑files‑retaining‑original‑layer‑structure‑in‑c.cs” example.  
- If you are building a service that streams images directly to a client without touching the file system, you can **adjust PNG compression while converting CDR to PNG in C#** by loading the CDR into a `MemoryStream`, applying custom `PngOptions`, and returning the resulting stream, as demonstrated in the “convert‑a‑cdr‑file‑from‑a‑byte‑array‑to‑png‑and‑output‑to‑a‑memory‑stream‑in‑c.cs” code.

## Related Categories
The techniques for handling CorelDRAW files often overlap with other raster‑to‑raster conversions, so you may find the **[Convert Raster Image](../convert-raster-image/)** examples useful when you need to work with PNG or JPG files after the initial CDR conversion.  
If your workflow involves vector sources like SVG before reaching CDR, the **[Convert Svg To Raster Images](../convert-svg-to-raster-images/)** category shows how to rasterize SVGs with fine‑grained compression control, which can be combined with the CDR‑to‑PNG pipelines above.  
For scenarios where you need to embed the resulting images into PDFs or other document formats, the **[Working With Drawing Images](../working-with-drawing-images/)** section provides guidance on handling multi‑page drawings and preserving drawing metadata across formats.


## Operations Covered
- Convert CDR to PNG with maximum compression  
- Convert CDR to PNG using lossless compression while keeping original dimensions  
- Convert single‑page CDR to transparent PNG  
- Convert CDR byte array to PNG and write to a memory stream  
- Batch convert multiple CDR files to JPEG with timestamped filenames  
- Batch convert multiple CDR files to PSD while preserving layer structure  
- Convert multi‑page CDR document to PDF with custom A4 page size  
- Apply custom image‑saving options (e.g., compression level, quality) during conversion

## Supported Formats
- **CDR** – source CorelDRAW file format used as the input for all conversions.  
- **PNG** – target format for high‑compression, lossless, and transparency‑preserving conversions.  
- **JPEG** – target format for batch conversion of CDR files to raster images.  
- **JPG** – same as JPEG, used in filename examples.  
- **PSD** – target format for batch conversion while keeping original layers.  
- **PDF** – target format for multi‑page CDR to PDF conversion with custom page size.

## API Classes Used
- `Image` — base class that loads a CDR file and provides the `Save` method for conversion.  
- `PngOptions` — defines PNG‑specific saving parameters such as `CompressionLevel`.  
- `JpegOptions` — defines JPEG‑specific saving parameters such as `Quality`.  
- `PsdOptions` — defines PSD‑specific saving parameters, enabling layer preservation.  
- `PdfOptions` — defines PDF‑specific saving parameters, including page size settings.  
- `FileCreateSource` — represents a file‑based source used to load a CDR image from disk.  
- `MemoryStream` (used together with Aspose.Imaging) — holds the converted PNG data in memory instead of a physical file.  
- `CdrImage` (implicitly via `Image.Load` for CDR) — represents the loaded CorelDRAW document that can be saved to other formats.


## Get Started

Ready to try Convert Cdr conversions on your own files with Aspose.Imaging for .NET?

```bash
dotnet add package Aspose.Imaging
```

| Resource | Link |
|----------|------|
| 📖 Documentation | [docs.aspose.com/imaging/net](https://docs.aspose.com/imaging/net/) |
| 📦 NuGet Package | [www.nuget.org/packages/aspose.imaging](https://www.nuget.org/packages/aspose.imaging) |
| 🚀 Release Notes | [releases.aspose.com/imaging/net](https://releases.aspose.com/imaging/net/) |
| 🌐 Online Apps | [products.aspose.app/imaging/family](https://products.aspose.app/imaging/family/) |
| 🔑 Free Temporary License | [purchase.aspose.com/temporary-license](https://purchase.aspose.com/temporary-license) |
| 🤝 Consulting (paid implementation help) | [consulting.aspose.com](https://consulting.aspose.com/) |


## Developer Q&A

### Q: What exception is caught when converting a CDR file to PNG with maximum compression using Aspose.Imaging in C#?  
The code catches a generic `Exception`, which may include `ImageLoadException` if the CDR cannot be read or `ImageSaveException` if saving the PNG fails. → See: [adjust-png-compression-to-maximum-while-converting-a-cdr-file-to-png-in-c.cs](./adjust-png-compression-to-maximum-while-converting-a-cdr-file-to-png-in-c.cs)

### Q: How can I convert a CDR byte array directly to a PNG memory stream using Aspose.Imaging in C#?  
Load the byte array with `Image.Load` and then call `Save` on a `MemoryStream` using `PngOptions`; the stream will contain the PNG image data. → See: [convert-a-cdr-file-from-a-byte-array-to-png-and-output-to-a-memory-stream-in-c.cs](./convert-a-cdr-file-from-a-byte-array-to-png-and-output-to-a-memory-stream-in-c.cs)

### Q: How do I preserve layer information when batch converting multiple CDR files to PSD using Aspose.Imaging in C#?  
Use `CdrImage` to load each file and save with `PsOptions` where `ExportLayers = true`; this retains the original CorelDRAW layers in the PSD output. → See: [batch-transform-a-collection-of-cdr-files-into-separate-psd-files-retaining-original-layer-structure-in-c.cs](./batch-transform-a-collection-of-cdr-files-into-separate-psd-files-retaining-original-layer-structure-in-c.cs)

### Q: What happens if I set a custom A4 page size when converting a multi‑page CDR document to PDF with Aspose.Imaging in C#?  
Setting `PdfOptions.PageSize` to `PdfPageSize.A4` forces each PDF page to use A4 dimensions, scaling the original CDR pages to fit if they differ. → See: [define-custom-pdf-page-size-a4-when-converting-a-multi-page-cdr-document-to-pdf-using-c.cs](./define-custom-pdf-page-size-a4-when-converting-a-multi-page-cdr-document-to-pdf-using-c.cs)

### Q: How can I add a timestamp to the filename of each JPG produced when batch converting CDR files in C#?  
The code appends `DateTime.Now.ToString("yyyyMMddHHmmss")` to the original filename before saving each JPG, creating unique timestamped output files. → See: [batch-convert-cdr-files-to-jpg-naming-each-output-with-the-original-filename-plus-timestamp-in-c.cs](./batch-convert-cdr-files-to-jpg-naming-each-output-with-the-original-filename-plus-timestamp-in-c.cs)

<!-- AUTOGENERATED:START -->
Updated: 2026-12-14 | Run: `20261214_132558` | Examples: 30
<!-- AUTOGENERATED:END -->