using Microsoft.EntityFrameworkCore;
using SorveteriaApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Configurar conexão com SQL Server
builder.Services.AddDbContext<SorveteriaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Adicionar os serviços de sessão
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Adicionar o suporte a Controllers com Views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configuração do pipeline de requisição (middleware)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Ativar o middleware de sessão
app.UseSession(); 

app.UseRouting();

// Configuração de autenticação/autorização (se necessário)
// app.UseAuthentication();
// app.UseAuthorization();

// Mapeamento de rotas
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();