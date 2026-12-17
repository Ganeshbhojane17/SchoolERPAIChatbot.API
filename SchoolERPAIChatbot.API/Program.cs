
using Microsoft.Data.SqlClient;
using Npgsql;
using OpenAI.Embeddings;
using OpenAI.Responses;
using Qdrant.Client;
using SchoolERPAIChatbot.API.Agents;
using SchoolERPAIChatbot.API.Agents.Tools;
using SchoolERPAIChatbot.API.Repositories;
using SchoolERPAIChatbot.API.Repositories.Interfaces;
using SchoolERPAIChatbot.API.Services;
using SchoolERPAIChatbot.API.Services.Documents;
using SchoolERPAIChatbot.API.Services.Interfaces;
using SchoolERPAIChatbot.API.Services.Prompts;
using SchoolERPAIChatbot.API.Tools;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthorization();

string? apiKey = builder.Configuration["OpenAI:ApiKey"];
if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new InvalidOperationException(
        "OpenAI API key is missing.");
}

string embeddingModel = builder.Configuration["OpenAI:EmbeddingModel"]
    ?? throw new InvalidOperationException(
        "Embedding model is not configured.");
#pragma warning disable OPENAI001

builder.Services.AddSingleton(new ResponsesClient(apiKey));

builder.Services.AddSingleton(new EmbeddingClient(embeddingModel, apiKey));

builder.Services.AddScoped<IEmbeddingService, EmbeddingService>();

#pragma warning restore OPENAI001

builder.Services.AddScoped<IAIService, AIService>();

string qdrantHost = builder.Configuration["Qdrant:Host"]?? "localhost";

int qdrantPort = builder.Configuration.GetValue<int>( "Qdrant:GrpcPort");

builder.Services.AddSingleton(
    new QdrantClient(qdrantHost, qdrantPort));

//pgvector
var connectionString =builder.Configuration.GetConnectionString("PostgreSql")
    ?? throw new InvalidOperationException("PostgreSql connection string is missing.");

builder.Services.AddSingleton<NpgsqlDataSource>(_ =>
{
    var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
    dataSourceBuilder.UseVector();
    return dataSourceBuilder.Build();
});

builder.Services.AddScoped<IDbConnection>(serviceProvider =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("SchoolErpDb")
        ?? throw new InvalidOperationException("SchoolErpDb connection string is missing.");
    return new SqlConnection(connectionString);

});

builder.Services.AddScoped<IVectorStoreService, QdrantVectorStoreService>();

builder.Services.AddScoped<PdfDocumentExtractor>();

builder.Services.AddScoped<WordDocumentExtractor>();

builder.Services.AddScoped<IDocumentProcessingService, DocumentProcessingService>();
builder.Services.AddScoped<ITextChunkingService, TextChunkingService>();
builder.Services.AddScoped<IPostgreSqlVectorStoreService, PostgreSqlVectorStoreService>();
builder.Services.AddScoped<IRagChatService, RagChatService>();
builder.Services.AddScoped<AttendanceTools>();
builder.Services.AddScoped<SchoolErpAgent>();
builder.Services.AddScoped<StudentTools>();
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();

builder.Services.AddScoped<IAttendanceService, AttendanceService>();

builder.Services.AddScoped<IFeeRepository, FeeRepository>();
builder.Services.AddScoped<IFeeService, FeeService>();
builder.Services.AddScoped<FeeTools>();

builder.Services.AddScoped<IAgentTool, StudentAgentTool>();

builder.Services.AddScoped<IAgentTool, AttendanceAgentTool>();

builder.Services.AddScoped<IAgentTool, FeeAgentTool>();

builder.Services.AddScoped<AgentToolRegistry>();

builder.Services.AddScoped<IAgentTool, KnowledgeBaseAgentTool>();

// Conversation management
builder.Services.AddScoped<IConversationRepository, ConversationRepository>();

builder.Services.AddScoped<IConversationService, ConversationService>();

builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClient", policy =>
    {
        policy
             .WithOrigins("http://localhost:4200")
             .AllowAnyHeader()
             .AllowAnyMethod();
    });
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRouting();

// CORS must execute before authorization
app.UseCors("AngularClient");

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

