# Ollama Blazor Client

A .NET 8 Blazor Server application that provides a web interface for interacting with Ollama models. The application runs in Docker and includes a complete chat interface.

## Features

- **Chat Interface**: Real-time chat with Ollama models
- **Model Management**: View, install, and delete Ollama models
- **Model Installation**: Install popular models with progress tracking
- **Custom Model Support**: Install any model by name with tags
- **Model Browser**: Browse and install from curated list of popular models
- **Docker Support**: Containerized application with docker-compose setup
- **Responsive UI**: Clean, modern Bootstrap-based interface

## Quick Start

### Option 1: Using Docker Compose (Recommended)

This will start both the Blazor app and Ollama:

```bash
docker-compose up --build
```

The application will be available at http://localhost:8080

### Option 2: Run Only the Blazor App

If you already have Ollama running locally:

```bash
# Build the image
docker build -t ollama-blazor-client .

# Run the container
docker run -p 8080:8080 -e OllamaUrl=http://host.docker.internal:11434 ollama-blazor-client
```

### Option 3: Development Mode

```bash
dotnet run
```

The application will be available at http://localhost:5000

## Configuration

The application can be configured through environment variables:

- `OllamaUrl`: The URL to your Ollama instance (default: http://localhost:11434)

## Using the Application

### Installing Models

1. **Via Web Interface** (Recommended):
   - Navigate to the "Models" page
   - Click "Install Model" button
   - Choose from popular models or enter a custom model name
   - Watch the installation progress in real-time

2. **Via Command Line**:
   ```bash
   ollama pull llama3.2
   ollama pull mistral
   ```

### Managing Models

- **View Models**: See all installed models with sizes and modification dates
- **Install Models**: Use the web interface to install new models
- **Delete Models**: Remove models you no longer need with confirmation prompts
- **Custom Models**: Install any model with specific tags (e.g., `llama3.2:1b`)

### Chatting

1. Go to the Chat page
2. Select a model from the dropdown
3. Type your message in the input field
4. Press **Enter** to send (or click the Send button)
5. Get real-time responses from the selected model

**Chat Features:**
- **Enter Key**: Press Enter to send messages instantly
- **Auto-focus**: Input field stays focused for continuous chatting
- **Real-time responses**: See messages as they're processed
- **Message history**: Previous conversation is maintained per session

### Popular Models Available for Installation

- **llama3.2**: Meta's latest model (3B, 1B parameters)
- **llama3.1**: Advanced conversational AI (8B, 70B, 405B parameters)
- **gemma2**: Google's open-source model (2B, 9B, 27B parameters)
- **qwen2.5**: Alibaba's multilingual model (0.5B-7B parameters)
- **mistral**: High-performance model from Mistral AI (7B parameters)
- **codellama**: Code-specialized version of Llama
- **phi3.5**: Microsoft's compact model (3.8B parameters)
- **deepseek-coder**: Specialized coding assistant
- **llava**: Large Language and Vision Assistant

## Project Structure

```
├── Models/                 # Data models for Ollama API
├── Services/              # Ollama API client service  
├── Pages/                 # Razor pages (Chat, Models)
├── Components/           # Reusable Blazor components (Modals)
├── Shared/               # Shared components (layout, navigation)
├── wwwroot/              # Static files (CSS, Bootstrap)
├── Dockerfile            # Docker configuration
├── docker-compose.yml    # Multi-container setup
└── Program.cs            # Application entry point
```

## API Endpoints Used

- `GET /api/tags` - List available models
- `POST /api/chat` - Send chat messages to models
- `POST /api/pull` - Download and install models (with streaming progress)
- `DELETE /api/delete` - Remove installed models

## Requirements

- .NET 8.0
- Docker (optional, for containerized deployment)
- Ollama instance (either local or containerized)