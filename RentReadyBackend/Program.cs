using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Net.Http.Headers;

float simulatedEulerY = 0;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthentication();

/*
builder.Services.AddCors(options =>
{
    /*     options.AddPolicy("AllowSpecificOrigin",
             builder => builder.WithOrigins("https://yourfrontenddomain.com") // Replace with your actual frontend domain
                               .AllowAnyMethod()
                               .AllowAnyHeader());
*/
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// Or, for development/testing, you can allow any origin (use with caution in production)
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        name: MyAllowSpecificOrigins,
        builder =>
        {
            builder
                // .WithOrigins("https://partywanted.digi.wifi",
                //                                                                           "http://partywanted.digi.wifi")
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
            //.AllowCredentials();
        }
    );
});
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

var app = builder.Build();
app.UseResponseCompression();

var provider = new FileExtensionContentTypeProvider();
provider.Mappings[".wasm"] = "application/wasm";

app.UseCors("_myAllowSpecificOrigins");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.Use(
    async (context, next) =>
    {
        context.Response.Headers.Append("Cross-Origin-Opener-Policy", "same-origin");
        context.Response.Headers.Append("Cross-Origin-Embedder-Policy", "require-corp");

        // Optional but recommended: Prevent browsers from trying to guess file types
        context.Response.Headers.Append("X-Content-Type-Options", "nosniff");

        await next();
    }
);
provider.Mappings[".pck"] = "application/octet-stream";
provider.Mappings[".wasm"] = "application/wasm";

// NEW: Required for Godot C# (Mono) WebAssembly
provider.Mappings[".dll"] = "application/octet-stream";
provider.Mappings[".pdb"] = "application/octet-stream";

app.UseStaticFiles(
    new StaticFileOptions
    {
        ContentTypeProvider = provider,

        // Optional: Add aggressive caching for game files to speed up repeat visits
        OnPrepareResponse = ctx =>
        {
            var headers = ctx.Context.Response.GetTypedHeaders();
            headers.CacheControl = new CacheControlHeaderValue
            {
                Public = true,
                MaxAge = TimeSpan.FromDays(30),
            };
        },
    }
);

//app.UseHttpsRedirection();
app.MapGet(
    "/quote",
    (IWebHostEnvironment env) =>
    {
        var indexPath = Path.Combine(env.WebRootPath, "RentReady.html");
        return Results.File(indexPath, "text/html");
    }
);

app.MapGet(
    "/",
    (IWebHostEnvironment env) =>
    {
        var indexPath = Path.Combine(env.WebRootPath, "index.html");
        return Results.File(indexPath, "text/html");
    }
);

app.Run();
