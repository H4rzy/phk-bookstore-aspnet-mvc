# Web.config Fix Applied - MVC Routing Module Added

## 🔧 What Was Fixed

**File:** `Web.config`  
**Issue:** Missing `UrlRoutingModule-4.0` in the `<modules>` section

### Changes Made:

Added the following to `<system.webServer><modules>`:

```xml
<!-- Add URL Routing Module for MVC - CRITICAL for routing to work -->
<remove name="UrlRoutingModule-4.0" />
<add name="UrlRoutingModule-4.0" type="System.Web.Routing.UrlRoutingModule" preCondition="" />
```

## 🎯 Why This Matters

The `UrlRoutingModule` is **absolutely critical** for ASP.NET MVC routing to function. Without this module:
- IIS doesn't know how to route extensionless URLs (like `/Home/Index`)
- All MVC routes return **404 Not Found**
- Only static files (.html, .css, .js) work

## 📦 Files Ready for Deployment

Your project now has these test/diagnostic files ready:

1. **`test.html`** - Updated with next steps (already on server)
2. **`test-routing.aspx`** - ASP.NET diagnostic page (needs upload)
3. **`Web.config`** - Fixed with routing module

## 🚀 Next Steps to Deploy

### Option A: Re-publish Entire Project (Recommended)

1. **Visual Studio** → Right-click `DA-LTW` project
2. Click **Publish**
3. **IMPORTANT**: Select **Release** configuration (not Debug)
4. Publish to your hosting

This ensures all files including the updated Web.config are deployed.

### Option B: Manual Update (If you can't re-publish)

1. **Download the fixed `Web.config`** from your local project
2. **Upload it to hosting** via FTP/File Manager (replace existing)
3. **Upload `test-routing.aspx`** as well
4. **Restart the website** in hosting control panel (if option available)

## ✅ Verification Steps

After deploying the fix:

1. **Test static files** (should still work):
   ```
   http://duyphat-001-site1.ntempurl.com/test.html
   ```

2. **Test ASP.NET**:
   ```
   http://duyphat-001-site1.ntempurl.com/test-routing.aspx
   ```
   Expected: Page showing server info

3. **Test MVC routing**:
   ```
   http://duyphat-001-site1.ntempurl.com/Home/Test
   ```
   Expected: "MVC is working! Server time: ..."

4. **Test homepage**:
   ```
   http://duyphat-001-site1.ntempurl.com/
   ```
   Expected: 
   - ✅ Homepage loads (routing works!)
   - OR ❌ 500 error (routing works, but database connection issue - we'll fix that next)

## ⚠️ If Still Getting 404 After This Fix

Check these in hosting control panel:

1. **Application Configuration**:
   - Website must be configured as **IIS Application** (not just folder)
   - Right-click site folder → "Convert to Application"

2. **.NET Version**:
   - Must be .NET Framework **4.8** or **4.x** (NOT .NET Core)

3. **Pipeline Mode**:
   - Must be **Integrated** (not Classic)

4. **Verify files deployed**:
   - Check `Web.config` on server contains the routing module
   - Check `bin` folder has all DLL files
   - Check `Global.asax` exists

## 📞 Report Back

After deploying, please test and report:
- Does test-routing.aspx work?
- Does /Home/Test return text?
- Does homepage now load (or show 500 instead of 404)?

This will help determine if we need additional fixes!
