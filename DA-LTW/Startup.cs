using System;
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

            // Configure authentication
            try
            {
                ConfigureAuth(app);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Auth configuration error: {ex.Message}");
                // Re-throw to make configuration errors visible
                throw;
            }
            
            // Initialize database roles
            // Only if database is available - don't block app startup
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    // Test connection first
                    if (context.Database.Exists())
                    {
                        DatabaseInitializer.InitializeAsync(context).Wait();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
                // Don't throw here - allow app to start even if DB init fails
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
