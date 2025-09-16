using Server.Hubs;
using Server.Services;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSignalR(options =>
{
    options.MaximumParallelInvocationsPerClient = 4;
});


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();


builder.Services.AddSingleton<AgentRegistry>();


var app = builder.Build();


//app.UseSwagger();
//app.UseSwaggerUI();


app.MapHub<RelayHub>("/hub");
app.MapControllers();


app.Run();