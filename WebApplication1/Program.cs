using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/health", () =>
{
    return "OK!";
});

app.MapGet("/users", () =>
{
    return Database.Users;
});

app.MapGet("/users/{id:int}", (int id) =>
{
    var user = Database.Users.FirstOrDefault(u => u.Id == id);
    if (user is null == true)
    {
        return Results.NotFound();
    }
    return Results.Ok(user);
});

app.MapGet("/users/{surname}", (string surname) =>
{
    var user = Database.Users.FirstOrDefault(u => u.Surname == surname);
    if (user is null == true)
    {
        return Results.NotFound();
    }
    return Results.Ok(user);
});

app.MapPost("/users", (User user) =>
{
    user.Id = Database.Users.Count > 0 ? Database.Users.Max(user => user.Id) + 1 : 1;

    Database.Users.Add(user);
    return Results.Created("/users", user);
});

app.MapPut("/users/{id:int}", (int id, User updatedUser) =>
{
    var user = Database.Users.FirstOrDefault(user => user.Id == user.Id);

    if (user is null)
    {
        return Results.NotFound();
    }

    user.Name = updatedUser.Name;
    user.Surname = updatedUser.Surname;

    return Results.Ok(user);
});
app.MapGet("/users/search?={name}", (string? name) =>
{
    if (string.IsNullOrWhiteSpace(name))
        return Results.Ok(Database.Users);

    var users = Database.Users
        .Where(u => u.Name != null &&
                    u.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
        .ToList();

    return Results.Ok(users);
});
app.MapDelete("/users/{id:int}", (int id) =>
{
    var user = Database.Users.FirstOrDefault(user => user.Id == id);

    if (user is null)
    {
        return Results.NotFound();
    }

    Database.Users.Remove(user);
    return Results.NoContent();
});
    //fdsfsfdsfdsf
app.MapDelete("/users", () =>
{
    Database.Users.Clear();
    return Results.NoContent();
});

app.Run();


public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
}

public static class Database
{
    public static List<User> Users { get; } = new List<User>();
}