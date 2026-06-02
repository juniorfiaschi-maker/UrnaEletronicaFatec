using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<UrnaContext>(opt => opt.UseSqlite("Data Source=urna.db"));
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Mesario}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UrnaContext>();
    db.Database.EnsureCreated();

    // Seed mesário padrão
    if (!db.Mesarios.Any())
    {
        db.Mesarios.Add(new Mesario
        {
            Nome = "Administrador",
            Usuario = "admin",
            Senha = "1234"
        });
    }

    // Seed votos especiais — um registro por cargo
    if (!db.VotosEspeciais.Any())
    {
        db.VotosEspeciais.AddRange(
            new VotoEspecial { Cargo = Cargo.VEREADOR },
            new VotoEspecial { Cargo = Cargo.PREFEITO },
            new VotoEspecial { Cargo = Cargo.GOVERNADOR }
        );
    }

    db.SaveChanges();
}

app.Run();