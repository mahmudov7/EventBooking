using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services;

public class ReportService(IEventRepository events, ITicketRepository tickets) : IReportService
{
    public async Task<ApiResponse<List<TicketTypeSalesDto>>> GetSalesAsync(int eventId)
    {
        if (!await events.ExistsAsync(eventId)) return new(HttpStatusCode.NotFound, "Event not found.");
        var types = await events.GetEventTicketTypesAsync(eventId);
        var sales = (await tickets.SalesByEventAsync(eventId)).ToDictionary(s => s.TicketTypeId);
        var result = types.Select(t =>
        {
            var s = sales.GetValueOrDefault(t.Id) ?? new SalesRow();
            return new TicketTypeSalesDto
            {
                TicketTypeId = t.Id, Name = t.Name, Sold = s.Sold, Revenue = s.Revenue,
                OccupancyPercent = t.Quantity == 0 ? 0 : Math.Round(100.0 * s.Sold / t.Quantity, 2),
                CheckInPercent = s.Sold == 0 ? 0 : Math.Round(100.0 * s.CheckedIn / s.Sold, 2)
            };
        }).ToList();
        return new(HttpStatusCode.OK, "Sales report.", result);
    }

    public async Task<ApiResponse<List<TopEventDto>>> GetTopEventsAsync(int count)
    {
        var rows = await tickets.TopEventsAsync(count);
        return new(HttpStatusCode.OK, "Top events.", rows.Select(r => new TopEventDto
        { EventId = r.EventId, Title = r.Title, Sold = r.Sold, Revenue = r.Revenue }).ToList());
    }
}
