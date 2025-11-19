using System.Reflection.Metadata.Ecma335;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var blogs = new List<Blog>
{
    new Blog { Title = "First Post", Content = "This is my first blog post." },
    new Blog { Title = "Second Post", Content = "This is my second blog post." }
};


app.MapGet("/", () => "Hello World!");

app.MapGet("/blogs/{id?}",(int id = 1) =>
{   
    if(id < 0 || id >= blogs.Count)
    {
        return Results.NotFound("Blog not found");
    }                               
    return Results.Ok(blogs[id]);
});

app.MapGet("/allblogs", () =>
{
    return blogs;
});

app.MapPost("/blogs", (Blog blog) =>
{
    blogs.Add(blog);
    return Results.Created($"/blogs/{blogs.Count - 1}", blog);
});

app.MapDelete("/blogs/{id}", (int id) =>
{
    if (id < 0 || id >= blogs.Count)
    {
        return Results.NotFound("Blog not found");
    }
    blogs.RemoveAt(id);
    return Results.NoContent();
});

app.MapPut("/blogs/{id}", (int id, Blog updatedBlog) =>
{
    if (id < 0 || id >= blogs.Count)
    {
        return Results.NotFound("Blog not found");
    }
    blogs[id] = updatedBlog;
    return Results.Ok(updatedBlog);
});

app.Run();

public class Blog
{
    public required String Title { get; set; }
    public required String Content { get; set; }
}
