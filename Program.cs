using WQUIAPI.Data;
using WQUIAPI.Entites;
using WQUIAPI.WordCollectionGraphql;
using WQUIAPI.WordCollectionGraphql.WordCollectionTypes;
using GraphQL;
using GraphQL.Types;
using WQUIAPI.Reopsitories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<MongoDbSevice>();
builder.Services.AddControllers();

builder.Services.AddScoped<WordCollectionRepository>();
builder.Services.AddScoped<WordType>();
builder.Services.AddScoped<WordCollectionType>();
builder.Services.AddScoped<WordCollectionSchema>();
builder.Services.AddScoped<WordsCollectionQuery>();
builder.Services.AddScoped<WordCollectionMutation>();
builder.Services.AddScoped<WordInputType>();

builder.Services.AddScoped<ISchema, WordCollectionSchema>(services => new WordCollectionSchema(services));

builder.Services.AddGraphQL(b => b
    .AddSchema<WordCollectionSchema>()
    .AddSystemTextJson()
    .AddDataLoader());

var app = builder.Build();

app.UseRouting();   
app.MapControllers();

app.UseGraphQL();
app.UseGraphQLAltair();

app.Run();