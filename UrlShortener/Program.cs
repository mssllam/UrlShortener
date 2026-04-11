using Microsoft.AspNetCore.Mvc;
using UrlShortener;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

UrlStore store = new UrlStore();
UrlValidator validator = new UrlValidator();

const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";


app.MapPost("/shorten", ([FromBody] UrlRequest? request) => {

  

    if(request==null||!validator.valid(request.LongUrl))
    {
        return Results.BadRequest(new { error = "The Url is not valid" });
    }
        var url = request.LongUrl;
        //var shortcode = "abc123";
        var shortcode = store.GenerateCode(chars, 6);
        // urlMap[shortcode] = url;
        store.save(shortcode, url);

        return Results.Ok(new { shortcode,alturl = "http://localhost:5190/{shortcode}" });
    

});


app.MapGet("/{code}", (string code) => {
    if (store.TryGet(code, out var longUrl))
    {
        return Results.Redirect(longUrl); 
    }
    return Results.NotFound(new {error= "Short code not found" });
});

app.Run();
public record UrlRequest(string LongUrl);