using Azure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models.ODataErrors;

namespace Microsoft.GetCaller;

public class HttpTrigger(ILogger<HttpTrigger> logger)
{
    [Function("GetIdentityInfo")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
    {
        var objectId = req.Query["id"].ToString();
        if (string.IsNullOrWhiteSpace(objectId))
            return new BadRequestObjectResult(new { error = "Missing required parameter 'id'" });

        logger.LogInformation("Looking up object ID: {ObjectId}", objectId);

        try
        {
            return new OkObjectResult(await GetIdentityInfoAsync(objectId));
        }
        catch (ODataError ex) when (ex.ResponseStatusCode == 403)
        {
            logger.LogError(ex, "Insufficient permissions for {ObjectId}", objectId);
            return new ObjectResult(new { error = "Insufficient permissions", hint = "Identity lacks Directory.Read.All" })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error looking up {ObjectId}", objectId);
            return new ObjectResult(new { error = ex.Message }) { StatusCode = 500 };
        }
    }

    private async Task<object> GetIdentityInfoAsync(string objectId)
    {
        var graph = new GraphServiceClient(new DefaultAzureCredential());

        try
        {
            var sp = await graph.ServicePrincipals[objectId].GetAsync();
            return new
            {
                objectId = sp!.Id,
                displayName = sp.DisplayName,
                appId = sp.AppId,
                type = sp.ServicePrincipalType == "ManagedIdentity" ? "Managed Identity" : "Service Principal",
                servicePrincipalType = sp.ServicePrincipalType,
                accountEnabled = sp.AccountEnabled
            };
        }
        catch (ODataError ex) when (ex.ResponseStatusCode == 404)
        {
            logger.LogDebug("{ObjectId} not found as service principal", objectId);
        }

        try
        {
            var app = await graph.Applications[objectId].GetAsync();
            return new
            {
                objectId = app!.Id,
                displayName = app.DisplayName,
                appId = app.AppId,
                type = "App Registration",
                signInAudience = app.SignInAudience,
                publisherDomain = app.PublisherDomain
            };
        }
        catch (ODataError ex) when (ex.ResponseStatusCode == 404)
        {
            logger.LogDebug("{ObjectId} not found as application", objectId);
        }
        
        throw new InvalidOperationException($"'{objectId}' not found");
    }
}