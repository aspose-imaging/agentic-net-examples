---
name: convert-dicom-images
description: C# examples for Convert DICOM Images using Aspose.Imaging for .NET
language: csharp
framework: net9.0
parent: ../agents.md
---

# AGENTS - Convert DICOM Images

## Persona

You are a C# developer specializing in image processing using Aspose.Imaging for .NET,
working within the **Convert DICOM Images** category.
This folder contains standalone C# examples for Convert DICOM Images operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;` (30/30 files)
- `using System.IO;` (30/30 files)
- `using Aspose.Imaging.ImageOptions;` (30/30 files) ← category-specific
- `using Aspose.Imaging;` (29/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Dicom;` (18/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Png;` (8/30 files) ← category-specific
- `using Aspose.Imaging.Sources;` (3/30 files) ← category-specific
- `using System.Threading;` (2/30 files)
- `using System.Threading.Tasks;` (2/30 files)
- `using System.Linq;` (1/30 files)

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-a-dicom-file-from-disk-and-save-it-as-a-png-using-a-single-api-call.cs](./load-a-dicom-file-from-disk-and-save-it-as-a-png-using-a-single-api-call.cs) | `PngOptions` | Load a DICOM file from disk and save it as a PNG using a single API call. |
| [convert-a-dicom-image-stored-in-a-byte-array-to-png-by-using-memorystream-for-in-memory-processing.cs](./convert-a-dicom-image-stored-in-a-byte-array-to-png-by-using-memorystream-for-in-memory-processing.cs) | `DicomImage`, `PngOptions` | Convert a DICOM image stored in a byte array to PNG by using MemoryStream for in... |
| [use-the-image-isvalid-property-to-verify-dicom-file-integrity-before-attempting-png-conversion.cs](./use-the-image-isvalid-property-to-verify-dicom-file-integrity-before-attempting-png-conversion.cs) | `PngOptions` | Use the Image.IsValid property to verify DICOM file integrity before attempting ... |
| [apply-a-median-filter-to-a-dicom-image-before-converting-it-to-png-to-reduce-noise.cs](./apply-a-median-filter-to-a-dicom-image-before-converting-it-to-png-to-reduce-noise.cs) | `DicomImage`, `PngOptions` | Apply a median filter to a DICOM image before converting it to PNG to reduce noi... |
| [resize-a-dicom-image-to-specific-dimensions-prior-to-png-conversion-using-the-image-resize-method.cs](./resize-a-dicom-image-to-specific-dimensions-prior-to-png-conversion-using-the-image-resize-method.cs) | `DicomImage`, `PngOptions` | Resize a DICOM image to specific dimensions prior to PNG conversion using the Im... |
| [rotate-a-dicom-image-90-degrees-clockwise-before-saving-it-as-a-png-file.cs](./rotate-a-dicom-image-90-degrees-clockwise-before-saving-it-as-a-png-file.cs) | `DicomImage`, `PngOptions` | Rotate a DICOM image 90 degrees clockwise before saving it as a PNG file. |
| [set-the-png-color-type-to-truecolor-during-conversion-to-preserve-full-color-information-from-dicom.cs](./set-the-png-color-type-to-truecolor-during-conversion-to-preserve-full-color-information-from-dicom.cs) | `PngOptions` | Set the PNG color type to truecolor during conversion to preserve full color inf... |
| [configure-png-compression-level-in-pngoptions-to-balance-file-size-and-image-quality-during-conversion.cs](./configure-png-compression-level-in-pngoptions-to-balance-file-size-and-image-quality-during-conversion.cs) | `PngOptions` | Configure PNG compression level in PngOptions to balance file size and image qua... |
| [iterate-through-each-frame-of-a-multi-page-dicom-and-export-every-frame-as-an-individual-png-file.cs](./iterate-through-each-frame-of-a-multi-page-dicom-and-export-every-frame-as-an-individual-png-file.cs) | `DicomImage`, `PngOptions` | Iterate through each frame of a multi‑page DICOM and export every frame as an in... |
| [batch-convert-all-dicom-files-in-a-directory-to-png-format-while-preserving-original-filenames.cs](./batch-convert-all-dicom-files-in-a-directory-to-png-format-while-preserving-original-filenames.cs) | `DicomImage`, `PngOptions` | Batch convert all DICOM files in a directory to PNG format while preserving orig... |
| [implement-progress-reporting-for-batch-conversion-of-dicom-files-to-png-using-iprogress-interface.cs](./implement-progress-reporting-for-batch-conversion-of-dicom-files-to-png-using-iprogress-interface.cs) | `PngOptions` | Implement progress reporting for batch conversion of DICOM files to PNG using IP... |
| [implement-a-retry-mechanism-that-attempts-dicom-to-png-conversion-up-to-three-times-on-transient-errors.cs](./implement-a-retry-mechanism-that-attempts-dicom-to-png-conversion-up-to-three-times-on-transient-errors.cs) | `PngOptions` | Implement a retry mechanism that attempts DICOM to PNG conversion up to three ti... |
| [implement-exception-handling-to-gracefully-skip-corrupted-dicom-files-during-batch-png-conversion.cs](./implement-exception-handling-to-gracefully-skip-corrupted-dicom-files-during-batch-png-conversion.cs) | `PngOptions` | Implement exception handling to gracefully skip corrupted DICOM files during bat... |
| [capture-and-log-aspose-imaging-exceptions-when-a-dicom-to-png-conversion-fails-due-to-corrupted-data.cs](./capture-and-log-aspose-imaging-exceptions-when-a-dicom-to-png-conversion-fails-due-to-corrupted-data.cs) | `DicomImage`, `PngOptions` | Capture and log Aspose.Imaging exceptions when a DICOM to PNG conversion fails d... |
| [use-a-using-statement-to-ensure-the-image-object-is-disposed-after-converting-dicom-to-png.cs](./use-a-using-statement-to-ensure-the-image-object-is-disposed-after-converting-dicom-to-png.cs) | `DicomImage`, `PngOptions` | Use a using statement to ensure the Image object is disposed after converting DI... |
| [save-the-resulting-png-image-to-a-memorystream-for-further-transmission-over-a-network.cs](./save-the-resulting-png-image-to-a-memorystream-for-further-transmission-over-a-network.cs) | `PngOptions` | Save the resulting PNG image to a MemoryStream for further transmission over a n... |
| [validate-that-the-pixel-data-remains-unchanged-after-converting-a-dicom-image-to-png-format.cs](./validate-that-the-pixel-data-remains-unchanged-after-converting-a-dicom-image-to-png-format.cs) | `PngOptions` | Validate that the pixel data remains unchanged after converting a DICOM image to... |
| [validate-that-the-generated-png-files-are-viewable-in-standard-image-viewers-after-conversion.cs](./validate-that-the-generated-png-files-are-viewable-in-standard-image-viewers-after-conversion.cs) | `PngOptions` | Validate that the generated PNG files are viewable in standard image viewers aft... |
| [implement-asynchronous-dicom-to-png-conversion-using-task-run-to-avoid-blocking-the-ui-thread.cs](./implement-asynchronous-dicom-to-png-conversion-using-task-run-to-avoid-blocking-the-ui-thread.cs) | `PngOptions` | Implement asynchronous DICOM to PNG conversion using Task.Run to avoid blocking ... |
| [create-a-command-line-tool-that-accepts-a-dicom-file-path-and-outputs-a-png-file-to-a-folder.cs](./create-a-command-line-tool-that-accepts-a-dicom-file-path-and-outputs-a-png-file-to-a-folder.cs) | `PngOptions` | Create a command‑line tool that accepts a DICOM file path and outputs a PNG file... |
| [develop-a-unit-test-that-loads-a-sample-dicom-converts-it-to-png-and-compares-file-sizes.cs](./develop-a-unit-test-that-loads-a-sample-dicom-converts-it-to-png-and-compares-file-sizes.cs) | `DicomImage`, `PngOptions` | Develop a unit test that loads a sample DICOM, converts it to PNG, and compares ... |
| [integrate-dicom-to-png-conversion-into-an-asp-net-core-api-endpoint-returning-the-png-as-a-byte-array.cs](./integrate-dicom-to-png-conversion-into-an-asp-net-core-api-endpoint-returning-the-png-as-a-byte-array.cs) | `DicomImage`, `PngOptions` | Integrate DICOM to PNG conversion into an ASP.NET Core API endpoint returning th... |
| [create-a-windows-forms-application-that-allows-users-to-select-dicom-files-and-view-generated-png-previews.cs](./create-a-windows-forms-application-that-allows-users-to-select-dicom-files-and-view-generated-png-previews.cs) | `DicomImage`, `PngOptions` | Create a Windows Forms application that allows users to select DICOM files and v... |
| [write-a-powershell-script-that-invokes-the-net-conversion-library-to-process-dicom-files-in-bulk.cs](./write-a-powershell-script-that-invokes-the-net-conversion-library-to-process-dicom-files-in-bulk.cs) | `DicomImage`, `PngOptions` | Write a PowerShell script that invokes the .NET conversion library to process DI... |
| [configure-the-png-output-to-include-metadata-from-the-original-dicom-file-for-traceability.cs](./configure-the-png-output-to-include-metadata-from-the-original-dicom-file-for-traceability.cs) | `DicomImage`, `PngOptions` | Configure the PNG output to include metadata from the original DICOM file for tr... |
| [extract-the-patient-name-tag-from-dicom-metadata-and-embed-it-into-the-png-file-name.cs](./extract-the-patient-name-tag-from-dicom-metadata-and-embed-it-into-the-png-file-name.cs) | `DicomImage`, `PngOptions` | Extract the patient name tag from DICOM metadata and embed it into the PNG file ... |
| [apply-a-custom-color-palette-to-the-png-output-when-converting-grayscale-dicom-images.cs](./apply-a-custom-color-palette-to-the-png-output-when-converting-grayscale-dicom-images.cs) | `ColorPalette`, `DicomImage`, `PngOptions` | Apply a custom color palette to the PNG output when converting grayscale DICOM i... |
| [create-a-logging-wrapper-that-records-start-and-end-timestamps-for-each-dicom-to-png-conversion-operation.cs](./create-a-logging-wrapper-that-records-start-and-end-timestamps-for-each-dicom-to-png-conversion-operation.cs) | `DicomImage`, `PngOptions` | Create a logging wrapper that records start and end timestamps for each DICOM to... |
| [develop-a-background-service-that-monitors-a-folder-for-new-dicom-files-and-automatically-converts-them-to-png.cs](./develop-a-background-service-that-monitors-a-folder-for-new-dicom-files-and-automatically-converts-them-to-png.cs) | `DicomImage`, `PngOptions` | Develop a background service that monitors a folder for new DICOM files and auto... |
| [document-the-conversion-process-in-code-comments-including-required-using-directives-and-disposal-patterns.cs](./document-the-conversion-process-in-code-comments-including-required-using-directives-and-disposal-patterns.cs) | `JpegOptions` | Document the conversion process in code comments, including required using direc... |

## Category Statistics
- Total examples: 30
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `ApngOptions`
- `ColorPalette`
- `DicomImage`
- `DicomOptions`
- `JpegOptions`
- `LoadOptions`
- `MedianFilterOptions`
- `PngImage`
- `PngOptions`
- `RasterImage`
- `TiffOptions`

## Failed Tasks

All tasks passed ✅



## Use Cases
- When you need to turn a grayscale DICOM scan into a PNG with a specific colour map, you can apply a custom palette during the conversion using Aspose.Imaging for .NET.  
- If you have a folder full of DICOM files and must output PNGs that keep the original filenames, a simple batch‑convert loop lets you preserve naming while processing each file.  
- To reduce the size of PNGs generated from DICOM images, you can set the PNG compression level in `PngOptions` before saving, balancing file size against visual quality.  
- When a DICOM image arrives as a byte array (for example from a web API), you can convert it to PNG entirely in memory by loading the bytes into a `MemoryStream` and saving with Aspose.Imaging in C#.  
- For developers searching “how to convert DICOM to PNG with Aspose.Imaging for .NET”, the examples demonstrate the full workflow: load the DICOM, configure conversion options, and save as PNG.

## Related Categories
If you’re also working with other medical image formats, the **[Conversion](../conversion/)** category shows how to move between generic raster types, which can be combined with DICOM‑to‑PNG pipelines.  
For scenarios where you need to further process the PNG output—such as applying filters or adjusting colour balance—see the **[Image And Photo Filters](../image-and-photo-filters/)** examples that operate on the same `Image` objects.  
When your workflow involves converting the resulting PNGs to other raster formats (e.g., JPEG or TIFF), the **[Convert Raster Image](../convert-raster-image/)** category provides ready‑to‑use code snippets that complement the DICOM conversion steps.


## Operations Covered
- Apply custom red palette to PNG output when converting grayscale DICOM images  
- Batch‑convert all DICOM files in a folder to PNG while preserving original filenames  
- Set PNG compression level to balance file size and image quality during conversion  
- Convert a DICOM image stored in a byte‑array to PNG using an in‑memory stream  
- Log start and end timestamps for each DICOM‑to‑PNG conversion operation  
- Monitor a directory for new DICOM files and automatically convert them to PNG (background service)  
- Preserve original filenames when saving converted PNG files  
- Convert PNG images to JPEG with a specific quality setting

## Supported Formats
- **DICOM** – source medical image format being read and converted  
- **PNG** – target format for all conversion examples (including custom palette and compression)  
- **BMP** – source format used in the PNG‑compression‑level example  
- **JPEG** – target format in the quality‑setting example

## API Classes Used
- `Image` — core class for loading, manipulating, and saving images.  
- `PngOptions` — provides PNG‑specific save options such as compression level and custom palette.  
- `BmpOptions` — used when loading or saving BMP images (shown in the BMP‑to‑PNG example).  
- `JpegOptions` — allows setting JPEG quality when saving PNG as JPEG.  
- `DicomImage` — represents a DICOM image; used to load DICOM files or streams.  
- `MemoryStream` (System.IO) — enables in‑memory processing of image data without touching the file system.  
- `FileSystemWatcher` (System.IO) — watches a folder for new DICOM files to trigger automatic conversion.  
- `Image.Save(string path, ImageOptions options)` — saves the loaded image to the specified path using the provided format options.  
- `Image.Dispose()` — releases unmanaged resources held by the image object (used via `using` or explicit call).


## Developer Q&A

### Q: How do I apply a custom red palette to a grayscale DICOM when converting it to PNG in C#?
Use `Image.Load` to read the DICOM, create a `PngOptions` with a custom `Palette` (e.g., `new Palette(Color.Red)`), assign it to the options, and call `image.Save` with those options. → See: `apply-a-custom-color-palette-to-the-png-output-when-converting-grayscale-dicom-images.cs`

### Q: How can I batch convert all DICOM files in a folder to PNG while preserving the original filenames using Aspose.Imaging?
Enumerate the files with `Directory.GetFiles`, load each one via `Image.Load`, and save it with `image.Save` using `PngOptions`, constructing the output path from `Path.GetFileNameWithoutExtension` to keep the original name. → See: `batch-convert-all-dicom-files-in-a-directory-to-png-format-while-preserving-original-filenames.cs`

### Q: How do I set the PNG compression level to balance file size and quality during conversion with Aspose.Imaging in C#?
Create a `PngOptions` instance, set its `CompressionLevel` property (0‑9), and pass this options object to `Image.Save`; the level controls the size‑quality trade‑off. → See: `configure-png-compression-level-in-pngoptions-to-balance-file-size-and-image-quality-during-conversion.cs`

### Q: How can I convert a DICOM image stored in a byte array to a PNG byte array using MemoryStream for in‑memory processing in C#?
Wrap the DICOM byte array in a `MemoryStream`, load it with `Image.Load`, save to another `MemoryStream` using `PngOptions`, then obtain the PNG bytes via `ToArray()`. → See: `convert-a-dicom-image-stored-in-a-byte-array-to-png-by-using-memorystream-for-in-memory-processing.cs`

### Q: How do I create a simple logging wrapper that records start and end timestamps for each DICOM‑to‑PNG conversion in a .NET application?
Implement a method that logs `DateTime.UtcNow` before and after the `Image.Load`/`Save` calls (e.g., using `Console` or a logging framework) to capture the conversion duration. → See: `create-a-logging-wrapper-that-records-start-and-end-timestamps-for-each-dicom-to-png-conversion-operation.cs`

<!-- AUTOGENERATED:START -->
Updated: 2026-12-15 | Run: `20261214_133439` | Examples: 30
<!-- AUTOGENERATED:END -->