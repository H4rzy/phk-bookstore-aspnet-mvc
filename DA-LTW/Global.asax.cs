using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;
using DA_LTW.Models;

namespace DA_LTW
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Disable automatic database initialization and model checking
            Database.SetInitializer<BookstoreContext>(null);
            
            AreaRegistration.RegisterAllAreas();
            
            // Web API Configuration - MUST be registered BEFORE MVC routes
            GlobalConfiguration.Configure(WebApiConfig.Register);
            
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            
            // Log successful startup
            LogMessage("Application started successfully at " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        }
        
        protected void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();
            if (exception != null)
            {
                // Log the full exception details
                string errorMessage = GetFullExceptionDetails(exception);
                LogMessage(errorMessage);
                
                // Clear the error and show detailed message (for debugging)
                Server.ClearError();
                
                Response.Clear();
                Response.ContentType = "text/html";
                Response.Write("<html><head><title>Application Error</title></head><body>");
                Response.Write("<h1 style='color:red'>Application Error Details</h1>");
                Response.Write("<pre style='background:#f4f4f4;padding:15px;overflow:auto'>");
                Response.Write(HttpUtility.HtmlEncode(errorMessage));
                Response.Write("</pre>");
                Response.Write("<p><strong>Error logged to:</strong> ~/App_Data/error_log.txt</p>");
                Response.Write("</body></html>");
                Response.End();
            }
        }
        
        private string GetFullExceptionDetails(Exception ex)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("=== ERROR at " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ===");
            sb.AppendLine("Request URL: " + (Request?.Url?.ToString() ?? "N/A"));
            
            Exception current = ex;
            int level = 0;
            while (current != null)
            {
                sb.AppendLine();
                sb.AppendLine(level == 0 ? "EXCEPTION:" : $"INNER EXCEPTION (Level {level}):");
                sb.AppendLine("Type: " + current.GetType().FullName);
                sb.AppendLine("Message: " + current.Message);
                sb.AppendLine("Source: " + current.Source);
                sb.AppendLine("StackTrace:");
                sb.AppendLine(current.StackTrace);
                
                current = current.InnerException;
                level++;
            }
            
            return sb.ToString();
        }
        
        private void LogMessage(string message)
        {
            try
            {
                string logPath = Server.MapPath("~/App_Data/error_log.txt");
                string logDir = Path.GetDirectoryName(logPath);
                
                if (!Directory.Exists(logDir))
                {
                    Directory.CreateDirectory(logDir);
                }
                
                File.AppendAllText(logPath, message + Environment.NewLine + Environment.NewLine);
            }
            catch
            {
                // Ignore logging errors
            }
        }
    }
}
