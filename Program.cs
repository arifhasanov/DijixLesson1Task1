// Create a new WebApplication builder (entry point for ASP.NET Core app)
var builder = WebApplication.CreateBuilder();

// Build the app (creates the request pipeline)
var app = builder.Build();

// Define a single middleware that handles all incoming requests
app.Run(async (context) =>
{
    // Get the request path (e.g. "/api/length/Hello-World" or "/api")
    var path = context.Request.Path;

    // Case 1: path starts with "/api/length"
    if (path.StartsWithSegments("/api/length", out var remaining))
    {
        // Take the part of the path that comes after "/api/length"
        var input = remaining.Value.TrimStart('/'); // e.g. "Hello-World"

        // Calculate the length of the input string
        var length = input.Length;

        // Return an HTML response with parameter and its length
        await context.Response.WriteAsync(
            $@"<p>Parameter: {input}</p> <p>Length: {length.ToString()}</p>"
        );
    }
    // Case 2: path is exactly "/api" and input is passed as query string
    else if (path == "/api")
    {
        // Get the query string part (e.g. "?Hello-World")
        var query = context.Request.QueryString.Value;

        // Remove leading "?" to extract the string itself
        var input = query?.TrimStart('?');

        // If no input was provided → return error message
        if (string.IsNullOrEmpty(input))
        {
            await context.Response.WriteAsync("No parameter provided");
            return;
        }

        // Calculate the length of the input
        var length = input.Length;

        // Set Content-Type so the browser treats the response as HTML
        context.Response.ContentType = "text/html; charset=utf-8";

        // Write HTML response
        await context.Response.WriteAsync(
            $@"<p>Parameter: {input}</p> <p>Length: {length}</p>"
        );
    }
    // Case 3: any other path → return 404
    else
    {
        context.Response.StatusCode = 404;
        await context.Response.WriteAsync("Not Found");
    }
});

// Start the web application and block the thread until shutdown
app.Run();
