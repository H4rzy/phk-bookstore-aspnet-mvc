using System;
using System.IO;
using DA_LTW.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security.Cookies;
using Owin;

[assembly: OwinStartup(typeof(DA_LTW.Startup))]

namespace DA_LTW
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            try
            {
                LogStartup("OWIN Configuration starting...");
                
                // Configure authentication
                ConfigureAuth(app);
                LogStartup("Authentication configured successfully.");
                
                // Initialize database roles
                // Only if database is available - don't block app startup
                try
                {
                    LogStartup("Attempting database initialization...");
                    using (var context = new ApplicationDbContext())
                    {
                        // Test connection first
                        if (context.Database.Exists())
                        {
                            LogStartup("Database exists, initializing roles...");
                            DatabaseInitializer.InitializeAsync(context).Wait();
                            LogStartup("Database roles initialized successfully.");
                        }
                        else
                        {
                            LogStartup("WARNING: Database does not exist!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogStartup($"Database initialization error (non-fatal): {ex.GetType().Name}: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        LogStartup($"  Inner: {ex.InnerException.Message}");
                    }
                    // Don't throw here - allow app to start even if DB init fails
                }
                
                LogStartup("OWIN Configuration completed successfully.");
            }
            catch (Exception ex)
            {
                LogStartup($"FATAL OWIN ERROR: {ex.GetType().Name}: {ex.Message}");
                LogStartup($"StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    LogStartup($"Inner Exception: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                    LogStartup($"Inner StackTrace: {ex.InnerException.StackTrace}");
                }
                throw; // Re-throw so the error is visible
            }
        }
        
        private void LogStartup(string message)
        {
            try
            {
                // Use a path that should work on most hosting
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string logPath = Path.Combine(basePath, "App_Data", "startup_log.txt");
                string logDir = Path.GetDirectoryName(logPath);
                
                if (!Directory.Exists(logDir))
                {
                    Directory.CreateDirectory(logDir);
                }
                
                string logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
                File.AppendAllText(logPath, logLine + Environment.NewLine);
            }
            catch
            {
                // Ignore logging errors
            }
        }

        // For more information on configuring authentication, please visit https://go.microsoft.com/fwlink/?LinkId=301864
        public void ConfigureAuth(IAppBuilder app)
        {
            // Configure the db context, user manager and signin manager to use a single instance per request
            app.CreatePerOwinContext(ApplicationDbContext.Create);
            app.CreatePerOwinContext<ApplicationUserManager>(ApplicationUserManager.Create);
            app.CreatePerOwinContext<ApplicationSignInManager>(ApplicationSignInManager.Create);

            // Enable the application to use a cookie to store information for the signed in user
            // and to use a cookie to temporarily store information about a user logging in with a third party login provider
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Account/Login"),
                Provider = new CookieAuthenticationProvider
                {
                    OnValidateIdentity = SecurityStampValidator.OnValidateIdentity<ApplicationUserManager, ApplicationUser>(
                        validateInterval: TimeSpan.FromMinutes(30),
                        regenerateIdentity: (manager, user) => user.GenerateUserIdentityAsync(manager))
                }
            });

            app.UseExternalSignInCookie(DefaultAuthenticationTypes.ExternalCookie);
        }
    }
}

