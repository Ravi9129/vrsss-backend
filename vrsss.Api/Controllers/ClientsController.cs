using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Clients;
using vrsss.Api.Enums;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    /// <summary>Also open to people who post jobs, who pick the client of a job.</summary>
    [HttpGet]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await _clientService.ListAsync(ct));

    [HttpPost]
    [RequireAccess(AdminPages.Clients, AccessAction.Write)]
    public async Task<ApiResponse> Create(SaveClientDto dto, CancellationToken ct)
    {
        await _clientService.CreateAsync(dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("{clientId:int}")]
    [RequireAccess(AdminPages.Clients, AccessAction.Write)]
    public async Task<ApiResponse> Update(int clientId, SaveClientDto dto, CancellationToken ct)
    {
        await _clientService.UpdateAsync(clientId, dto, ct);
        return ApiResponse.Ok();
    }

    [HttpDelete("{clientId:int}")]
    [RequireAccess(AdminPages.Clients, AccessAction.Delete)]
    public async Task<ApiResponse> Delete(int clientId, CancellationToken ct)
    {
        await _clientService.DeleteAsync(clientId, ct);
        return ApiResponse.Ok();
    }
}
