using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using QaManagement.Data;  // DbContext とモデルの名前空間

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ サービス登録
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// 2️⃣ DbContext を登録（依存性注入）
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3️⃣ 必要に応じてその他サービスを登録
// builder.Services.AddScoped<MyService>();

var app = builder.Build();

// 4️⃣ ミドルウェア設定
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// 5️⃣ エンドポイント設定
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
