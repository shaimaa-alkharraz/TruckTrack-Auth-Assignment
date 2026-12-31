using ClosedXML.Excel;
using FluentValidation;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TruckTrack.Core.Helpers;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;
using static TruckTrack.Core.DTOs.TripReportDto;

namespace TruckTrack.Infra.Service
{

    public class ReportService(ITripRepository tripRepo, IValidator<TripReportQuery> validator) : IReportService
    {
        static ReportService() => QuestPDF.Settings.License = LicenseType.Community;

        private static readonly string[] Headers =
            ["Reference", "Customer", "Truck", "Driver", "Planned start", "Expected arrival",
         "Started", "Delivered", "Distance (km)", "Alerts", "Status"];

        public async Task<ReportFile> ExportTripsAsync(TripReportQuery query)
        {
            await validator.ValidateAndThrowAsync(query);

            var from = DateTime.SpecifyKind(query.From.Date, DateTimeKind.Utc);          // Npgsql needs UTC
            var to = DateTime.SpecifyKind(query.To.Date.AddDays(1), DateTimeKind.Utc);   // inclusive end day

            var rows = (await tripRepo.GetReportRowsAsync(from, to))
                .Select(r => (Row: r, Km: DistanceKm(r.Points)))
                .ToList();

            var name = $"trips-{query.From:yyyyMMdd}-{query.To:yyyyMMdd}";
            return query.Format == "pdf"
                ? new ReportFile(BuildPdf(rows), "application/pdf", $"{name}.pdf")
                : new ReportFile(BuildExcel(rows),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{name}.xlsx");
        }

        private static double DistanceKm(List<GeoPoint> p)
        {
            double m = 0;
            for (var i = 1; i < p.Count; i++)
                m += GeoHelper.HaversineMeters(p[i - 1].Lat, p[i - 1].Lng, p[i].Lat, p[i].Lng);
            return Math.Round(m / 1000, 1);
        }

        private static string D(DateTime? d) => d?.ToString("yyyy-MM-dd HH:mm") ?? "-";

        private static string[] Cells(TripReportRow r, double km) =>
        [
            r.Reference, r.CustomerName, r.Truck ?? "-", r.Driver ?? "-",
        D(r.PlannedStart), D(r.ExpectedArrival), D(r.StartedAt), D(r.DeliveredAt),
        km.ToString("0.0"), r.AlertCount.ToString(), r.Status.ToString()
        ];

        private static byte[] BuildExcel(List<(TripReportRow Row, double Km)> rows)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Trips");

            for (var c = 0; c < Headers.Length; c++)
                ws.Cell(1, c + 1).Value = Headers[c];
            ws.Row(1).Style.Font.Bold = true;

            for (var i = 0; i < rows.Count; i++)
            {
                var cells = Cells(rows[i].Row, rows[i].Km);
                for (var c = 0; c < cells.Length; c++)
                    ws.Cell(i + 2, c + 1).Value = cells[c];
            }

            ws.Columns().AdjustToContents();
            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }

        private static byte[] BuildPdf(List<(TripReportRow Row, double Km)> rows)
            => Document.Create(doc => doc.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(t => t.FontSize(8));
                page.Header().Text("TruckTrack - Trips report").FontSize(14).Bold();

                page.Content().PaddingTop(10).Table(t =>
                {
                    t.ColumnsDefinition(c => { foreach (var _ in Headers) c.RelativeColumn(); });

                    t.Header(h => { foreach (var x in Headers) h.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text(x).Bold(); });

                    foreach (var (r, km) in rows)
                        foreach (var cell in Cells(r, km))
                            t.Cell().BorderBottom(0.5f).Padding(3).Text(cell);
                });

                page.Footer().AlignCenter().Text(x => { x.CurrentPageNumber(); x.Span(" / "); x.TotalPages(); });
            })).GeneratePdf();
    }
}