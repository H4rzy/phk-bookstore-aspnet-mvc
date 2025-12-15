<%@ Page Language="C#" %>
    <%@ Import Namespace="System.Data.SqlClient" %>
        <%@ Import Namespace="System.Configuration" %>
            <!DOCTYPE html>
            <html>

            <head>
                <meta charset="utf-8">
                <title>Database Connection Test</title>
                <style>
                    body {
                        font-family: 'Segoe UI', Arial, sans-serif;
                        padding: 20px;
                        background: #f5f5f5;
                    }

                    .container {
                        max-width: 900px;
                        margin: 0 auto;
                        background: white;
                        border-radius: 10px;
                        padding: 30px;
                        box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
                    }

                    h1 {
                        color: #2c3e50;
                        border-bottom: 3px solid #3498db;
                        padding-bottom: 10px;
                    }

                    .test-section {
                        margin: 20px 0;
                        padding: 20px;
                        border-radius: 8px;
                    }

                    .success {
                        background: #d4edda;
                        border-left: 4px solid #28a745;
                    }

                    .error {
                        background: #f8d7da;
                        border-left: 4px solid #dc3545;
                    }

                    .info {
                        background: #d1ecf1;
                        border-left: 4px solid #17a2b8;
                    }

                    .code {
                        background: #f8f9fa;
                        padding: 10px;
                        border-radius: 5px;
                        font-family: 'Courier New', monospace;
                        font-size: 12px;
                        overflow-x: auto;
                        margin: 10px 0;
                    }

                    .label {
                        font-weight: bold;
                        color: #495057;
                    }

                    pre {
                        margin: 0;
                        white-space: pre-wrap;
                        word-wrap: break-word;
                    }

                    table {
                        width: 100%;
                        border-collapse: collapse;
                        margin: 10px 0;
                    }

                    table td {
                        padding: 8px;
                        border-bottom: 1px solid #dee2e6;
                    }

                    table td:first-child {
                        font-weight: bold;
                        width: 200px;
                        color: #495057;
                    }
                </style>
            </head>

            <body>
                <div class="container">
                    <h1>🔍 Database Connection Diagnostic</h1>

                    <% string connectionString="" ; string errorMessage="" ; string detailedError="" ; bool
                        connectionSuccess=false; bool tablesExist=false; int tableCount=0;
                        System.Collections.Generic.List<string> tableNames = new System.Collections.Generic.List<string>
                            ();

                            try
                            {
                            // Get connection string
                            connectionString =
                            ConfigurationManager.ConnectionStrings["BookstoreContext"]?.ConnectionString;

                            if (string.IsNullOrEmpty(connectionString))
                            {
                            errorMessage = "Connection string 'BookstoreContext' not found in Web.config!";
                            }
                            else
                            {
                            // Test 1: Basic connection
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                            conn.Open();
                            connectionSuccess = true;

                            // Test 2: Check if tables exist
                            string query = @"SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES
                            WHERE TABLE_TYPE = 'BASE TABLE'
                            AND TABLE_NAME != '__MigrationHistory'
                            ORDER BY TABLE_NAME";

                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                            while (reader.Read())
                            {
                            tableNames.Add(reader["TABLE_NAME"].ToString());
                            tableCount++;
                            }
                            }
                            }

                            tablesExist = tableCount > 0;
                            }
                            }
                            }
                            catch (SqlException ex)
                            {
                            errorMessage = ex.Message;
                            detailedError = ex.ToString();
                            }
                            catch (Exception ex)
                            {
                            errorMessage = ex.Message;
                            detailedError = ex.ToString();
                            }
                            %>

                            <!-- Connection String Info -->
                            <div class="test-section info">
                                <h2>📝 Connection String</h2>
                                <div class="code">
                                    <pre><%= Server.HtmlEncode(connectionString ?? "NOT FOUND") %></pre>
                                </div>
                                <table>
                                    <% if (!string.IsNullOrEmpty(connectionString)) { try { var builder=new
                                        SqlConnectionStringBuilder(connectionString); %>
                                        <tr>
                                            <td>Server:</td>
                                            <td>
                                                <%= Server.HtmlEncode(builder.DataSource) %>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Database:</td>
                                            <td>
                                                <%= Server.HtmlEncode(builder.InitialCatalog) %>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>User ID:</td>
                                            <td>
                                                <%= Server.HtmlEncode(builder.UserID) %>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Has Password:</td>
                                            <td>
                                                <%= string.IsNullOrEmpty(builder.Password) ? "No" : "Yes" %>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Integrated Security:</td>
                                            <td>
                                                <%= builder.IntegratedSecurity ? "Yes" : "No" %>
                                            </td>
                                        </tr>
                                        <% } catch { } } %>
                                </table>
                            </div>

                            <!-- Test 1: Connection -->
                            <div class="test-section <%= connectionSuccess ? " success" : "error" %>">
                                <h2>🔌 Test 1: Database Connection</h2>
                                <% if (connectionSuccess) { %>
                                    <p><strong>✅ SUCCESS:</strong> Successfully connected to database server!</p>
                                    <% } else { %>
                                        <p><strong>❌ FAILED:</strong> Cannot connect to database</p>
                                        <div class="code">
                                            <strong>Error Message:</strong><br>
                                            <pre><%= Server.HtmlEncode(errorMessage) %></pre>
                                        </div>
                                        <% if (!string.IsNullOrEmpty(detailedError)) { %>
                                            <details>
                                                <summary>Click for detailed error</summary>
                                                <div class="code" style="margin-top: 10px;">
                                                    <pre><%= Server.HtmlEncode(detailedError) %></pre>
                                                </div>
                                            </details>
                                            <% } %>
                                                <% } %>
                            </div>

                            <!-- Test 2: Tables -->
                            <% if (connectionSuccess) { %>
                                <div class="test-section <%= tablesExist ? " success" : "error" %>">
                                    <h2>📊 Test 2: Database Tables</h2>
                                    <% if (tablesExist) { %>
                                        <p><strong>✅ SUCCESS:</strong> Found <%= tableCount %> tables in database</p>
                                        <div class="code">
                                            <strong>Tables:</strong><br>
                                            <% foreach (var table in tableNames) { %>
                                                • <%= Server.HtmlEncode(table) %><br>
                                                    <% } %>
                                        </div>
                                        <% } else { %>
                                            <p><strong>⚠️ WARNING:</strong> Database is empty - no tables found!</p>
                                            <p>This is why the website returns 500 error. The application tries to query
                                                tables that don't exist.</p>
                                            <div
                                                style="margin-top: 15px; padding: 15px; background: #fff3cd; border-left: 4px solid #ffc107; border-radius: 5px;">
                                                <strong>Next Step:</strong> Run the SQL migration script from
                                                <code>DATABASE_MIGRATION_GUIDE.md</code> to create tables.
                                            </div>
                                            <% } %>
                                </div>
                                <% } %>

                                    <!-- Diagnosis Summary -->
                                    <div class="test-section info">
                                        <h2>🎯 Diagnosis Summary</h2>
                                        <% if (!connectionSuccess) { %>
                                            <p><strong>Problem:</strong> Cannot connect to database server</p>
                                            <p><strong>Possible Causes:</strong></p>
                                            <ul>
                                                <li>Connection string is incorrect (server, database name, credentials)
                                                </li>
                                                <li>Firewall blocking connection</li>
                                                <li>Database server is down</li>
                                                <li>Network issue between hosting and database server</li>
                                            </ul>
                                            <p><strong>Solution:</strong></p>
                                            <ol>
                                                <li>Verify connection string in Web.config on server</li>
                                                <li>Test connection using SQL Server Management Studio</li>
                                                <li>Check hosting firewall/IP whitelist settings</li>
                                                <li>Contact hosting support if needed</li>
                                            </ol>
                                            <% } else if (!tablesExist) { %>
                                                <p><strong>Problem:</strong> Database exists but has no tables</p>
                                                <p><strong>Impact:</strong> Application tries to query Books,
                                                    Categories, etc. but they don't exist → SQL Exception → 500 error
                                                </p>
                                                <p><strong>Solution:</strong></p>
                                                <ol>
                                                    <li>Open <code>DATABASE_MIGRATION_GUIDE.md</code></li>
                                                    <li>Use <strong>Option 3</strong> (Manual SQL Script)</li>
                                                    <li>Connect to database via SSMS or hosting SQL panel</li>
                                                    <li>Run the complete CREATE TABLE script</li>
                                                    <li>Refresh this page to verify tables are created</li>
                                                    <li>Homepage should work after that!</li>
                                                </ol>
                                                <% } else { %>
                                                    <p><strong>✅ Database is properly set up!</strong></p>
                                                    <p>If the website still shows 500 error, the problem is in
                                                        application code, not database connection.</p>
                                                    <p><strong>Next Steps:</strong></p>
                                                    <ul>
                                                        <li>Try accessing homepage: <a href="/">Go to Homepage</a></li>
                                                        <li>If still error, check application logs</li>
                                                        <li>Verify all migrations were applied correctly</li>
                                                    </ul>
                                                    <% } %>
                                    </div>

                                    <div
                                        style="margin-top: 30px; padding: 15px; background: #e9ecef; border-radius: 5px; font-size: 12px; color: #6c757d;">
                                        <strong>⚠️ Security Note:</strong> Delete this test file
                                        (<code>test-database.aspx</code>) after troubleshooting to avoid exposing
                                        database information.
                                    </div>
                </div>
            </body>

            </html>