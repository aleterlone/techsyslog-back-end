using TechSysLog.API.Configurations;

var builder = WebApplication.CreateBuilder(args);

// AutoMapper

AutoMapperConfig.AddAutoMapperConfiguration(builder.Services);

// CORS

string corsPadrao = "CorsPadrao";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsPadrao,
                      policy =>
                      {
                          policy.WithOrigins(
                              "http://localhost:4200"
                          );

                          policy.AllowAnyMethod();
                          policy.AllowAnyHeader();
                          policy.AllowCredentials();
                          policy.SetPreflightMaxAge(TimeSpan.FromMinutes(10));
                      });
});

// Dependences

DependencesConfig.AddDependenceConfiguration(builder.Services);

// JWT

JwtConfig.AddJwtConfiguration(builder.Services, "techsyslog_techsyslog_techsyslog"); // Temporário

// MongoDb

MongoDbConfig.AddMongoDbConfiguration(builder.Services, builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(corsPadrao);

app.UseAuthorization();

app.MapControllers();

app.Run();
