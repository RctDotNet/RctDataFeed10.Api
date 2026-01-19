// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using ClosedXML.Excel;

using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Views;

namespace RctDataFeed10.Api.Services.Processing;

public class CreateWorksheetService : ICreateWorksheetService
{

    private readonly IStorageBroker storageBroker;

    public CreateWorksheetService(IStorageBroker storageBroker) =>
        this.storageBroker = storageBroker;

    public MemoryStream Create<T>(IEnumerable<T> view)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add(typeof(T).Name);

        // Get properties of the view type
        var properties = typeof(T).GetProperties();

        // Add header row
        for (int i = 0; i < properties.Length; i++)
        {
            worksheet.Cell(1, i + 1).Value = properties[i].Name;
            worksheet.Cell(1, i + 1).Style.Font.Bold = true;
        }

        // Add data rows
        int row = 2;
        foreach (var item in view)
        {
            for (int col = 0; col < properties.Length; col++)
            {
                var value = properties[col].GetValue(item);
                worksheet.Cell(row, col + 1).Value = value?.ToString();
            }

            row++;
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        // Save to memory stream
        var memoryStream = new MemoryStream();
        workbook.SaveAs(memoryStream);
        memoryStream.Position = 0;

        return memoryStream;
    }

    public async Task<MemoryStream> Create(string viewName)
    {
        if (string.IsNullOrWhiteSpace(viewName))
        {
            throw new ArgumentException("View name cannot be null or empty.", nameof(viewName));
        }

        switch (viewName)
        {
            case nameof(RegisteredUserView):
                var registeredUserViews = await this.storageBroker.SelectAllRegisteredUsersViewAsync();
                return Create(registeredUserViews);

            // Add cases for other views as needed
            default:
                return null;
        }
    }
}
