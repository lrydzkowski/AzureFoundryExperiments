# Azure Foundry Experiments

A full-stack web application demonstrating real-time AI streaming capabilities using ASP.NET Core and React. This project showcases both streaming and complete response patterns for Azure OpenAI integration.

## Tech Stack

### Backend

- **ASP.NET Core 10.0** - Web API with MVC Controllers
- **Azure OpenAI SDK** - AI chat completion and streaming
- **C# 12+** - Modern language features
- **OpenAPI/Swagger** - API documentation (development)

### Frontend

- **React 19.2.0** - UI framework
- **TypeScript 5.9.3** - Type-safe JavaScript
- **Vite 7.2.2** - Fast build tool and dev server
- **ESLint & Prettier** - Code quality and formatting

## Features

### Backend API

#### GET /api/

Returns basic application information.

**Response:**

```json
{
  "App": "AzureFoundryExperiments",
  "Version": "1.0.0"
}
```

#### GET /api/content

Streams AI-generated content in real-time.

**Query Parameters:**

- `prompt` (optional) - Custom prompt for AI. Default: "Tell me a short story about AI"

**Response:** `text/plain` streaming

**Example:**

```bash
curl "https://localhost:7179/api/content?prompt=Tell me a joke"
```

#### GET /api/content/complete

Returns complete AI-generated response after full generation.

**Query Parameters:**

- `prompt` (optional) - Custom prompt for AI. Default: "Tell me a short story about AI"

**Response:** `application/json`

```json
{
  "response": "Complete AI response here..."
}
```

**Example:**

```bash
curl "https://localhost:7179/api/content/complete?prompt=What is AI?"
```

## Setup

### Prerequisites

- .NET 10.0 SDK
- Node.js 18+ and npm
- Azure OpenAI resource with deployed model

### Backend Configuration

1. Configure Azure OpenAI settings in `appsettings.json`:

```json
{
  "Ai": {
    "Endpoint": "https://your-resource.openai.azure.com/",
    "DeploymentName": "your-deployment-name",
    "ApiKey": "your-api-key"
  }
}
```

**Security Note:** For production, use Azure Key Vault or User Secrets instead of storing the API key in `appsettings.json`.

Using User Secrets (recommended for development):

```bash
cd AzureFoundryExperiments.Web
dotnet user-secrets init
dotnet user-secrets set "Ai:ApiKey" "your-api-key"
```

### Frontend Configuration

The frontend is preconfigured to proxy API requests to the backend during development. No additional configuration needed.
