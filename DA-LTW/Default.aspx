<%@ Page Language="C#" %>
    <!DOCTYPE html>
    <html>

    <head>
        <title>PHK Bookstore - Redirect</title>
        <meta http-equiv="refresh" content="0;url=/Home/Index">
    </head>

    <body>
        <h1>Redirecting to PHK Bookstore...</h1>
        <p>If you are not redirected automatically, <a href="/Home/Index">click here</a>.</p>
        <script>
            window.location.href = '/Home/Index';
        </script>
    </body>

    </html>