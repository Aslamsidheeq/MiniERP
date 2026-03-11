using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Application.Common.Models;
using MiniERP.Application.Features.Insights.Queries.GetCurrentStockSummary;
using MiniERP.Application.Features.Insights.Queries.GetLowStockProducts;
using MiniERP.Application.Features.Insights.Queries.GetMonthlySalesTrend;
using MiniERP.Application.Features.Insights.Queries.GetRevenueByDateRange;
using MiniERP.Application.Features.Insights.Queries.GetTopCustomersByRevenue;
using MiniERP.Application.Features.Insights.Queries.GetTopSellingProducts;
using MiniERP.Application.Features.Insights.Queries.GetTotalSalesToday;

namespace MiniERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class InsightsController(IMediator mediator) : ControllerBase
{
    [Authorize]
    [HttpGet("total-sales-today")]
    public async Task<IActionResult> TotalSalesToday(CancellationToken cancellationToken)
    {
        var total = await mediator.Send(new GetTotalSalesTodayQuery(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { TotalSalesToday = total }));
    }

    [Authorize]
    [HttpGet("revenue-by-date-range")]
    public async Task<IActionResult> RevenueByDateRange([FromQuery] DateTime fromUtc, [FromQuery] DateTime toUtc, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetRevenueByDateRangeQuery(fromUtc, toUtc), cancellationToken);
        return Ok(ApiResponse<object>.Ok(data));
    }

    [Authorize]
    [HttpGet("top-selling-products")]
    public async Task<IActionResult> TopSellingProducts([FromQuery] int take = 5, CancellationToken cancellationToken = default)
    {
        var data = await mediator.Send(new GetTopSellingProductsQuery(take), cancellationToken);
        return Ok(ApiResponse<object>.Ok(data));
    }

    [Authorize]
    [HttpGet("top-customers-by-revenue")]
    public async Task<IActionResult> TopCustomersByRevenue([FromQuery] int take = 5, CancellationToken cancellationToken = default)
    {
        var data = await mediator.Send(new GetTopCustomersByRevenueQuery(take), cancellationToken);
        return Ok(ApiResponse<object>.Ok(data));
    }

    [Authorize]
    [HttpGet("low-stock-products")]
    public async Task<IActionResult> LowStockProducts([FromQuery] decimal threshold = 10m, CancellationToken cancellationToken = default)
    {
        var data = await mediator.Send(new GetLowStockProductsQuery(threshold), cancellationToken);
        return Ok(ApiResponse<object>.Ok(data));
    }

    [Authorize]
    [HttpGet("current-stock-summary")]
    public async Task<IActionResult> CurrentStockSummary(CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetCurrentStockSummaryQuery(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(data));
    }

    [Authorize]
    [HttpGet("monthly-sales-trend")]
    public async Task<IActionResult> MonthlySalesTrend(CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetMonthlySalesTrendQuery(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(data));
    }
}
