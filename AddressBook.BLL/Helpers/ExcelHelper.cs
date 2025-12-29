using ClosedXML.Excel;
using AddressBook.Models.Entities;
using System.Collections.Generic;
using System.IO;

namespace AddressBook.BLL.Services
{
    public static class ExcelHelper
    {
        public static byte[] ExportContactsToExcel(IEnumerable<Contact> contacts)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Contacts");

                // Headers
                worksheet.Cell(1, 1).Value = "Full Name";
                worksheet.Cell(1, 2).Value = "Job Title";
                worksheet.Cell(1, 3).Value = "Department";
                worksheet.Cell(1, 4).Value = "Mobile Number";
                worksheet.Cell(1, 5).Value = "Date of Birth";
                worksheet.Cell(1, 6).Value = "Age";
                worksheet.Cell(1, 7).Value = "Address";
                worksheet.Cell(1, 8).Value = "Email";

                // Style headers
                var headerRow = worksheet.Row(1);
                headerRow.Style.Font.Bold = true;
                headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;

                // Data
                int row = 2;
                foreach (var contact in contacts)
                {
                    worksheet.Cell(row, 1).Value = contact.FullName;
                    worksheet.Cell(row, 2).Value = contact.JobTitle?.TitleName ?? "";
                    worksheet.Cell(row, 3).Value = contact.Department?.DepartmentName ?? "";
                    worksheet.Cell(row, 4).Value = contact.MobileNumber;
                    worksheet.Cell(row, 5).Value = contact.DateOfBirth.ToString("yyyy-MM-dd");
                    worksheet.Cell(row, 6).Value = contact.Age;
                    worksheet.Cell(row, 7).Value = contact.Address;
                    worksheet.Cell(row, 8).Value = contact.Email;
                    row++;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}