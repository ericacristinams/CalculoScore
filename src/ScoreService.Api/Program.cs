using Amazon;
using Amazon.DynamoDBv2;
using ScoreService.Application;
using ScoreService.Application.Rules;
using ScoreService.Domain.DTOs;
using ScoreService.Domain.Entities;
using ScoreService.Domain.Interfaces;
using ScoreService.Infrastructure.DynamoDb;
using ScoreService.Infrastructure.DataSources;

var builder = WebApplication.CreateBuilder(args);

// Config
var awsRegion = builder.Configuration["AWS:Region"] ?? RegionEndpoint.SAEast1.SystemName;

// AWS
builder.Services.AddSingleton<IAmazonDynamoDB>(_ => new AmazonDynamoDBClient(RegionEndpoint.GetBySystemName(awsRegion)));
builder.Services.AddSingleton<DynamoContext>();

// Repos
builder.Services.AddScoped<ICalculationRepository, CalculationRepository>();
builder.Services.AddScoped<IRulesRepository, RulesRepository>();

// Adapters
builder.Services.AddHttpClient<IbamaApiAdapter>(c => c.BaseAddress = new Uri(builder.Configuration["DataSources:IBAMA:BaseUrl"]!));
builder.Services.AddHttpClient<MeshAdapter>(c => c.BaseAddress = new Uri(builder.Configuration["DataSources:MESH:BaseUrl"]!));
builder.Services.AddSingleton<IDataSourceAdapter>(sp => sp.GetRequiredService<IbamaApiAdapter>());
builder.Services.AddSingleton<IDataSourceAdapter>(sp => sp.GetRequiredService<MeshAdapter>());
// Mock adapter (não usa HttpClient)
builder.Services.AddSingleton<IDataSourceAdapter, MockAdapter>();

// Router config
builder.Services.Configure<RuleSourceMapOptions>(builder.Configuration.GetSection("RuleSources"));
builder.Services.AddSingleton<IDataSourceRouter, DataSourceRouter>();

// Rules
builder.Services.AddScoped<EnvironmentalAutuacoesRule>();
builder.Services.AddScoped<FloodRiskRegionRule>();

builder.Services.AddScoped<IRule>(sp => sp.GetRequiredService<EnvironmentalAutuacoesRule>());
builder.Services.AddScoped<IRule>(sp => sp.GetRequiredService<FloodRiskRegionRule>());

// Factory & Engine
builder.Services.AddScoped<IRuleFactory, RuleFactory>();
builder.Services.AddScoped<RuleEngine>();

var app = builder.Build();

// Endpoints
app.MapGet("/rules", async (IRulesRepository repo) => Results.Ok(await repo.ListAsync()));

app.MapGet("/rules/{key}", async (string key, IRulesRepository repo) =>
{
    var rule = await repo.GetAsync(key);
    return rule is null ? Results.NotFound() : Results.Ok(rule);
});

app.MapPost("/rules", async (UpsertRuleDto dto, IRulesRepository repo) =>
{
    var def = new RuleDefinition(dto.Key, dto.Name, dto.Category, dto.Description, dto.MaxDebitPoints, dto.Enabled, dto.Scenarios);
    await repo.UpsertAsync(def);
    return Results.Created($"/rules/{dto.Key}", def);
});

app.MapPost("/rules/{key}/scenarios/run", async (string key, IRuleFactory factory) =>
{
    var rule = factory.Resolve(key);
    var outputs = new List<object>();
    foreach (var s in rule.DescribeScenarios())
    {
        // Para cenários/mocks, passe valores em Extras. Ex.: { "mock:totalAutuacoes": 5 }
        var input = new RuleInput("scenario-client", Extras: new Dictionary<string, object>());
        var result = await rule.EvaluateAsync(input);
        outputs.Add(new { scenario = s, result });
    }
    return Results.Ok(outputs);
});

app.MapPut("/rules/sources", (RuleSourceMapOptions body) =>
{
    // Em produção: persista em SSM/Secrets e recarregue. Aqui retornamos o payload como confirmação.
    return Results.Ok(body);
});

app.MapPost("/calculate", async (CalculateDto dto, RuleEngine engine, ICalculationRepository repo) =>
{
    var record = await engine.CalculateAsync(new CalculationRequest(dto.ClientId, dto.IncludeRules, dto.Context));
    await repo.SaveAsync(record);
    return Results.Ok(record);
});

app.MapGet("/calculations/{calculationId}", async (string calculationId, ICalculationRepository repo)
    => (await repo.GetAsync(calculationId)) is { } r ? Results.Ok(r) : Results.NotFound());

app.MapGet("/calculations/by-client/{clientId}", async (string clientId, ICalculationRepository repo)
    => Results.Ok(await repo.ListByClientAsync(clientId)));

app.Run();