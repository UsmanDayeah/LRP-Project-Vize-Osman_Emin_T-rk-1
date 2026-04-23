using LRP_Project.Data;
using LRP_Project.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=labarotvar.db"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseHttpsRedirection();

// TEST
app.MapGet("/api/test", () => "API çalışıyor");

// ================= SEED ADMIN =================
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Users.Any(u => u.Role == "Admin"))
    {
        db.Users.Add(new User
        {
            StudentNumber = "admin",
            FullName = "System Admin",
            Password = "1234",
            Role = "admin"
        });

        db.SaveChanges();
    }
}

// ================= AUTH =================
app.MapPost("/api/login", (AppDbContext db, LoginDto dto) =>
{
    var user = db.Users.FirstOrDefault(x =>
        x.StudentNumber == dto.StudentNumber &&
        x.Password == dto.Password);

    if (user == null)
        return Results.BadRequest("Kullanıcı bulunamadı");

    return Results.Ok(new
    {
        user.Id,
        user.FullName,
        user.Role
    });
});

// ================= LAB =================
app.MapGet("/api/labs", (AppDbContext db) => db.Labs.ToList());

app.MapPost("/api/labs", (AppDbContext db, Lab lab) =>
{
    db.Labs.Add(lab);
    db.SaveChanges();
    return Results.Ok(lab);
});

// ================= COMPUTER =================
app.MapPost("/api/computers", (AppDbContext db, Computer pc) =>
{
    var lab = db.Labs.FirstOrDefault(x => x.Id == pc.LabId);
    if (lab == null) return Results.BadRequest("Lab bulunamadı");

    int count = db.Computers.Count(x => x.LabId == pc.LabId) + 1;
    pc.AssetCode = $"{lab.Name.ToUpper()}-PC-{count:00}";

    db.Computers.Add(pc);
    db.SaveChanges();

    return Results.Ok(pc);
});

app.MapGet("/api/computers", (AppDbContext db) =>
{
    return db.Computers
        .Include(x => x.Lab)
        .Include(x => x.User)
        .ToList();
});

// ================= ASSIGN =================
app.MapPost("/api/assign", (AppDbContext db, AssignDto dto) =>
{
    var pc = db.Computers.FirstOrDefault(x => x.Id == dto.ComputerId);
    if (pc == null) return Results.BadRequest("PC bulunamadı");

    var user = db.Users.FirstOrDefault(x => x.StudentNumber == dto.StudentNumber);

    if (user == null)
    {
        user = new User
        {
            StudentNumber = dto.StudentNumber,
            FullName = dto.FullName,
            Password = dto.StudentNumber,
            Role = "Student"
        };

        db.Users.Add(user);
        db.SaveChanges();
    }

    pc.User = user;
    db.SaveChanges();

    return Results.Ok("Atama başarılı");
});
app.MapDelete("/api/labs/{id}", (AppDbContext db, int id) =>
{
    var lab = db.Labs.FirstOrDefault(x => x.Id == id);

    if (lab == null)
        return Results.NotFound("Lab bulunamadı");

    db.Labs.Remove(lab);
    db.SaveChanges();

    return Results.Ok("Silindi");
});

app.Run();