# Azure Function: GetIdentityInfo

Looks up Azure AD objects by Object ID using Microsoft Graph API.

## Required NuGet Packages

```xml
<PackageReference Include="Azure.Identity" Version="1.17.0" />
<PackageReference Include="Microsoft.Azure.Functions.Worker" Version="2.51.0" />
<PackageReference Include="Microsoft.Azure.Functions.Worker.Extensions.Http.AspNetCore" Version="2.1.0" />
<PackageReference Include="Microsoft.Graph" Version="5.87.0" />
```

## Setup

1. **Create User-Assigned Managed Identity**

2. **Assign Microsoft Graph API Permissions**
   - `Directory.Read.All` - Read service principals and applications

3. **Configure Function App to Use Managed Identity**
   - Assign the user-assigned managed identity to the Function App
   - Function uses `DefaultAzureCredential` which automatically picks up the managed identity

## Usage

```http
GET https://<function-app>.azurewebsites.net/api/GetIdentityInfo?id=<object-id>
```

Returns Service Principal (Enterprise App/Managed Identity) or Application (App Registration) details.

### Response Examples

**Service Principal:**
```json
{
  "objectId": "857227e6-5d77-4df4-96cf-3a81056041e5",
  "displayName": "caller-uami",
  "appId": "687ce959-f9e5-40a7-8df7-c68734eb71dc",
  "type": "Managed Identity",
  "servicePrincipalType": "ManagedIdentity",
  "accountEnabled": true
}
```

**App Registration:**
```json
{
  "objectId": "abc123...",
  "displayName": "MyApp",
  "appId": "def456...",
  "type": "App Registration",
  "signInAudience": "AzureADMyOrg",
  "publisherDomain": "contoso.com"
}
```

## Local Development

For local testing, your Azure CLI or Visual Studio account needs `Directory.Read.All` permission.