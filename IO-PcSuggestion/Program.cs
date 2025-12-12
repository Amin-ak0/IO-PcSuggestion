var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IO_PcSuggestion.Services.PortService>();
builder.Services.AddSingleton<IO_PcSuggestion.Services.HardwareService>();
builder.Services.AddSingleton<IO_PcSuggestion.Services.SecurityService>();
builder.Services.AddSingleton<IO_PcSuggestion.Services.DeviceService>();
builder.Services.AddSingleton<IO_PcSuggestion.Services.UsbService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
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

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
