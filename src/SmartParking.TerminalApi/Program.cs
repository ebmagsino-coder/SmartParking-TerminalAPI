using FluentValidation;
using SmartParking.TerminalApi;
using SmartParking.TerminalApi.Models.Requests;
using SmartParking.TerminalApi.Services;

var app = Startup.ConfigureApp(args);

// Map API endpoints
var parking = app.MapGroup("/api/parking");

parking.MapPost("/entry", async (EntryRequest request, IValidator<EntryRequest> validator, IParkingService service) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return Results.BadRequest(new { success = false, error = "VALIDATION_ERROR", message = validationResult.Errors.First().ErrorMessage });

    var (response, error, statusCode) = await service.ProcessEntryAsync(request);
    return statusCode == 200 ? Results.Ok(response) : Results.Json(error, statusCode: statusCode);
});

parking.MapPost("/exit", async (ExitRequest request, IValidator<ExitRequest> validator, IParkingService service) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return Results.BadRequest(new { success = false, error = "VALIDATION_ERROR", message = validationResult.Errors.First().ErrorMessage });

    var (response, error, statusCode) = await service.ProcessExitAsync(request);
    if (statusCode == 200)
        return Results.Ok(response);
    if (response != null)
        return Results.Json(response, statusCode: statusCode);
    return Results.Json(error, statusCode: statusCode);
});

parking.MapGet("/session/{sessionId}", async (string sessionId, IParkingService service) =>
{
    var (response, error, statusCode) = await service.GetSessionAsync(sessionId);
    return statusCode == 200 ? Results.Ok(response) : Results.Json(error, statusCode: statusCode);
});

parking.MapPost("/validate-card", async (ValidateCardRequest request, IValidator<ValidateCardRequest> validator, IParkingService service) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return Results.BadRequest(new { success = false, error = "VALIDATION_ERROR", message = validationResult.Errors.First().ErrorMessage });

    var (response, error, statusCode) = await service.ValidateCardAsync(request);
    return statusCode == 200 ? Results.Ok(response) : Results.Json(error, statusCode: statusCode);
});

parking.MapPost("/balance", async (BalanceInquiryRequest request, IValidator<BalanceInquiryRequest> validator, IParkingService service) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return Results.BadRequest(new { success = false, error = "VALIDATION_ERROR", message = validationResult.Errors.First().ErrorMessage });

    var (response, error, statusCode) = await service.GetBalanceAsync(request);
    return statusCode == 200 ? Results.Ok(response) : Results.Json(error, statusCode: statusCode);
});

parking.MapPost("/load", async (LoadBalanceRequest request, IValidator<LoadBalanceRequest> validator, IParkingService service) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return Results.BadRequest(new { success = false, error = "VALIDATION_ERROR", message = validationResult.Errors.First().ErrorMessage });

    var (response, error, statusCode) = await service.LoadBalanceAsync(request);
    return statusCode == 200 ? Results.Ok(response) : Results.Json(error, statusCode: statusCode);
});

parking.MapPost("/transactions", async (TransactionHistoryRequest request, IValidator<TransactionHistoryRequest> validator, IParkingService service) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return Results.BadRequest(new { success = false, error = "VALIDATION_ERROR", message = validationResult.Errors.First().ErrorMessage });

    var (response, error, statusCode) = await service.GetTransactionHistoryAsync(request);
    return statusCode == 200 ? Results.Ok(response) : Results.Json(error, statusCode: statusCode);
});

app.Run();
