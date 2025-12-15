<%@ Page Language="C#" %>
    <!DOCTYPE html>
    <html>

    <head>
        <title>Minimal ASP Test</title>
    </head>

    <body>
        <h1>ASP.NET Basic Test</h1>
        <p>If you see this, ASP.NET is working!</p>
        <p>Server Time: <%= DateTime.Now.ToString() %>
        </p>
        <p>.NET Version: <%= Environment.Version %>
        </p>
    </body>

    </html>