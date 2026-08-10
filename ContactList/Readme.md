# Contact List PDF Generator

## Overview

The **Contact List** project is a .NET 6 console application that generates a professional PDF document containing alphabetically organized contact information. It demonstrates the use of the **DynamicPDF CoreSuite** library to create formatted reports from structured data.

The application loads contact data, applies a predefined layout template, and outputs a formatted PDF file suitable for printing or distribution.

## Project Purpose

This project showcases:
- **Data-driven PDF generation**: Converting structured contact information into formatted PDF documents
- **Template-based layout**: Using DynamicPDF's layout engine with `.dlex` template files
- **Professional reporting**: Creating organized, categorized reports with contact details

## Key Features

- **Alphabetical Organization**: Contacts are grouped by the first letter of the company name
- **Comprehensive Contact Information**: Includes Customer ID, Company Name, Contact Name, Title, Phone, and Fax
- **Template-based Rendering**: Uses `ContactList.dlex` layout template for consistent formatting
- **Professional Metadata**: PDF document includes Author and Title metadata

## Technology Stack

- **Framework**: .NET 6.0
- **Language**: C#
- **PDF Library**: [ceTe.DynamicPDF.CoreSuite.NET](https://www.dynamicpdf.com/) (v12.45.0)
- **Output Format**: PDF

## Dependencies

### NuGet Packages

- **ceTe.DynamicPDF.CoreSuite.NET v12.45.0**
  - Provides PDF document creation and manipulation
  - Includes layout engine for template-based report generation
  - Supports comprehensive PDF features (metadata, document properties, drawing)

## Project Structure

```
├── Program.cs                  # Application entry point
├── ContactListExampleData.cs   # Sample contact data (organized by letter)
├── ContactList.dlex            # DynamicPDF layout template
├── ContactList.csproj          # Project configuration
└── Readme.md                   # This file
```

## How It Works

1. **Load Layout Template** (`ContactList.dlex`)
   - The `DocumentLayout` class reads the predefined template file
   - Template defines the PDF structure and formatting

2. **Populate Data**
   - Contact groups are organized alphabetically (A-D in the example)
   - Each group contains contact details (name, phone, fax, etc.)
   - Data is passed to the layout via `NameValueLayoutData`

3. **Generate Document**
   - `DocumentLayout.Layout()` applies data to the template
   - Document metadata is set (Author, Title)
   - Output is rendered to `contactlist.pdf`

## Output

The application generates a file named `contactlist.pdf` containing:
- Formatted contact list grouped by company name first letter
- Professional layout based on the `.dlex` template
- Document metadata with author and title information

## Building and Running

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run
```

### Output
The generated PDF file will be saved as `contactlist.pdf` in the application's bin folder.

## API Reference

### Key Classes

#### DocumentLayout (ceTe.DynamicPDF.LayoutEngine)
- **DocumentLayout(string path)**: Initializes layout from template file
- **Layout(NameValueLayoutData data)**: Applies data to template, returns Document

#### NameValueLayoutData (ceTe.DynamicPDF.LayoutEngine)
- **Add(string key, object value)**: Adds named data to pass to layout template

#### Document (ceTe.DynamicPDF)
- **Author**: Sets PDF document author
- **Title**: Sets PDF document title
- **Draw(string path)**: Renders document to PDF file

### Required Using Statements
```csharp
using ceTe.DynamicPDF;
using ceTe.DynamicPDF.LayoutEngine;
```

## Contact Data Model

### ContactGroup
- **Letter**: Grouping letter (A-Z)
- **Contacts**: Collection of contact objects

### Contact
- **CustomerID**: Unique identifier
- **CompanyName**: Company name
- **ContactName**: Person's name
- **ContactTitle**: Job title
- **Phone**: Phone number
- **Fax**: Fax number (optional)

## Notes

- The `.dlex` template file must be in the application's working directory
- Ensure the PDF library is properly licensed for your use case
- Output file is created in the application's current working directory

## DynamicPDF Library Documentation

### Overview
This project uses **ceTe.DynamicPDF.CoreSuite.NET** - a comprehensive .NET library for PDF creation and manipulation. The library provides:

- **PDF Generation**: Create documents from scratch with full control over layout and content
- **Layout Engine (DLEX)**: Template-based PDF generation using `.dlex` XML-based layout files
- **Document Properties**: Set metadata (author, title, subject, keywords)
- **Drawing Capabilities**: Add text, images, shapes, and formatted content to PDFs

### Key Namespaces

- `ceTe.DynamicPDF`: Core PDF document handling
- `ceTe.DynamicPDF.LayoutEngine`: Template-based layout generation

### Official Resources

- **Website**: [DynamicPDF Official Site](https://www.dynamicpdf.com/)
- **Documentation**: [DynamicPDF API Documentation](https://www.dynamicpdf.com/documentation)
- **Layout Engine Guide**: [DLEX Templates Documentation](https://www.dynamicpdf.com/documentation/dlex)
- **Support**: [DynamicPDF Support](https://www.dynamicpdf.com/support)

