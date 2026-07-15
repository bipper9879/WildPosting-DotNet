using System;
using System.Collections.Generic;

namespace WildPosting.Core;

/// <summary>
/// Read/write Excel workbooks for the poster workflow.
/// Uses ClosedXML for XLSX handling.
/// </summary>
public class ExcelWorkbookHandler
{
    /// <summary>
    /// Read the Master sheet from a workbook and extract street names.
    /// </summary>
    public List<string> ReadMasterStreets(string workbookPath)
    {
        // TODO: Open workbook, read Master sheet, extract column C
        throw new NotImplementedException();
    }

    /// <summary>
    /// Filter rows based on job slot columns (D, E).
    /// Returns street names for rows where at least one slot has a number.
    /// </summary>
    public List<string> FilterIncludedStreets(string workbookPath)
    {
        // TODO: Read Master sheet, check columns D/E for numeric values
        throw new NotImplementedException();
    }

    /// <summary>
    /// Create a dated sheet (MM-dd-yyyy format) and copy filtered rows.
    /// </summary>
    public void CreateDatedSheet(string workbookPath, string sheetName, List<string> filteredStreets)
    {
        // TODO: Add new sheet, copy headers, copy filtered rows
        // Strip job<n> placeholders from D/E columns
        // Reorder tabs: today first, Master second, others by date descending
        throw new NotImplementedException();
    }

    /// <summary>
    /// Add Street View hyperlinks to a sheet's column F.
    /// </summary>
    public void AddStreetViewLinks(string workbookPath, string sheetName, Dictionary<string, (double lat, double lon)> streetCentroids)
    {
        // TODO: For each row, build Google Maps Street View URL and write to column F
        throw new NotImplementedException();
    }
}
