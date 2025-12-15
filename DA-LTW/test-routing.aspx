<%@ Page Language="C#" %>
    <!DOCTYPE html>
    <html>

    <head>
        <title>ASP.NET Routing Test</title>
        <style>
            body {
                font-family: 'Segoe UI', Arial, sans-serif;
                padding: 30px;
                background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                min-height: 100vh;
            }

            .container {
                max-width: 800px;
                margin: 0 auto;
                background: white;
                border-radius: 15px;
                box-shadow: 0 10px 40px rgba(0, 0, 0, 0.2);
                padding: 40px;
            }

            h1 {
                color: #27ae60;
                margin: 0 0 20px 0;
            }

            .info {
                background: #f8f9fa;
                padding: 15px;
                border-radius: 8px;
                margin: 15px 0;
                border-left: 4px solid #3498db;
            }

            .label {
                font-weight: bold;
                color: #333;
                display: inline-block;
                width: 150px;
            }

            .value {
                color: #0066cc;
                font-family: 'Courier New', monospace;
            }

            .test-section {
                margin: 30px 0;
            }

            .test-section h2 {
                color: #2c3e50;
                border-bottom: 2px solid #3498db;
                padding-bottom: 10px;
            }

            .test-links {
                list-style: none;
                padding: 0;
            }

            .test-links li {
                margin: 10px 0;
            }

            .test-links a {
                display: inline-block;
                padding: 10px 20px;
                background: #3498db;
                color: white;
                text-decoration: none;
                border-radius: 5px;
                transition: all 0.3s;
            }

            .test-links a:hover {
                background: #2980b9;
                transform: translateX(5px);
            }

            .success {
                color: #27ae60;
                font-size: 18px;
            }
        </style>
    </head>

    <body>
        <div class="container">
            <h1 class="success">✅ ASP.NET is Working!</h1>
            <p>If you can see this page, it means <strong>ASP.NET</strong> is running correctly on your server.</p>

            <div class="info">
                <div><span class="label">Server Time:</span> <span class="value">
                        <%= DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") %>
                    </span></div>
                <div><span class="label">.NET Version:</span> <span class="value">
                        <%= Environment.Version %>
                    </span></div>
                <div><span class="label">Machine Name:</span> <span class="value">
                        <%= Environment.MachineName %>
                    </span></div>
                <div><span class="label">OS Version:</span> <span class="value">
                        <%= Environment.OSVersion %>
                    </span></div>
            </div>

            <div class="test-section">
                <h2>🔍 Now Test MVC Routing</h2>
                <p>Click the links below to test if MVC routing is configured correctly:</p>

                <ul class="test-links">
                    <li>
                        <a href="/" target="_blank">🏠 Home Index (Default Route)</a>
                        <small style="display: block; margin-top: 5px; color: #666;">
                            Expected: Homepage loads | If 404: MVC routing not working
                        </small>
                    </li>
                    <li>
                        <a href="/Home/Test" target="_blank">🧪 Home Test Action</a>
                        <small style="display: block; margin-top: 5px; color: #666;">
                            Expected: Plain text "MVC is working! Server time: ..." | If 404: Routing broken
                        </small>
                    </li>
                    <li>
                        <a href="/Books" target="_blank">📚 Books Index</a>
                        <small style="display: block; margin-top: 5px; color: #666;">
                            Expected: Books listing page | If 404: Routing broken | If 500: Database issue
                        </small>
                    </li>
                </ul>
            </div>

            <div class="test-section">
                <h2>📋 Troubleshooting Guide</h2>
                <ul>
                    <li><strong>If MVC links return 404:</strong> Your site is not configured as an IIS Application, or
                        handlers are missing</li>
                    <li><strong>If MVC links return 500:</strong> MVC routing works! Check database connection next</li>
                    <li><strong>If you see page content:</strong> Everything is working! 🎉</li>
                </ul>
            </div>

            <div
                style="margin-top: 30px; padding: 20px; background: #fff3cd; border-left: 4px solid #ffc107; border-radius: 5px;">
                <strong>⚠️ Security Note:</strong> Delete this test file after verification to avoid exposing system
                information.
            </div>
        </div>
    </body>

    </html>