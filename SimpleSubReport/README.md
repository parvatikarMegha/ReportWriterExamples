# SimpleSubReport Example - DynamicPDF ReportWriter

## Project Overview

This project demonstrates how to create a professional PDF report using the **DynamicPDF ReportWriter** library. It showcases a real-world example of building a report from a DLEX (DynamicPDF Layout Express) template, applying data binding, and implementing dynamic styling based on data values.

## Project Purpose

The SimpleSubReport example illustrates the following core capabilities of the DynamicPDF ReportWriter library:

- **Template-Based Reporting**: Loading report layouts from DLEX template files
- **Data Binding**: Populating reports with structured data (NameValueLayoutData)
- **Element Access**: Retrieving and manipulating specific layout elements by ID
- **Event-Driven Styling**: Applying conditional formatting during the layout process
- **Sub-Reports**: Demonstrating composite report structures with sub-report data

## Technology Stack

- **Framework**: .NET (C#)
- **Primary Library**: DynamicPDF ReportWriter
  - Namespace: `ceTe.DynamicPDF`
  - Key Components:
	- `DocumentLayout`: Manages layout templates loaded from DLEX files
	- `RecordBox`: A repeating data container for records within a report
	- `LayoutWriter`: Provides access to data during the layout rendering process
	- `NameValueLayoutData`: Data structure for passing name-value pairs to reports
	- `Document`: The final PDF document output object

## Key Components

### DLEX Template (SimpleSubReport.dlex)
- Defines the report structure and layout
- Contains elements with unique IDs (RecordBox1, RecordBox2, RecordBox3, RecordBox5)
- Controls positioning, size, and initial styling of report elements

### Data Binding
- Uses `NameValueLayoutData` to supply data to the template
- Data is organized hierarchically (e.g., "ProductsByCategory")
- Accessible during layout events through `e.LayoutWriter.Data`

### Dynamic Styling
- Uses the `LayingOut` event on RecordBox elements
- Applies conditional formatting based on data values
- Example: Changes text color to red if "Severity" contains "owner"

## How It Works

1. **Load Template**: Creates a `DocumentLayout` from the DLEX template file
   ```csharp
   DocumentLayout layoutReport = new DocumentLayout("../../../SimpleSubReport.dlex");
   ```

2. **Access Elements**: Retrieves specific layout elements by their unique IDs
   ```csharp
   RecordBox rb = (RecordBox)layoutReport.GetElementById("RecordBox5");
   ```

3. **Attach Event Handlers**: Subscribes to layout events for dynamic processing
   ```csharp
   rb.LayingOut += (sender, e) => { /* Apply conditional formatting */ };
   ```

4. **Prepare Data**: Creates structured data objects for the report
   ```csharp
   NameValueLayoutData layoutData = new NameValueLayoutData();
   layoutData.Add("ProductsByCategory", SimpleSubReportExampleData.ProductsByCategory);
   ```

5. **Render Layout**: Applies data to the template and generates the document
   ```csharp
   Document document = layoutReport.Layout(layoutData);
   ```

6. **Output PDF**: Saves the rendered document to a file
   ```csharp
   document.Draw("simplesubreport.pdf");
   ```

## Running the Project

1. Ensure the DLEX template file exists at: `../../../SimpleSubReport.dlex`
2. Verify the sample data is available via `SimpleSubReportExampleData.ProductsByCategory`
3. Run the application
4. The generated PDF will be output as `simplesubreport.pdf` in the application's working directory

## Output

- **File**: `simplesubreport.pdf`
- **Format**: PDF (Portable Document Format)
- **Properties**:
  - Author: "DynamicPDF ReportWriter"
  - Title: "Simple SubReport Example"

## Error Handling & Important Notes

### Element Access Validation
When retrieving elements by ID, verify the element exists and matches the expected type:
```csharp
RecordBox rb = (RecordBox)layoutReport.GetElementById("RecordBox5");
if (rb != null)
{
	// Safe to use rb
	rb.LayingOut += (sender, e) => { /* ... */ };
}
```

### Common Issues
- **NullReferenceException**: Occurs when accessing properties on elements that don't exist
- **Invalid Template Path**: Verify the DLEX file path is correct relative to the application
- **Missing Data**: Ensure all required data keys are present in the layout data

## Data Structure Example

The data passed to the report follows this structure:
```
NameValueLayoutData
├── ProductsByCategory (collection of sub-reports)
│   ├── Category Records
│   │   ├── Products (sub-records)
│   │   │   ├── Severity (field: e.g., "owner", "user", etc.)
│   │   │   └── ...other fields...
│   │   └── ...other fields...
│   └── ...more categories...
```

## DynamicPDF Library Architecture

### Core Namespaces
- **ceTe.DynamicPDF**: Main PDF generation and document handling
- **ceTe.DynamicPDF.LayoutEngine**: Report layout and template processing
- **ceTe.DynamicPDF.LayoutEngine.LayoutElements**: Individual layout element types (RecordBox, Field, etc.)

### Key Classes for AI Reference

| Class | Namespace | Purpose |
|-------|-----------|---------|
| `DocumentLayout` | ceTe.DynamicPDF.LayoutEngine | Loads and manages DLEX template files |
| `NameValueLayoutData` | ceTe.DynamicPDF.LayoutEngine | Container for report data (name-value pairs) |
| `RecordBox` | ceTe.DynamicPDF.LayoutEngine.LayoutElements | Repeating data element (sub-reports) |
| `Document` | ceTe.DynamicPDF | Final PDF document object |
| `RgbColor` | ceTe.DynamicPDF | Color representation for styling |
| `LayoutWriter` | ceTe.DynamicPDF.LayoutEngine | Provides data access during rendering |

### Common Events
- **RecordBox.LayingOut**: Fired when a RecordBox is being rendered; provides access to current data row via `e.LayoutWriter.Data`

### Important Methods
- `DocumentLayout.GetElementById(string id)`: Retrieves a layout element by its unique ID
- `DocumentLayout.Layout(NameValueLayoutData data)`: Renders the template with the provided data
- `Document.Draw(string filePath)`: Outputs the PDF to a file

## Practical Example: Conditional Formatting

This project demonstrates conditional formatting based on data values:

```csharp
// Access a RecordBox element from the template
RecordBox rb = (RecordBox)layoutReport.GetElementById("RecordBox5");

// Subscribe to the LayingOut event
rb.LayingOut += (sender, e) =>
{
	// Access data for the current record
	String severityBox = (String)e.LayoutWriter.Data["Severity"];

	// Apply conditional styling
	if (severityBox.Contains("owner"))
	{
		rb.TextColor = RgbColor.Red;  // Important records in red
	}
	else
	{
		rb.TextColor = RgbColor.Black;  // Regular records in black
	}
};
```

## Troubleshooting

### Issue: Element returns null
**Cause**: The element ID doesn't exist in the DLEX template or is named differently
**Solution**: Verify the element IDs in your DLEX file match the IDs used in `GetElementById()` calls

### Issue: Data not appearing in PDF
**Cause**: Data keys in `NameValueLayoutData` don't match field bindings in the template
**Solution**: Ensure the keys added to `layoutData.Add()` correspond to the data bindings defined in the DLEX template

### Issue: Styling changes not applying
**Cause**: Event handler attached after layout rendering has begun
**Solution**: Attach event handlers immediately after retrieving elements, before calling `layoutReport.Layout()`

## License & Attribution

This is an example project demonstrating the capabilities of the DynamicPDF ReportWriter library by ceTe Software.
