using web2site.Services;

var builder = WebApplication.CreateBuilder(args);

// Razor Pages servisi
builder.Services.AddRazorPages();

// Bizim yazdığımız MongoDB servisini ekliyoruz
builder.Services.AddSingleton<MotoService>();

// Session desteği
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Session middleware

app.UseAuthorization();

app.MapRazorPages();

app.Run();