using LocalAiChat.AiLibrary.AI_ConversationHelper;
using LocalAiChat.AiLibrary.AI_Models;
using LocalAiChat.AiLibrary.Network;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.Configure<AiConfig>(builder.Configuration.GetSection("AI-Config"));

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<INotificationService, ChatSessionService>();
builder.Services.AddScoped<IAICommunicationManager, AINetworkManager>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.UseSession(); // Add before app.MapRazorPages()
app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
