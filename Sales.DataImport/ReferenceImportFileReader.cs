using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using CsvHelper;

namespace Sales.DataImport;

internal static class ReferenceImportFileReader
{
    public static IReadOnlyList<IReadOnlyDictionary<string, string>> ReadRows(Stream stream, string fileName)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".csv" => ReadCsvRows(stream),
            ".xlsx" => ReadExcelRows(stream),
            _ => throw new NotSupportedException($"File type '{Path.GetExtension(fileName)}' is not supported. Use a .csv or .xlsx file.")
        };
    }

    private static IReadOnlyList<IReadOnlyDictionary<string, string>> ReadCsvRows(Stream stream)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var rows = new List<IReadOnlyDictionary<string, string>>();

        if (!csv.Read())
        {
            return rows;
        }

        csv.ReadHeader();
        var headers = csv.HeaderRecord ?? throw new InvalidDataException("The CSV file does not contain a header row.");
        ValidateHeaders(headers);

        while (csv.Read())
        {
            var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (var index = 0; index < headers.Length; index++)
            {
                row.Add(headers[index], csv.GetField(index) ?? string.Empty);
            }

            rows.Add(row);
        }

        return rows;
    }

    private static IReadOnlyList<IReadOnlyDictionary<string, string>> ReadExcelRows(Stream stream)
    {
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheets.FirstOrDefault()
            ?? throw new InvalidDataException("The Excel file does not contain a worksheet.");
        var headerRow = worksheet.FirstRowUsed();
        if (headerRow is null)
        {
            return [];
        }

        var firstColumn = headerRow.FirstCellUsed()!.Address.ColumnNumber;
        var lastColumn = headerRow.LastCellUsed()!.Address.ColumnNumber;
        var headers = headerRow.Cells(firstColumn, lastColumn).Select(cell => cell.GetString()).ToArray();
        ValidateHeaders(headers);
        var rows = new List<IReadOnlyDictionary<string, string>>();
        var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? headerRow.RowNumber();
        if (lastRow <= headerRow.RowNumber())
        {
            return rows;
        }

        foreach (var excelRow in worksheet.Rows(headerRow.RowNumber() + 1, lastRow))
        {
            if (!excelRow.Cells(firstColumn, lastColumn).Any(cell => !cell.IsEmpty()))
            {
                continue;
            }

            var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (var index = 0; index < headers.Length; index++)
            {
                row.Add(headers[index], excelRow.Cell(firstColumn + index).GetString());
            }

            rows.Add(row);
        }

        return rows;
    }

    private static void ValidateHeaders(IReadOnlyList<string> headers)
    {
        if (headers.Count == 0 || headers.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidDataException("The import file must have non-empty column headers.");
        }

        if (headers.Distinct(StringComparer.OrdinalIgnoreCase).Count() != headers.Count)
        {
            throw new InvalidDataException("The import file contains duplicate column headers.");
        }
    }
}
