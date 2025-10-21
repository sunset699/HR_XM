using DAO;
using IServices;
using Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSession(options =>
{
    // 设置Session的超时时间为30分钟
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add services to the container.
builder.Services.AddControllersWithViews();

{
    builder.Services.AddMemoryCache();
    builder.Services.AddScoped<ICFFKService, CFFKService>();
    builder.Services.AddScoped<ICFSKService, CFSKService>();
    builder.Services.AddScoped<ICFTKService,CFTKService>();
    builder.Services.AddScoped<ICMServices,CMServices>();
    builder.Services.AddScoped<ISSDService,SSDService>();
    builder.Services.AddScoped<ICPCService,CPCService>();
    builder.Services.AddScoped<ISSService, SSService>();
    builder.Services.AddScoped<CMDAO>();
    builder.Services.AddScoped<ISGDService,SGDService>();
    builder.Services.AddScoped<ISGService, SGService>();
    builder.Services.AddScoped<IMCServices, MCServices>();
    builder.Services.AddScoped<IEMRService,EMRService>();
    builder.Services.AddScoped<IERServices,ERServices>();
    builder.Services.AddScoped<IHFService,HFService>();
    builder.Services.AddScoped<IUserServices, UserServices>();
    builder.Services.AddScoped<IRolesServices, RolesServices>();
    builder.Services.AddScoped<IERTService,ERTService>();
    builder.Services.AddScoped<IEIService,EIService>();
    builder.Services.AddScoped<IMenuService,MenuService>();
}

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "localhost:6379";
    //options.InstanceName = "cache_";//避免混乱
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
