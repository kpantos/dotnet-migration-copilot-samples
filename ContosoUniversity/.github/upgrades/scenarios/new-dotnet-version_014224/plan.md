# .NET Framework 4.8 to .NET 10.0 Migration Plan
## ContosoUniversity Solution

---

## Table of Contents

1. [Executive Summary](#executive-summary)
2. [Migration Strategy](#migration-strategy)
3. [Detailed Dependency Analysis](#detailed-dependency-analysis)
4. [Project-by-Project Plans](#project-by-project-plans)
5. [Package Update Reference](#package-update-reference)
6. [Breaking Changes Catalog](#breaking-changes-catalog)
7. [Risk Management](#risk-management)
8. [Testing & Validation Strategy](#testing--validation-strategy)
9. [Complexity & Effort Assessment](#complexity--effort-assessment)
10. [Source Control Strategy](#source-control-strategy)
11. [Success Criteria](#success-criteria)

---

## Executive Summary

### Scenario Description
Migrate the ContosoUniversity ASP.NET MVC application from .NET Framework 4.8 to .NET 10.0. This involves transitioning from ASP.NET Framework to ASP.NET Core, converting from classic project format to SDK-style, and replacing incompatible technologies.

### Scope
**Projects Affected**: 1 project (ContosoUniversity.csproj)

**Current State**:
- Target Framework: .NET Framework 4.8
- Project Type: Classic ASP.NET MVC Web Application
- Total Lines of Code: 3,392
- NuGet Packages: 45 packages
- Code Files: 56 files (15 with compatibility issues)

**Target State**:
- Target Framework: .NET 10.0
- Project Type: SDK-style ASP.NET Core Web Application
- Updated Packages: 26 packages requiring updates
- Resolved API Issues: 92 API compatibility issues

### Selected Strategy
**All-At-Once Strategy** - Single atomic upgrade operation for all components.

**Rationale**: 
- Single project solution (no inter-project dependencies to manage)
- Framework transition requires coordinated changes across all layers
- Cannot maintain mixed .NET Framework/.NET Core state
- ASP.NET Framework → ASP.NET Core migration is inherently atomic

### Complexity Assessment

**Discovered Metrics**:
- **API Compatibility**: 92 issues (63 binary incompatible, 29 source incompatible)
- **Package Updates**: 26 packages need updates, 1 security vulnerability
- **Feature Migrations**: 3 major architectural changes required
- **Estimated Code Impact**: 92+ lines (2.7% of codebase minimum)

**Complexity Classification**: **High Complexity**

**Justification**:
1. **Major Framework Transition**: .NET Framework 4.8 → .NET 10.0 crosses architectural boundary (Framework → Core)
2. **Web Stack Migration**: ASP.NET Framework → ASP.NET Core requires complete application model redesign
3. **Critical Technology Replacements**:
   - **MSMQ**: 59 API issues - requires architectural replacement with modern message queue
   - **Legacy Configuration**: 16 issues - migrate from web.config to appsettings.json
   - **System.Web APIs**: 16 issues - migrate to ASP.NET Core equivalents
4. **SDK Conversion**: Project file must be completely restructured
5. **Security Risk**: Microsoft.Data.SqlClient has known vulnerability requiring immediate update

### Critical Issues

**🔴 High Priority**:
1. **Security Vulnerability**: Microsoft.Data.SqlClient 2.1.4 has security vulnerability (upgrade to 7.0.0)
2. **MSMQ Dependency**: System.Messaging not supported in .NET Core - requires architectural decision
3. **ASP.NET Core Migration**: Global.asax, RouteCollection, System.Web.Optimization must be replaced
4. **SDK-style Conversion**: Project file structure incompatible with .NET 10.0

### Recommended Approach
**Phased All-At-Once Migration**: Execute as single coordinated operation broken into logical phases for clarity, with each phase building on the previous. Cannot pause between phases as intermediate states are non-functional.

### Iteration Strategy
Generating plan through **complexity-based iterations**:
- Foundation phases establish migration strategy and dependencies
- Detailed phases cover SDK conversion, package updates, code migrations
- Risk-first approach addresses MSMQ, security, and breaking changes explicitly

---

## Migration Strategy

### Approach Selection

**Selected Strategy**: **All-At-Once Strategy**

**Justification**:
1. **Single Project**: No coordination across multiple projects required
2. **Architectural Boundary**: Cannot maintain hybrid .NET Framework/.NET Core state
3. **Web Framework Transition**: ASP.NET Framework → ASP.NET Core is inherently atomic
4. **All-or-Nothing**: Intermediate states (partial migration) are non-functional

**Alternative Considered**: Incremental migration not feasible - cannot run partially migrated ASP.NET application.

### All-At-Once Strategy Rationale

**Why This Strategy Fits**:
- Solution complexity (single project) supports atomic upgrade
- Framework transition requires complete replacement of web stack
- No opportunity for phased rollout within single web application
- All packages and code must target same framework version
- Fastest path to completion for this size/scope

**Strategy-Specific Considerations**:
- **Higher Initial Risk**: All changes applied in single operation
- **Mitigation**: Comprehensive testing, thorough planning, source control safety net
- **Larger Testing Surface**: Entire application changes at once
- **Mitigation**: Systematic validation checklist, phase-by-phase verification
- **Coordination**: All aspects of application (routing, configuration, DI, middleware) change simultaneously
- **Mitigation**: Detailed migration steps per component

### Dependency-Based Ordering

**Migration Sequence** (strictly ordered):

1. **Prerequisites** → Ensure tools and environment ready
2. **SDK Conversion** → Enable modern project format (blocks all other work)
3. **Framework Update** → Change TargetFramework to net10.0 (enables package updates)
4. **Package Updates** → Update/remove/add packages (blocks code changes)
5. **Code Migration** → Fix API incompatibilities (blocks build)
6. **Build Fixes** → Resolve compilation errors (blocks testing)
7. **Testing** → Validate functionality (final gate)

**Rationale for Ordering**:
- **SDK First**: Classic project format cannot target .NET 10.0
- **Framework Before Packages**: Package versions depend on target framework
- **Packages Before Code**: Code changes reference updated package APIs
- **Build Before Tests**: Must compile before testing
- **Linear Dependencies**: Each step enables the next

### Execution Approach

**Single Coordinated Operation**:
- All changes committed as cohesive unit
- No intermediate deployments
- Development environment transitions atomically
- Source control: single feature branch for entire migration

**Phases Are Organizational, Not Temporal**:
- Phases structure the plan for human understanding
- Execution proceeds continuously through all phases
- Cannot pause mid-migration (no stable intermediate state)
- Each phase's completion is prerequisite for next phase

### Parallel vs Sequential Execution

**Sequential Execution Required**:
- **No Parallelization Possible**: Single project, strict dependency chain
- **Developer Focus**: One migration task at a time
- **Risk Management**: Validate each phase before proceeding

**Why No Parallelism**:
- Cannot update packages before SDK conversion
- Cannot fix code before packages updated
- Cannot test before build succeeds
- Linear dependency chain prevents any parallel work

### Risk Management Approach

**All-At-Once Risk Mitigation**:
1. **Comprehensive Planning**: Detailed step-by-step plan (this document)
2. **Source Control Safety**: Dedicated feature branch, atomic commits
3. **Phase Validation**: Verify each phase completion before proceeding
4. **Rollback Plan**: Git branch enables instant rollback if needed
5. **MSMQ Decision**: Architectural decision documented before code changes
6. **Security Priority**: Vulnerability addressed in package update phase

**Strategy-Specific Risks**:
- ⚠️ **Risk**: All changes fail/succeed together
- ✅ **Mitigation**: Thorough testing before final commit
- ⚠️ **Risk**: Larger blast radius if issues discovered
- ✅ **Mitigation**: Comprehensive validation checklist
- ⚠️ **Risk**: Cannot deploy partial improvements
- ✅ **Mitigation**: Acceptable for single-project solution

---

## Detailed Dependency Analysis

### Project Structure

**Single Project Solution**:
- **ContosoUniversity.csproj**: Main ASP.NET MVC web application
- **Dependencies**: 0 project dependencies
- **Dependants**: 0 downstream projects

### Dependency Graph Summary

```
ContosoUniversity.csproj (standalone)
├── No project dependencies
└── No dependent projects
```

**Implications**:
- No inter-project coordination required
- All changes can be applied atomically
- No dependency ordering concerns
- Single build/test cycle

### Migration Phase Grouping

**Phase 0: Prerequisites & Preparation**
- Verify .NET 10.0 SDK installation
- Backup current state
- Document MSMQ architectural decision

**Phase 1: SDK Conversion & Framework Update** (Atomic Operation)
- Convert project to SDK-style format
- Update TargetFramework to net10.0
- Resolve project file compatibility

**Phase 2: Package Updates** (Atomic Operation)
- Remove incompatible packages
- Update all compatible packages to .NET 10.0 versions
- Add ASP.NET Core framework references
- Address security vulnerability

**Phase 3: Code Migration** (Atomic Operation)
- Migrate System.Web APIs to ASP.NET Core
- Replace System.Messaging with modern alternative
- Migrate configuration from web.config to appsettings.json
- Update Global.asax to Program.cs/Startup.cs
- Migrate bundling/minification

**Phase 4: Build & Compilation Fixes**
- Restore dependencies
- Build solution
- Fix compilation errors
- Address breaking changes

**Phase 5: Testing & Validation**
- Execute test suite (if present)
- Manual functional validation
- Performance verification

### Critical Path

The migration follows a strict sequential path due to interdependencies:

1. **SDK Conversion** (prerequisite for all other changes)
2. **Framework Update** (enables .NET 10.0 features)
3. **Package Updates** (must precede code changes)
4. **Code Migration** (addresses API incompatibilities)
5. **Testing** (validates all changes)

**Cannot parallelize** - each phase depends on successful completion of previous phase.

### Circular Dependencies
**None detected** - Single project with no inter-project relationships.

---

## Project-by-Project Plans

## Project-by-Project Plans

### ContosoUniversity.csproj

**Current State**:
- Target Framework: net48 (.NET Framework 4.8)
- Project Format: Classic (non-SDK-style)
- Project Type: ASP.NET MVC Web Application
- Lines of Code: 3,392
- Code Files: 56 (15 with compatibility issues)
- NuGet Packages: 45 packages
- Dependencies: None
- Dependants: None

**Target State**:
- Target Framework: net10.0 (.NET 10.0)
- Project Format: SDK-style
- Project Type: ASP.NET Core Web Application
- Updated Packages: 26 packages upgraded, 9 removed, ASP.NET Core framework references added
- Resolved Issues: 92 API compatibility issues addressed

---

### Migration Steps

#### Step 1: Prerequisites

**Objective**: Ensure environment ready for .NET 10.0 migration

**Actions**:
1. Verify .NET 10.0 SDK installed on development machine
   - Check: `dotnet --list-sdks`
   - Expected: SDK version 10.0.x present
   - If missing: Download and install from https://dotnet.microsoft.com/download/dotnet/10.0

2. Check for global.json in repository root or solution folder
   - If present: Verify SDK version is compatible with .NET 10.0
   - If pinned to older version: Update or remove constraint
   - Recommendation: Allow .NET 10.0 SDK usage

3. **CRITICAL ARCHITECTURAL DECISION**: Choose MSMQ Replacement
   - **Current Usage**: System.Messaging APIs (59 occurrences)
   - **Not Supported**: System.Messaging does not exist in .NET Core/.NET
   - **Decision Required**: Select replacement technology before code migration
   - **Options**:
     - ✅ **Azure Service Bus**: Cloud-based, enterprise messaging, best for Azure deployments
     - ✅ **RabbitMQ**: Open-source, widely adopted, self-hosted or cloud
     - ✅ **MassTransit**: Abstraction layer supporting multiple transports
     - ⚠️ **Experimental MSMQ shims**: Not recommended for production
   - **Impact**: Code changes in Phase 3 depend on this decision
   - **Deliverable**: Document chosen technology and connection configuration

4. Create backup/checkpoint
   - Current branch: `upgrade-to-NET10` (already created)
   - Original state: preserved on `main` branch
   - Tag current state: `git tag before-migration`

**Validation Criteria**:
- [ ] .NET 10.0 SDK available
- [ ] Global.json compatible (if exists)
- [ ] MSMQ replacement technology selected and documented
- [ ] Backup created

---

#### Step 2: SDK-Style Conversion

**Objective**: Convert classic .csproj to SDK-style format

**Actions**:
1. Use automated conversion tool or manual conversion
   - Recommended: Use `dotnet upgrade-assistant` or manual conversion
   - Backup current .csproj before changes

2. Create new SDK-style ContosoUniversity.csproj structure:
   ```xml
   <Project Sdk="Microsoft.NET.Sdk.Web">
     <PropertyGroup>
       <TargetFramework>net10.0</TargetFramework>
       <Nullable>enable</Nullable>
       <ImplicitUsings>enable</ImplicitUsings>
     </PropertyGroup>

     <!-- Package references to be added in Step 3 -->
   </Project>
   ```

3. Migrate project references and settings:
   - Remove obsolete elements: `<Reference>` to GAC assemblies (System.Web, etc.)
   - Remove `<Compile>` elements (SDK auto-includes .cs files)
   - Remove `<Content>` for standard files (SDK auto-includes wwwroot, etc.)
   - Preserve: Custom build actions, embedded resources, special file inclusions
   - Convert: Assembly attributes to project properties where applicable

4. Update project structure for ASP.NET Core:
   - Create `wwwroot` folder for static files (CSS, JS, images)
   - Move `Content` and `Scripts` folders to `wwwroot` if present
   - Prepare for Program.cs/Startup.cs (created in code migration phase)

5. Update .csproj file reference in solution file if needed

**Validation Criteria**:
- [ ] Project file is SDK-style format
- [ ] Project loads in Visual Studio
- [ ] Solution Explorer shows all files
- [ ] No missing file references
- [ ] Build attempted (may have errors - expected at this stage)

---

#### Step 3: Framework Update

**Objective**: Update TargetFramework to net10.0

**Actions**:
1. Update `<TargetFramework>` element in ContosoUniversity.csproj:
   ```xml
   <TargetFramework>net10.0</TargetFramework>
   ```

2. Add ASP.NET Core framework reference (implicit with Microsoft.NET.Sdk.Web)
   - SDK automatically includes ASP.NET Core framework reference
   - No explicit `<FrameworkReference>` needed with Web SDK

3. Verify target framework updated:
   - Check project properties in Visual Studio
   - Verify "Target Framework" shows ".NET 10.0"

**Validation Criteria**:
- [ ] TargetFramework set to net10.0
- [ ] Project recognizes .NET 10.0 APIs
- [ ] Framework references available

---

#### Step 4: Package Updates

**Objective**: Update, remove, and add NuGet packages for .NET 10.0 compatibility

See §[Package Update Reference](#package-update-reference) for complete package matrix.

**Package Categories**:

**A. Packages to Remove** (9 packages - functionality included in framework or incompatible):
- Microsoft.AspNet.Mvc (replaced by ASP.NET Core MVC)
- Microsoft.AspNet.Razor (included in ASP.NET Core)
- Microsoft.AspNet.WebPages (included in ASP.NET Core)
- Microsoft.AspNet.Web.Optimization (migrate to different bundling approach)
- Microsoft.CodeDom.Providers.DotNetCompilerPlatform (included in framework)
- Microsoft.Web.Infrastructure (included in framework)
- NETStandard.Library (implicit reference)
- System.Buffers (included in framework)
- System.ComponentModel.Annotations (included in framework)
- System.Memory (included in framework)
- System.Numerics.Vectors (included in framework)
- System.Threading.Tasks.Extensions (included in framework)

**B. Packages to Update** (26 packages - newer versions available):

**Entity Framework Core** (7 packages):
- Microsoft.EntityFrameworkCore: 3.1.32 → 10.0.5
- Microsoft.EntityFrameworkCore.Abstractions: 3.1.32 → 10.0.5
- Microsoft.EntityFrameworkCore.Analyzers: 3.1.32 → 10.0.5
- Microsoft.EntityFrameworkCore.Relational: 3.1.32 → 10.0.5
- Microsoft.EntityFrameworkCore.SqlServer: 3.1.32 → 10.0.5
- Microsoft.EntityFrameworkCore.Tools: 3.1.32 → 10.0.5

**Microsoft.Extensions** (14 packages):
- Microsoft.Extensions.Caching.Abstractions: 3.1.32 → 10.0.5
- Microsoft.Extensions.Caching.Memory: 3.1.32 → 10.0.5
- Microsoft.Extensions.Configuration: 3.1.32 → 10.0.5
- Microsoft.Extensions.Configuration.Abstractions: 3.1.32 → 10.0.5
- Microsoft.Extensions.Configuration.Binder: 3.1.32 → 10.0.5
- Microsoft.Extensions.DependencyInjection: 3.1.32 → 10.0.5
- Microsoft.Extensions.DependencyInjection.Abstractions: 3.1.32 → 10.0.5
- Microsoft.Extensions.Logging: 3.1.32 → 10.0.5
- Microsoft.Extensions.Logging.Abstractions: 3.1.32 → 10.0.5
- Microsoft.Extensions.Options: 3.1.32 → 10.0.5
- Microsoft.Extensions.Primitives: 3.1.32 → 10.0.5

**Microsoft Base Class Libraries** (4 packages):
- Microsoft.Bcl.AsyncInterfaces: 1.1.1 → 10.0.5
- Microsoft.Bcl.HashCode: 1.1.1 → 6.0.0
- System.Collections.Immutable: 1.7.1 → 10.0.5
- System.Diagnostics.DiagnosticSource: 4.7.1 → 10.0.5
- System.Runtime.CompilerServices.Unsafe: 4.5.3 → 6.1.2

**Security Critical** (1 package):
- 🔴 **Microsoft.Data.SqlClient: 2.1.4 → 7.0.0** (SECURITY VULNERABILITY)

**Other** (3 packages):
- Newtonsoft.Json: 13.0.3 → 13.0.4

**C. Packages Requiring Replacement**:
- Antlr: 3.4.1.9004 → Replace with Antlr4: 4.6.6

**D. Deprecated Packages Needing Alternative**:
- Microsoft.Identity.Client: 4.21.1 (deprecated - evaluate if still needed, consider Microsoft.Identity.Web)

**E. Compatible Packages** (keep current versions):
- bootstrap: 5.3.3
- jQuery: 3.7.1
- jQuery.Validation: 1.21.0
- Microsoft.Data.SqlClient.SNI.runtime: 2.1.1
- Microsoft.jQuery.Unobtrusive.Validation: 4.0.0
- Modernizr: 2.6.2
- WebGrease: 1.5.2

**Actions**:
1. Remove incompatible packages (list A)
2. Update all packages to .NET 10.0 versions (list B)
3. Replace Antlr with Antlr4 (if still needed)
4. Evaluate Microsoft.Identity.Client usage (if needed, migrate to Microsoft.Identity.Web)
5. Keep compatible packages unchanged (list E)

**Package Update Commands**:
```bash
# Remove incompatible packages
dotnet remove package Microsoft.AspNet.Mvc
dotnet remove package Microsoft.AspNet.Razor
dotnet remove package Microsoft.AspNet.WebPages
dotnet remove package Microsoft.AspNet.Web.Optimization
dotnet remove package Microsoft.CodeDom.Providers.DotNetCompilerPlatform
dotnet remove package Microsoft.Web.Infrastructure
dotnet remove package NETStandard.Library
dotnet remove package System.Buffers
dotnet remove package System.ComponentModel.Annotations
dotnet remove package System.Memory
dotnet remove package System.Numerics.Vectors
dotnet remove package System.Threading.Tasks.Extensions

# Update Entity Framework Core packages
dotnet add package Microsoft.EntityFrameworkCore --version 10.0.5
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.5
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.5

# Update Microsoft.Extensions packages
dotnet add package Microsoft.Extensions.Caching.Memory --version 10.0.5
dotnet add package Microsoft.Extensions.Configuration --version 10.0.5
dotnet add package Microsoft.Extensions.DependencyInjection --version 10.0.5
dotnet add package Microsoft.Extensions.Logging --version 10.0.5
dotnet add package Microsoft.Extensions.Options --version 10.0.5

# Update other packages
dotnet add package Microsoft.Data.SqlClient --version 7.0.0
dotnet add package Newtonsoft.Json --version 13.0.4
dotnet add package System.Collections.Immutable --version 10.0.5
dotnet add package System.Diagnostics.DiagnosticSource --version 10.0.5

# Replace Antlr if needed
dotnet remove package Antlr
dotnet add package Antlr4 --version 4.6.6
```

**Validation Criteria**:
- [ ] All incompatible packages removed
- [ ] All packages updated to .NET 10.0 compatible versions
- [ ] Security vulnerability (Microsoft.Data.SqlClient) resolved
- [ ] `dotnet restore` succeeds
- [ ] No package dependency conflicts
- [ ] No package downgrade warnings

---

#### Step 5: Code Migration - Expected Breaking Changes

**Objective**: Address 92 API compatibility issues and migrate ASP.NET Framework to ASP.NET Core

See §[Breaking Changes Catalog](#breaking-changes-catalog) for comprehensive API migration details.

**Migration Categories**:

**A. MSMQ Replacement (59 issues) - HIGH PRIORITY**

**Affected Files**:
- Any files using `System.Messaging` namespace
- Typical patterns: MessageQueue initialization, Send, Receive operations

**Current API Pattern**:
```csharp
using System.Messaging;

// Create queue
MessageQueue queue = new MessageQueue(@".\Private$\MyQueue");
queue.Formatter = new XmlMessageFormatter(new Type[] { typeof(MyMessage) });

// Send message
queue.Send(new Message(myObject) { Label = "MyLabel", Priority = MessagePriority.Normal });

// Receive message
Message msg = queue.Receive(TimeSpan.FromSeconds(30));
MyMessage result = (MyMessage)msg.Body;
```

**Replacement Pattern** (depends on chosen technology - example with Azure Service Bus):
```csharp
using Azure.Messaging.ServiceBus;

// Create client
ServiceBusClient client = new ServiceBusClient(connectionString);
ServiceBusSender sender = client.CreateSender(queueName);

// Send message
ServiceBusMessage message = new ServiceBusMessage(JsonSerializer.Serialize(myObject));
await sender.SendMessageAsync(message);

// Receive message
ServiceBusReceiver receiver = client.CreateReceiver(queueName);
ServiceBusReceivedMessage msg = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(30));
MyMessage result = JsonSerializer.Deserialize<MyMessage>(msg.Body.ToString());
```

**API Replacements** (59 occurrences across affected files):
- `MessageQueue` → `ServiceBusClient` / `ServiceBusSender` / `ServiceBusReceiver` (or RabbitMQ equivalent)
- `Message` → `ServiceBusMessage` / `ServiceBusReceivedMessage`
- `MessageQueueAccessRights` → Cloud service permissions/roles
- `MessagePriority` → Message properties in new system
- `XmlMessageFormatter` → JSON serialization (recommended)
- `MessageQueue.Create()` / `.Exists()` → Admin operations in new system
- `MessageQueue.SetPermissions()` → IAM/RBAC in cloud service

**Actions**:
1. Identify all files using `System.Messaging` (likely in service/background processing classes)
2. Replace `using System.Messaging;` with chosen message queue library
3. Refactor message queue initialization to new API
4. Update Send operations to async patterns
5. Update Receive operations to async patterns
6. Replace XML serialization with JSON (recommended)
7. Update error handling (MessageQueueException → new exception types)
8. Update configuration (queue paths → connection strings)

**B. Legacy Configuration System (16 issues) - HIGH PRIORITY**

**Current API Pattern**:
```csharp
using System.Configuration;

// Read app settings
string setting = ConfigurationManager.AppSettings["MySetting"];

// Read connection strings
ConnectionStringSettings connStr = ConfigurationManager.ConnectionStrings["MyDatabase"];
string connectionString = connStr.ConnectionString;
```

**Replacement Pattern**:
```csharp
using Microsoft.Extensions.Configuration;

// In Program.cs/Startup.cs - configure configuration
IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

// Inject IConfiguration into controllers/services
public class MyController : Controller
{
    private readonly IConfiguration _configuration;

    public MyController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IActionResult Index()
    {
        string setting = _configuration["MySetting"];
        string connectionString = _configuration.GetConnectionString("MyDatabase");
        // ...
    }
}
```

**API Replacements** (16 occurrences):
- `ConfigurationManager.AppSettings[key]` → `IConfiguration[key]` or `IConfiguration.GetValue<T>(key)`
- `ConfigurationManager.ConnectionStrings[name]` → `IConfiguration.GetConnectionString(name)`
- `ConnectionStringSettings` → Direct string from IConfiguration
- `ConnectionStringSettingsCollection` → Configuration sections

**Actions**:
1. Create `appsettings.json` in project root:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=...;Database=...;"
     },
     "MySetting": "value",
     "Logging": {
       "LogLevel": {
         "Default": "Information"
       }
     }
   }
   ```
2. Migrate all settings from Web.config `<appSettings>` to appsettings.json
3. Migrate all connection strings from Web.config to appsettings.json
4. Replace `ConfigurationManager` usages with `IConfiguration` injection
5. Update constructor injection to include IConfiguration parameter
6. Update all configuration access code to use IConfiguration APIs

**C. ASP.NET Framework (System.Web) → ASP.NET Core (16 issues) - HIGH PRIORITY**

**Global.asax Migration**:

**Current Pattern** (Global.asax.cs):
```csharp
public class MvcApplication : System.Web.HttpApplication
{
    protected void Application_Start()
    {
        AreaRegistration.RegisterAllAreas();
        RouteConfig.RegisterRoutes(RouteTable.Routes);
        // Other initializations
    }
}
```

**Replacement Pattern** (Program.cs):
```csharp
var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

**Actions**:
1. Create `Program.cs` in project root (replaces Global.asax)
2. Migrate application initialization code from `Application_Start()` to `Program.cs`
3. Delete `Global.asax` and `Global.asax.cs`
4. Migrate route registrations (see below)

**Route Registration Migration**:

**Current Pattern** (RouteConfig.cs):
```csharp
public class RouteConfig
{
    public static void RegisterRoutes(RouteCollection routes)
    {
        routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

        routes.MapRoute(
            name: "Default",
            url: "{controller}/{action}/{id}",
            defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
        );
    }
}
```

**Replacement Pattern** (in Program.cs):
```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

**Actions**:
1. Remove RouteConfig.cs (or convert to extension method if complex routing)
2. Move route mappings to Program.cs using `MapControllerRoute`
3. Update route patterns to ASP.NET Core syntax (`.axd` routes not needed)

**File Upload API Migration**:

**Current Pattern**:
```csharp
using System.Web;

public ActionResult Upload(HttpPostedFileBase file)
{
    if (file != null && file.ContentLength > 0)
    {
        string fileName = file.FileName;
        string path = Path.Combine(Server.MapPath("~/Uploads"), fileName);
        file.SaveAs(path);
    }
}
```

**Replacement Pattern**:
```csharp
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

public class UploadController : Controller
{
    private readonly IWebHostEnvironment _environment;

    public UploadController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file != null && file.Length > 0)
        {
            string fileName = file.FileName;
            string path = Path.Combine(_environment.WebRootPath, "Uploads", fileName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
        }
    }
}
```

**API Replacements**:
- `HttpPostedFileBase` → `IFormFile`
- `file.ContentLength` → `file.Length`
- `file.SaveAs()` → `file.CopyToAsync(stream)`
- `Server.MapPath("~/...")` → `IWebHostEnvironment.WebRootPath` + path

**Actions**:
1. Replace `HttpPostedFileBase` parameters with `IFormFile`
2. Inject `IWebHostEnvironment` into controllers needing path mapping
3. Replace synchronous `SaveAs` with async `CopyToAsync`
4. Update path resolution logic

**Bundling and Minification Migration**:

**Current Pattern** (BundleConfig.cs):
```csharp
using System.Web.Optimization;

public class BundleConfig
{
    public static void RegisterBundles(BundleCollection bundles)
    {
        bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
            "~/Scripts/jquery-{version}.js"));

        bundles.Add(new StyleBundle("~/Content/css").Include(
            "~/Content/bootstrap.css",
            "~/Content/site.css"));
    }
}
```

**Replacement Options**:

**Option 1: Manual References** (Simplest):
```html
<!-- In _Layout.cshtml -->
<link rel="stylesheet" href="~/css/bootstrap.css" />
<link rel="stylesheet" href="~/css/site.css" />
<script src="~/lib/jquery/dist/jquery.js"></script>
```

**Option 2: BuildBundlerMinifier** (NuGet package):
```json
// bundleconfig.json
[
  {
    "outputFileName": "wwwroot/css/site.min.css",
    "inputFiles": [
      "wwwroot/css/bootstrap.css",
      "wwwroot/css/site.css"
    ]
  },
  {
    "outputFileName": "wwwroot/js/site.min.js",
    "inputFiles": [
      "wwwroot/lib/jquery/dist/jquery.js"
    ]
  }
]
```

**Option 3: WebOptimizer** (NuGet package for runtime bundling):
```csharp
// Program.cs
builder.Services.AddWebOptimizer(pipeline =>
{
    pipeline.AddCssBundle("/css/bundle.css", "css/bootstrap.css", "css/site.css");
    pipeline.AddJavaScriptBundle("/js/bundle.js", "lib/jquery/dist/jquery.js");
});
```

**Actions**:
1. Remove `Microsoft.AspNet.Web.Optimization` package (already done in Step 4)
2. Delete BundleConfig.cs
3. Choose replacement approach (Option 1 recommended for simplicity)
4. Update _Layout.cshtml to reference individual files or new bundles
5. Move CSS/JS files to `wwwroot` folder structure

**D. Other API Compatibility Issues**

**TimeSpan.FromSeconds** (1 source incompatible issue):
- Usually due to method overload resolution changes
- Review usage and add explicit casts if needed

**System.Web.HttpApplication** (1 source incompatible issue):
- Replaced by Program.cs pattern (covered in Global.asax migration above)

**Validation Criteria**:
- [ ] All MSMQ usages replaced with new message queue API
- [ ] All ConfigurationManager usages replaced with IConfiguration
- [ ] Program.cs created with application initialization
- [ ] Global.asax deleted
- [ ] Route registration migrated
- [ ] File upload APIs updated to IFormFile
- [ ] Bundling/minification migrated
- [ ] No remaining System.Web references
- [ ] No remaining System.Messaging references
- [ ] No remaining System.Configuration references

---

#### Step 6: Build and Compilation Fixes

**Objective**: Resolve all compilation errors and build solution successfully

**Actions**:
1. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

2. Build solution:
   ```bash
   dotnet build
   ```

3. Address compilation errors systematically:
   - **Namespace errors**: Add using statements for ASP.NET Core namespaces
   - **API not found errors**: Verify package updates completed, check breaking changes catalog
   - **Type conversion errors**: Review API signature changes
   - **Async/await errors**: Add async/await where APIs changed to async
   - **Configuration errors**: Ensure IConfiguration properly injected

4. Common compilation fixes:
   - Add `using Microsoft.AspNetCore.Mvc;` for controller base classes
   - Add `using Microsoft.AspNetCore.Http;` for HTTP context APIs
   - Add `using Microsoft.Extensions.Configuration;` for configuration
   - Add `using Microsoft.Extensions.DependencyInjection;` for DI
   - Update return types: `ActionResult` → `IActionResult`
   - Update async methods: Add `async Task<T>` return types where needed

5. Rebuild after each fix batch to verify progress

**Expected Error Categories**:
- Missing namespace references (add using statements)
- Obsolete API usage (replace with current APIs)
- Type mismatches (update types per breaking changes)
- Missing async/await (add where required)

**Validation Criteria**:
- [ ] `dotnet restore` succeeds with no errors
- [ ] `dotnet build` succeeds with 0 errors
- [ ] 0 warnings (or document acceptable warnings)
- [ ] No package restore errors
- [ ] All projects build successfully

---

#### Step 7: Testing and Validation

**Objective**: Verify application functions correctly after migration

**Testing Levels**:

**A. Unit Tests** (if test project exists):
```bash
dotnet test
```
- Execute all unit tests
- Address test failures
- Update test patterns for ASP.NET Core if needed

**B. Manual Functional Testing**:
1. Launch application:
   ```bash
   dotnet run
   ```
2. Verify core functionality:
   - [ ] Application starts without errors
   - [ ] Home page loads
   - [ ] Navigation works
   - [ ] Database connectivity works (if applicable)
   - [ ] File uploads work (if applicable)
   - [ ] Message queue operations work (MSMQ replacement)
   - [ ] Authentication works (if applicable)
   - [ ] All major user workflows function

**C. Configuration Validation**:
- [ ] App settings load correctly from appsettings.json
- [ ] Connection strings resolve properly
- [ ] Environment-specific configuration works

**D. Performance Validation**:
- [ ] Application startup time acceptable
- [ ] Page load times comparable or better
- [ ] No obvious performance regressions

**E. Security Validation**:
- [ ] No vulnerable packages (Microsoft.Data.SqlClient updated)
- [ ] HTTPS works correctly
- [ ] Authentication/authorization unchanged

**Validation Criteria**:
- [ ] All automated tests pass (if test suite exists)
- [ ] Manual testing confirms core functionality works
- [ ] No critical bugs introduced by migration
- [ ] Configuration loads correctly
- [ ] Performance acceptable
- [ ] Security maintained or improved

---

### Overall Project Validation Checklist

✅ **Project Completion Criteria**:
- [ ] SDK-style project format
- [ ] Target framework: net10.0
- [ ] All incompatible packages removed
- [ ] All packages updated to .NET 10.0 versions
- [ ] Security vulnerability resolved
- [ ] No compilation errors
- [ ] No compilation warnings (or documented acceptable warnings)
- [ ] MSMQ replaced with modern message queue
- [ ] Configuration migrated to appsettings.json
- [ ] ASP.NET Core patterns implemented
- [ ] Application builds and runs
- [ ] Core functionality validated
- [ ] Tests pass (if test suite exists)

---

## Package Update Reference

### Package Update Summary

| Category | Count | Action |
| :--- | :---: | :--- |
| ✅ Compatible (keep current) | 19 | No action required |
| ⚠️ Incompatible (remove) | 9 | Remove - functionality in framework or replaced |
| 🔄 Update Required | 26 | Update to .NET 10.0 compatible versions |
| 🔄 Replace | 2 | Replace with alternative package |
| **Total** | **45** | → **36** packages after migration |

---

### Detailed Package Matrix

#### Packages to Remove (9 packages)

| Package | Current Version | Reason for Removal | Replacement |
| :--- | :---: | :--- | :--- |
| Microsoft.AspNet.Mvc | 5.2.9 | Incompatible - Framework-specific | ASP.NET Core MVC (included in framework) |
| Microsoft.AspNet.Razor | 3.2.9 | Incompatible - Framework-specific | Razor engine (included in ASP.NET Core) |
| Microsoft.AspNet.WebPages | 3.2.9 | Incompatible - Framework-specific | ASP.NET Core Pages (included in framework) |
| Microsoft.AspNet.Web.Optimization | 1.1.3 | Incompatible - Not supported in Core | Manual references or BuildBundlerMinifier |
| Microsoft.CodeDom.Providers.DotNetCompilerPlatform | 2.0.1 | Functionality included in framework | Roslyn (included in .NET 10.0 SDK) |
| Microsoft.Web.Infrastructure | 2.0.1 | Functionality included in framework | ASP.NET Core infrastructure |
| NETStandard.Library | 2.0.3 | Implicit reference in .NET Core+ | Framework implicit reference |
| System.Buffers | 4.5.1 | Functionality included in framework | System.Buffers (in BCL) |
| System.ComponentModel.Annotations | 4.7.0 | Functionality included in framework | Annotations (in BCL) |
| System.Memory | 4.5.4 | Functionality included in framework | System.Memory (in BCL) |
| System.Numerics.Vectors | 4.5.0 | Functionality included in framework | System.Numerics (in BCL) |
| System.Threading.Tasks.Extensions | 4.5.4 | Functionality included in framework | Task extensions (in BCL) |

**Total to Remove**: 12 package references

---

#### Packages to Update (26 packages)

**Entity Framework Core Packages** (6 packages):

| Package | Current | Target | Update Reason |
| :--- | :---: | :---: | :--- |
| Microsoft.EntityFrameworkCore | 3.1.32 | 10.0.5 | Framework compatibility, new features |
| Microsoft.EntityFrameworkCore.Abstractions | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.EntityFrameworkCore.Analyzers | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.EntityFrameworkCore.Relational | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.EntityFrameworkCore.SqlServer | 3.1.32 | 10.0.5 | Framework compatibility, SQL Server provider |
| Microsoft.EntityFrameworkCore.Tools | 3.1.32 | 10.0.5 | Design-time tooling compatibility |

**Microsoft.Extensions Packages** (11 packages):

| Package | Current | Target | Update Reason |
| :--- | :---: | :---: | :--- |
| Microsoft.Extensions.Caching.Abstractions | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.Extensions.Caching.Memory | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.Extensions.Configuration | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.Extensions.Configuration.Abstractions | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.Extensions.Configuration.Binder | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.Extensions.DependencyInjection | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.Extensions.DependencyInjection.Abstractions | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.Extensions.Logging | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.Extensions.Logging.Abstractions | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.Extensions.Options | 3.1.32 | 10.0.5 | Framework compatibility |
| Microsoft.Extensions.Primitives | 3.1.32 | 10.0.5 | Framework compatibility |

**Base Class Library Packages** (5 packages):

| Package | Current | Target | Update Reason |
| :--- | :---: | :---: | :--- |
| Microsoft.Bcl.AsyncInterfaces | 1.1.1 | 10.0.5 | Framework compatibility |
| Microsoft.Bcl.HashCode | 1.1.1 | 6.0.0 | Framework compatibility |
| System.Collections.Immutable | 1.7.1 | 10.0.5 | Framework compatibility |
| System.Diagnostics.DiagnosticSource | 4.7.1 | 10.0.5 | Framework compatibility |
| System.Runtime.CompilerServices.Unsafe | 4.5.3 | 6.1.2 | Framework compatibility |

**Security Critical Package** (1 package):

| Package | Current | Target | Update Reason |
| :--- | :---: | :---: | :--- |
| 🔴 **Microsoft.Data.SqlClient** | **2.1.4** | **7.0.0** | **SECURITY VULNERABILITY - Critical update** |

**Other Packages** (1 package):

| Package | Current | Target | Update Reason |
| :--- | :---: | :---: | :--- |
| Newtonsoft.Json | 13.0.3 | 13.0.4 | Minor update, compatibility |

**Total to Update**: 26 packages

---

#### Packages to Replace (2 packages)

| Package | Current | Target | Update Reason |
| :--- | :---: | :---: | :--- |
| Antlr | 3.4.1.9004 | Antlr4: 4.6.6 | Old version incompatible, replace with Antlr4 |
| Microsoft.Identity.Client | 4.21.1 | Evaluate need / Microsoft.Identity.Web | Package deprecated, assess usage |

**Actions**:
- **Antlr**: Remove Antlr 3.x, add Antlr4 4.6.6 (if still needed for parsing)
- **Microsoft.Identity.Client**: Evaluate if still needed, consider Microsoft.Identity.Web for ASP.NET Core authentication

---

#### Compatible Packages - Keep Current Versions (7 packages)

| Package | Current Version | Status |
| :--- | :---: | :--- |
| bootstrap | 5.3.3 | ✅ Compatible |
| jQuery | 3.7.1 | ✅ Compatible |
| jQuery.Validation | 1.21.0 | ✅ Compatible |
| Microsoft.Data.SqlClient.SNI.runtime | 2.1.1 | ✅ Compatible |
| Microsoft.jQuery.Unobtrusive.Validation | 4.0.0 | ✅ Compatible |
| Modernizr | 2.6.2 | ✅ Compatible |
| WebGrease | 1.5.2 | ✅ Compatible |

**No action required** for these packages - compatible with .NET 10.0.

---

### Package Update Command Reference

**Complete Update Sequence**:

```bash
# Navigate to project directory
cd ContosoUniversity

# 1. Remove incompatible packages
dotnet remove package Microsoft.AspNet.Mvc
dotnet remove package Microsoft.AspNet.Razor
dotnet remove package Microsoft.AspNet.WebPages
dotnet remove package Microsoft.AspNet.Web.Optimization
dotnet remove package Microsoft.CodeDom.Providers.DotNetCompilerPlatform
dotnet remove package Microsoft.Web.Infrastructure
dotnet remove package NETStandard.Library
dotnet remove package System.Buffers
dotnet remove package System.ComponentModel.Annotations
dotnet remove package System.Memory
dotnet remove package System.Numerics.Vectors
dotnet remove package System.Threading.Tasks.Extensions

# 2. Update Entity Framework Core packages
dotnet add package Microsoft.EntityFrameworkCore --version 10.0.5
dotnet add package Microsoft.EntityFrameworkCore.Abstractions --version 10.0.5
dotnet add package Microsoft.EntityFrameworkCore.Analyzers --version 10.0.5
dotnet add package Microsoft.EntityFrameworkCore.Relational --version 10.0.5
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.5
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.5

# 3. Update Microsoft.Extensions packages
dotnet add package Microsoft.Extensions.Caching.Abstractions --version 10.0.5
dotnet add package Microsoft.Extensions.Caching.Memory --version 10.0.5
dotnet add package Microsoft.Extensions.Configuration --version 10.0.5
dotnet add package Microsoft.Extensions.Configuration.Abstractions --version 10.0.5
dotnet add package Microsoft.Extensions.Configuration.Binder --version 10.0.5
dotnet add package Microsoft.Extensions.DependencyInjection --version 10.0.5
dotnet add package Microsoft.Extensions.DependencyInjection.Abstractions --version 10.0.5
dotnet add package Microsoft.Extensions.Logging --version 10.0.5
dotnet add package Microsoft.Extensions.Logging.Abstractions --version 10.0.5
dotnet add package Microsoft.Extensions.Options --version 10.0.5
dotnet add package Microsoft.Extensions.Primitives --version 10.0.5

# 4. Update BCL packages
dotnet add package Microsoft.Bcl.AsyncInterfaces --version 10.0.5
dotnet add package Microsoft.Bcl.HashCode --version 6.0.0
dotnet add package System.Collections.Immutable --version 10.0.5
dotnet add package System.Diagnostics.DiagnosticSource --version 10.0.5
dotnet add package System.Runtime.CompilerServices.Unsafe --version 6.1.2

# 5. CRITICAL: Update security vulnerability
dotnet add package Microsoft.Data.SqlClient --version 7.0.0

# 6. Update other packages
dotnet add package Newtonsoft.Json --version 13.0.4

# 7. Replace Antlr (if needed)
dotnet remove package Antlr
dotnet add package Antlr4 --version 4.6.6

# 8. Evaluate Microsoft.Identity.Client
# If not needed: dotnet remove package Microsoft.Identity.Client
# If needed for ASP.NET Core auth: dotnet add package Microsoft.Identity.Web --version [latest]

# 9. Restore and verify
dotnet restore
```

---

### Package Dependency Considerations

**Entity Framework Core 10.0.5 Implications**:
- Breaking changes from 3.1 to 10.0 (multiple major versions)
- DbContext configuration may need updates
- LINQ queries may have behavior changes
- Migration tooling commands unchanged
- Review: https://learn.microsoft.com/ef/core/what-is-new/

**Microsoft.Data.SqlClient 7.0.0 Changes**:
- Connection string format unchanged
- Security improvements included
- May require connection string updates for new features
- Review connection resilience settings

**Newtonsoft.Json vs System.Text.Json**:
- Newtonsoft.Json still supported
- Consider migrating to System.Text.Json (included in framework) for performance
- Breaking changes if switching: different API, different serialization behavior
- Recommendation: Keep Newtonsoft.Json initially, evaluate System.Text.Json later

---

### Post-Update Validation

After package updates complete:

```bash
# Restore packages
dotnet restore

# Check for package conflicts
dotnet list package --vulnerable
dotnet list package --deprecated
dotnet list package --outdated

# Verify restore success
# Expected: No errors, all packages restored
```

**Validation Checklist**:
- [ ] All incompatible packages removed (12 packages)
- [ ] All target packages updated (26 packages)
- [ ] Antlr replaced with Antlr4
- [ ] Microsoft.Identity.Client evaluated
- [ ] No package conflicts
- [ ] No vulnerable packages
- [ ] No deprecated packages (except documented exceptions)
- [ ] `dotnet restore` succeeds

---

## Breaking Changes Catalog

### Overview

**Total API Issues**: 92 API compatibility issues
- **🔴 Binary Incompatible**: 63 issues (require code changes)
- **🟡 Source Incompatible**: 29 issues (require re-compilation, potential API conflicts)

---

### Breaking Changes by Category

#### 1. MSMQ & Message Queuing (59 issues - 64.1%)

**Migration Path**: Migrate to RabbitMQ, Azure Service Bus, or other modern message queues

**Technology Context**: Microsoft Message Queue (MSMQ) APIs for Windows-based message queuing are not supported in .NET Core/.NET. MSMQ is a Windows-specific technology and has no direct equivalent in cross-platform .NET.

**Affected APIs** (59 occurrences):

| API | Count | Issue Type | Migration Guidance |
| :--- | :---: | :--- | :--- |
| `T:System.Messaging.MessageQueue` | 20 | Binary Incompatible | Replace with ServiceBusClient/RabbitMQ connection |
| `T:System.Messaging.MessageQueueAccessRights` | 4 | Binary Incompatible | Use IAM/RBAC in cloud service or RabbitMQ permissions |
| `T:System.Messaging.MessageQueueErrorCode` | 3 | Binary Incompatible | Handle new exception types from replacement service |
| `T:System.Messaging.MessagePriority` | 3 | Binary Incompatible | Use message properties in new queue system |
| `T:System.Messaging.Message` | 2 | Binary Incompatible | Replace with ServiceBusMessage or RabbitMQ message types |
| `T:System.Messaging.XmlMessageFormatter` | 2 | Binary Incompatible | Use JSON serialization (recommended) |
| `M:System.Messaging.XmlMessageFormatter.#ctor(System.Type[])` | 2 | Binary Incompatible | JsonSerializer with type handling |
| `T:System.Messaging.IMessageFormatter` | 2 | Binary Incompatible | Use serialization abstraction |
| `P:System.Messaging.MessageQueue.Formatter` | 2 | Binary Incompatible | Configure serialization in new client |
| `M:System.Messaging.MessageQueue.#ctor(System.String)` | 2 | Binary Incompatible | Create ServiceBusClient/RabbitMQ channel |
| `F:System.Messaging.MessageQueueAccessRights.FullControl` | 2 | Binary Incompatible | Admin permissions in new system |
| `M:System.Messaging.MessageQueue.SetPermissions(...)` | 2 | Binary Incompatible | Use cloud IAM or RabbitMQ permissions API |
| `M:System.Messaging.MessageQueue.Create(System.String)` | 2 | Binary Incompatible | Admin API for queue creation in new system |
| `M:System.Messaging.MessageQueue.Exists(System.String)` | 2 | Binary Incompatible | Admin API for queue checking in new system |
| `F:System.Messaging.MessageQueueErrorCode.IOTimeout` | 1 | Binary Incompatible | Handle timeout exceptions from new client |
| `P:System.Messaging.MessageQueueException.MessageQueueErrorCode` | 1 | Binary Incompatible | Exception handling in new system |
| `P:System.Messaging.Message.Body` | 1 | Binary Incompatible | Message body access in new API |
| `M:System.Messaging.MessageQueue.Receive(System.TimeSpan)` | 1 | Binary Incompatible | Async receive with timeout |
| `M:System.Messaging.MessageQueue.Send(System.Object)` | 1 | Binary Incompatible | Async send in new API |
| `F:System.Messaging.MessagePriority.Normal` | 1 | Binary Incompatible | Message priority properties |
| `P:System.Messaging.Message.Priority` | 1 | Binary Incompatible | Message priority properties |
| `P:System.Messaging.Message.Label` | 1 | Binary Incompatible | Message metadata properties |
| `M:System.Messaging.Message.#ctor(System.Object)` | 1 | Binary Incompatible | Create message with body |

**Migration Example**:

**Before** (System.Messaging):
```csharp
using System.Messaging;

// Initialize
MessageQueue queue = new MessageQueue(@".\Private$\MyQueue");
queue.Formatter = new XmlMessageFormatter(new Type[] { typeof(MyMessage) });

// Send
var message = new Message(myData)
{
    Label = "ProcessOrder",
    Priority = MessagePriority.Normal
};
queue.Send(message);

// Receive
Message received = queue.Receive(TimeSpan.FromSeconds(30));
MyMessage data = (MyMessage)received.Body;
```

**After** (Azure Service Bus example):
```csharp
using Azure.Messaging.ServiceBus;
using System.Text.Json;

// Initialize
ServiceBusClient client = new ServiceBusClient(connectionString);
ServiceBusSender sender = client.CreateSender(queueName);
ServiceBusReceiver receiver = client.CreateReceiver(queueName);

// Send
var message = new ServiceBusMessage(JsonSerializer.Serialize(myData))
{
    Subject = "ProcessOrder",
    // Priority handled via message properties or queue configuration
};
await sender.SendMessageAsync(message);

// Receive
ServiceBusReceivedMessage received = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(30));
MyMessage data = JsonSerializer.Deserialize<MyMessage>(received.Body.ToString());
await receiver.CompleteMessageAsync(received);
```

**Alternative: RabbitMQ**:
```csharp
using RabbitMQ.Client;
using System.Text.Json;

// Initialize
var factory = new ConnectionFactory() { HostName = "localhost" };
using var connection = factory.CreateConnection();
using var channel = connection.CreateModel();
channel.QueueDeclare(queue: "MyQueue", durable: true, exclusive: false, autoDelete: false);

// Send
var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(myData));
var properties = channel.CreateBasicProperties();
properties.Priority = 0; // Normal priority
channel.BasicPublish(exchange: "", routingKey: "MyQueue", basicProperties: properties, body: body);

// Receive
var consumer = new EventingBasicConsumer(channel);
consumer.Received += (model, ea) =>
{
    var body = ea.Body.ToArray();
    var json = Encoding.UTF8.GetString(body);
    MyMessage data = JsonSerializer.Deserialize<MyMessage>(json);
    // Process message
};
channel.BasicConsume(queue: "MyQueue", autoAck: true, consumer: consumer);
```

**Required Decisions**:
1. Choose replacement technology (Azure Service Bus, RabbitMQ, other)
2. Update configuration (connection strings, queue names)
3. Decide serialization format (JSON recommended)
4. Plan message format compatibility if queues in production
5. Update error handling for new exception types

---

#### 2. Legacy Configuration System (16 issues - 17.4%)

**Migration Path**: Migrate to Microsoft.Extensions.Configuration with JSON/environment variables

**Technology Context**: Legacy XML-based configuration system (app.config/web.config) replaced by flexible configuration model in .NET Core. Old system was rigid and XML-based.

**Affected APIs** (16 occurrences):

| API | Count | Issue Type | Migration Guidance |
| :--- | :---: | :--- | :--- |
| `T:System.Configuration.ConfigurationManager` | 4 | Source Incompatible | Replace with IConfiguration injection |
| `P:System.Configuration.ConfigurationManager.AppSettings` | 2 | Source Incompatible | Use IConfiguration indexer or GetValue<T> |
| `P:System.Configuration.ConfigurationManager.ConnectionStrings` | 2 | Source Incompatible | Use IConfiguration.GetConnectionString() |
| `T:System.Configuration.ConnectionStringSettingsCollection` | 2 | Source Incompatible | Configuration sections |
| `T:System.Configuration.ConnectionStringSettings` | 2 | Source Incompatible | Direct string from IConfiguration |
| `P:System.Configuration.ConnectionStringSettingsCollection.Item(String)` | 2 | Source Incompatible | IConfiguration.GetConnectionString(name) |
| `P:System.Configuration.ConnectionStringSettings.ConnectionString` | 2 | Source Incompatible | Direct string value |

**Migration Example**:

**Before** (Web.config):
```xml
<configuration>
  <appSettings>
    <add key="MaxItems" value="100" />
    <add key="EnableFeature" value="true" />
  </appSettings>
  <connectionStrings>
    <add name="DefaultConnection" 
         connectionString="Server=...;Database=...;" 
         providerName="System.Data.SqlClient" />
  </connectionStrings>
</configuration>
```

```csharp
using System.Configuration;

// Old code
string maxItems = ConfigurationManager.AppSettings["MaxItems"];
string enableFeature = ConfigurationManager.AppSettings["EnableFeature"];

ConnectionStringSettings connSettings = ConfigurationManager.ConnectionStrings["DefaultConnection"];
string connectionString = connSettings.ConnectionString;
```

**After** (appsettings.json):
```json
{
  "MaxItems": 100,
  "EnableFeature": true,
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=...;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

```csharp
using Microsoft.Extensions.Configuration;

// Configure in Program.cs (done automatically with WebApplication.CreateBuilder)
var builder = WebApplication.CreateBuilder(args);
// Configuration automatically includes appsettings.json, environment variables, etc.

// Inject into controllers/services
public class MyController : Controller
{
    private readonly IConfiguration _configuration;

    public MyController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IActionResult Index()
    {
        int maxItems = _configuration.GetValue<int>("MaxItems");
        bool enableFeature = _configuration.GetValue<bool>("EnableFeature");
        string connectionString = _configuration.GetConnectionString("DefaultConnection");

        // Use values...
    }
}
```

**Required Actions**:
1. Create appsettings.json in project root
2. Migrate all `<appSettings>` entries to JSON
3. Migrate all `<connectionStrings>` to JSON
4. Replace `ConfigurationManager` calls with `IConfiguration` injection
5. Update dependency injection to include IConfiguration
6. Delete or preserve Web.config (may be needed for IIS settings)

---

#### 3. ASP.NET Framework (System.Web) (16 issues - 17.4%)

**Migration Path**: Migrate to ASP.NET Core equivalents or consider System.Web.Adapters package for compatibility

**Technology Context**: Legacy ASP.NET Framework APIs for web applications (System.Web.*) don't exist in ASP.NET Core due to architectural differences. ASP.NET Core is a complete redesign of the web framework.

**Affected APIs** (16 occurrences):

| API | Count | Issue Type | Migration Guidance |
| :--- | :---: | :--- | :--- |
| `P:System.Web.HttpPostedFileBase.ContentLength` | 4 | Source Incompatible | Use IFormFile.Length |
| `T:System.Web.HttpPostedFileBase` | 2 | Source Incompatible | Replace with IFormFile |
| `M:System.Web.HttpPostedFileBase.SaveAs(System.String)` | 2 | Source Incompatible | Use IFormFile.CopyToAsync(stream) |
| `P:System.Web.HttpPostedFileBase.FileName` | 2 | Source Incompatible | Use IFormFile.FileName |
| `T:System.Web.Routing.RouteCollection` | 2 | Binary Incompatible | Use IEndpointRouteBuilder in Program.cs |
| `T:System.Web.Routing.RouteTable` | 1 | Binary Incompatible | Configuration in Program.cs |
| `P:System.Web.Routing.RouteTable.Routes` | 1 | Binary Incompatible | MapControllerRoute in Program.cs |
| `M:System.Web.HttpApplication.#ctor` | 1 | Source Incompatible | Replace with Program.cs |
| `T:System.Web.HttpApplication` | 1 | Source Incompatible | Replace with Program.cs |

**Migration Examples**:

**A. File Upload API**:

**Before**:
```csharp
using System.Web;

public ActionResult Upload(HttpPostedFileBase file)
{
    if (file != null && file.ContentLength > 0)
    {
        string fileName = file.FileName;
        string path = Path.Combine(Server.MapPath("~/Uploads"), fileName);
        file.SaveAs(path);
    }
    return RedirectToAction("Index");
}
```

**After**:
```csharp
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

public class UploadController : Controller
{
    private readonly IWebHostEnvironment _environment;

    public UploadController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file != null && file.Length > 0)
        {
            string fileName = file.FileName;
            string path = Path.Combine(_environment.WebRootPath, "Uploads", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
        }
        return RedirectToAction("Index");
    }
}
```

**B. Route Registration**:

**Before** (Global.asax.cs + RouteConfig.cs):
```csharp
// Global.asax.cs
public class MvcApplication : System.Web.HttpApplication
{
    protected void Application_Start()
    {
        RouteConfig.RegisterRoutes(RouteTable.Routes);
    }
}

// RouteConfig.cs
public class RouteConfig
{
    public static void RegisterRoutes(RouteCollection routes)
    {
        routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

        routes.MapRoute(
            name: "Default",
            url: "{controller}/{action}/{id}",
            defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
        );
    }
}
```

**After** (Program.cs):
```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

**Required Actions**:
1. Create Program.cs to replace Global.asax
2. Migrate route registrations to Program.cs
3. Replace HttpPostedFileBase with IFormFile
4. Inject IWebHostEnvironment for path resolution
5. Update file handling to async patterns
6. Delete Global.asax, Global.asax.cs, RouteConfig.cs

---

#### 4. Other Breaking Changes

**TimeSpan API** (1 issue):

| API | Issue Type | Migration Guidance |
| :--- | :--- | :--- |
| `M:System.TimeSpan.FromSeconds(System.Double)` | Source Incompatible | Usually method overload resolution - add explicit cast if needed |

**Context**: Rarely an actual breaking change, usually overload resolution differences in specific contexts.

**Migration**: Review usage, add explicit type casts if compiler errors occur.

---

### Breaking Changes Summary by Impact

#### High Impact (require architectural changes):
1. **MSMQ Replacement** (59 issues) - Technology replacement decision required
2. **ASP.NET Core Migration** (16 issues) - Complete web stack redesign
3. **Configuration Migration** (16 issues) - Different configuration paradigm

#### Medium Impact (straightforward API replacements):
1. **File Upload APIs** - Replace HttpPostedFileBase with IFormFile
2. **Route Registration** - Move to Program.cs
3. **Minor API Changes** - TimeSpan overload resolution

---

### Migration Priority Order

**Phase 1: Infrastructure Changes** (high impact, foundational):
1. SDK-style conversion
2. Framework update to net10.0
3. Package updates

**Phase 2: Architectural Replacements** (high complexity):
1. MSMQ → Modern message queue (requires decision)
2. Configuration system migration (Web.config → appsettings.json)

**Phase 3: Web Framework Migration** (moderate complexity):
1. Global.asax → Program.cs
2. Route registration migration
3. File upload API updates

**Phase 4: API Compatibility Fixes** (low complexity):
1. Minor API adjustments
2. Namespace updates
3. Async pattern adoption

---

### Validation Strategy

**Per Category Validation**:
- **MSMQ**: Test message send/receive operations with new queue system
- **Configuration**: Verify all settings load correctly from appsettings.json
- **ASP.NET Core**: Test routing, file uploads, application startup
- **Other APIs**: Build and fix compiler errors

**Comprehensive Validation**:
- Solution builds with 0 errors
- All tests pass
- Application starts and runs
- Core functionality works end-to-end

---

## Risk Management

### High-Risk Changes

| Project | Risk Level | Description | Mitigation |
| :--- | :---: | :--- | :--- |
| ContosoUniversity.csproj | 🔴 High | Major framework transition (.NET Framework 4.8 → .NET 10.0) | Comprehensive testing, phased validation, detailed plan |
| ContosoUniversity.csproj | 🔴 High | ASP.NET Framework → ASP.NET Core migration (complete web stack replacement) | Systematic component-by-component migration, reference documentation |
| ContosoUniversity.csproj | 🔴 High | MSMQ replacement (59 API issues) - architectural change | Document decision before coding, choose replacement (Azure Service Bus/RabbitMQ/other) |
| ContosoUniversity.csproj | 🟡 Medium | SDK-style conversion (project file restructure) | Use automated conversion tool, validate references |
| ContosoUniversity.csproj | 🟡 Medium | Configuration migration (web.config → appsettings.json) | Map settings systematically, test configuration loading |
| ContosoUniversity.csproj | 🔴 High | 92 API compatibility issues (63 binary, 29 source incompatible) | Use breaking changes catalog, test each replacement |

### Security Vulnerabilities

| Package | Current Version | CVE/Issue | Target Version | Priority | Remediation |
| :--- | :---: | :--- | :---: | :---: | :--- |
| Microsoft.Data.SqlClient | 2.1.4 | Security vulnerability | 7.0.0 | 🔴 Critical | Update to 7.0.0 in Phase 2 (Package Updates) |

**Security Impact**: Known vulnerability in SQL client library - must be addressed during migration.

### All-At-Once Strategy Risk Factors

**Strategy-Specific Risks**:
1. **Atomic Operation**: All components change simultaneously
   - **Impact**: Higher complexity, larger testing surface
   - **Mitigation**: Phase-by-phase validation within atomic operation, comprehensive checklist

2. **No Intermediate Deployment**: Cannot deploy partial progress
   - **Impact**: Longer time until production benefits realized
   - **Mitigation**: Acceptable for single-project solution, efficient execution timeline

3. **Complete Rollback Required**: Cannot selectively revert changes
   - **Impact**: All-or-nothing rollback if issues discovered
   - **Mitigation**: Git branch provides instant rollback, thorough pre-commit testing

### Contingency Plans

**If MSMQ Replacement Blocks Migration**:
- **Option 1**: Use experimental MSMQ shim libraries (not recommended for production)
- **Option 2**: Refactor message queue logic to abstraction layer, implement stub for migration
- **Option 3**: Defer MSMQ-dependent features, migrate core application first
- **Recommendation**: Make architectural decision before starting migration

**If ASP.NET Core Migration Complexity Exceeds Estimates**:
- **Option 1**: Use System.Web.Adapters package for temporary compatibility bridge
- **Option 2**: Focus on core functionality, defer advanced features
- **Option 3**: Consult ASP.NET Core migration documentation and community resources
- **Recommendation**: Budget additional time for web stack learning curve

**If Breaking Changes Create Cascading Failures**:
- **Option 1**: Address breaking changes iteratively using compiler errors as guide
- **Option 2**: Use compatibility analyzers to identify issues before compilation
- **Option 3**: Reference .NET migration guides for specific API replacements
- **Recommendation**: Follow breaking changes catalog systematically

**If Performance Degrades**:
- **Option 1**: Profile application to identify bottlenecks
- **Option 2**: Review ASP.NET Core performance best practices
- **Option 3**: Optimize after functional migration complete
- **Recommendation**: Expect performance improvements, but validate with testing

### Rollback Plan

**Git-Based Rollback**:
1. All migration work on dedicated branch: `upgrade-to-NET10`
2. Original state preserved on `main` branch
3. Instant rollback: `git checkout main`
4. No production impact until merge approved

**Decision Gates**:
- ✅ **Gate 1**: SDK conversion successful, project loads in Visual Studio
- ✅ **Gate 2**: All packages restored, no dependency conflicts
- ✅ **Gate 3**: Solution builds with zero errors
- ✅ **Gate 4**: All tests pass (if test suite exists)
- ✅ **Gate 5**: Manual functional validation successful

**Abort Criteria**:
- Blocker issues with no known workaround
- Security vulnerabilities introduced by migration
- Unacceptable performance degradation
- Critical functionality lost with no replacement path

---

## Testing & Validation Strategy

### Multi-Level Testing Approach

Testing follows an incremental validation approach at each migration phase, with comprehensive validation at the end.

---

### Phase-by-Phase Testing

#### Phase 0: Prerequisites Testing
**Validation Timing**: After SDK installation and MSMQ decision

**Tests**:
- [ ] Verify .NET 10.0 SDK available: `dotnet --list-sdks`
- [ ] Check global.json compatibility (if exists)
- [ ] Document MSMQ replacement decision

**Success Criteria**:
- SDK version 10.0.x present
- No conflicting SDK constraints
- Architectural decision documented

---

#### Phase 1: SDK Conversion Testing
**Validation Timing**: After project file converted to SDK-style

**Tests**:
- [ ] Project loads in Visual Studio
- [ ] Solution Explorer shows all files correctly
- [ ] No missing file references
- [ ] Build attempted (errors expected - verify project structure only)

**Success Criteria**:
- Project file is valid SDK-style format
- Visual Studio recognizes project
- All files visible and accessible

---

#### Phase 2: Package Update Testing
**Validation Timing**: After all package updates applied

**Tests**:
```bash
# Restore packages
dotnet restore

# Check for issues
dotnet list package --vulnerable
dotnet list package --deprecated
dotnet list package --outdated
```

**Validation Checks**:
- [ ] `dotnet restore` succeeds with no errors
- [ ] No package dependency conflicts
- [ ] No vulnerable packages remain
- [ ] Security vulnerability (Microsoft.Data.SqlClient) resolved
- [ ] All packages compatible with net10.0

**Success Criteria**:
- All packages restored successfully
- No conflicts, vulnerabilities, or incompatibilities
- Package graph valid

---

#### Phase 3: Code Migration Testing
**Validation Timing**: After each major code migration category

**A. MSMQ Replacement Smoke Tests**:
- [ ] Message queue client initializes
- [ ] Connection established to new queue service
- [ ] Send operation succeeds
- [ ] Receive operation succeeds
- [ ] Serialization/deserialization works
- [ ] Error handling functions

**B. Configuration Migration Smoke Tests**:
- [ ] appsettings.json loads correctly
- [ ] All settings accessible via IConfiguration
- [ ] Connection strings resolve properly
- [ ] Environment-specific configuration works (if applicable)

**C. ASP.NET Core Migration Smoke Tests**:
- [ ] Application starts (Program.cs executes)
- [ ] Routing configured correctly
- [ ] Controllers resolve
- [ ] Static files serve
- [ ] File upload functionality works

**Success Criteria**:
- Each migration category validated independently
- No regressions in migrated functionality
- Core patterns working

---

#### Phase 4: Build Testing
**Validation Timing**: After all compilation errors fixed

**Tests**:
```bash
# Clean build
dotnet clean
dotnet build

# Check warnings
dotnet build --no-incremental
```

**Validation Checks**:
- [ ] Solution builds with 0 errors
- [ ] Warnings reviewed (0 warnings ideal, document acceptable warnings)
- [ ] All projects build successfully
- [ ] Output assemblies generated

**Success Criteria**:
- Clean build succeeds
- No compilation errors
- Minimal or no warnings

---

#### Phase 5: Comprehensive Testing
**Validation Timing**: After successful build

**Test Levels**:

**A. Unit Tests** (if test project exists):
```bash
dotnet test --verbosity normal
```
- [ ] All unit tests discovered
- [ ] All unit tests pass
- [ ] No test failures or errors
- [ ] Test coverage maintained or improved

**Expected**: If project has tests, run `dotnet test`. Address any failures.

---

**B. Integration Tests** (if applicable):
- [ ] Database connectivity works
- [ ] Entity Framework migrations run
- [ ] Message queue operations work end-to-end
- [ ] Configuration loads correctly
- [ ] External service integrations work

---

**C. Manual Functional Testing**:

**Application Startup**:
```bash
dotnet run --project ContosoUniversity
```
- [ ] Application starts without errors
- [ ] No exceptions during startup
- [ ] Startup time acceptable

**Core Functionality Tests**:
1. **Navigation & UI**:
   - [ ] Home page loads
   - [ ] Navigation menu works
   - [ ] All main pages accessible
   - [ ] Static files serve (CSS, JS, images)

2. **Database Operations**:
   - [ ] Database connection succeeds
   - [ ] CRUD operations work (Create, Read, Update, Delete)
   - [ ] Entity Framework queries execute
   - [ ] Transactions work correctly

3. **File Upload** (if applicable):
   - [ ] File selection works
   - [ ] Upload succeeds
   - [ ] Files saved to correct location
   - [ ] File download/retrieval works

4. **Message Queue Operations** (MSMQ replacement):
   - [ ] Message send succeeds
   - [ ] Message receive succeeds
   - [ ] Message processing correct
   - [ ] Error handling works

5. **Configuration**:
   - [ ] App settings load correctly
   - [ ] Connection strings resolve
   - [ ] Environment-specific config works

6. **Authentication/Authorization** (if applicable):
   - [ ] Login works
   - [ ] Logout works
   - [ ] Authorization rules enforced
   - [ ] Session management correct

**User Workflows**:
- [ ] Test all major user scenarios end-to-end
- [ ] Verify business logic unchanged
- [ ] Confirm expected behavior maintained

---

**D. Performance Validation**:
- [ ] Application startup time: ≤ previous or better
- [ ] Page load times: comparable or better
- [ ] Database query performance: comparable or better
- [ ] Memory usage: acceptable
- [ ] No obvious performance regressions

**Baseline Comparison**: Compare against .NET Framework 4.8 baseline if metrics available.

---

**E. Security Validation**:
- [ ] No vulnerable packages: `dotnet list package --vulnerable`
- [ ] HTTPS works correctly
- [ ] Authentication/authorization unchanged
- [ ] Security vulnerability (Microsoft.Data.SqlClient) resolved
- [ ] No new security warnings

---

### Smoke Tests (Quick Validation After Each Phase)

**Purpose**: Quick validation that phase completed successfully before proceeding.

**After SDK Conversion**:
```bash
dotnet build
# Expected: May have errors, but project structure valid
```

**After Package Updates**:
```bash
dotnet restore
# Expected: No restore errors
```

**After Code Migration**:
```bash
dotnet build
# Expected: May still have minor errors, but most APIs resolved
```

**After Build Fixes**:
```bash
dotnet build
# Expected: 0 errors
```

**After Testing**:
```bash
dotnet run
# Expected: Application starts and runs
```

---

### Comprehensive Validation Checklist

**Before Declaring Migration Complete**:

**Technical Validation**:
- [ ] Solution builds with 0 errors
- [ ] Solution builds with 0 warnings (or documented acceptable warnings)
- [ ] All unit tests pass (if tests exist)
- [ ] All integration tests pass (if tests exist)
- [ ] Application starts without errors
- [ ] No package vulnerabilities
- [ ] No deprecated packages (or documented exceptions)

**Functional Validation**:
- [ ] All major user workflows function correctly
- [ ] Database operations work
- [ ] File uploads work (if applicable)
- [ ] Message queue operations work (MSMQ replacement)
- [ ] Configuration loads correctly
- [ ] Authentication/authorization works (if applicable)

**Performance Validation**:
- [ ] Startup time acceptable
- [ ] Page load times acceptable
- [ ] No obvious performance regressions
- [ ] Resource usage acceptable

**Code Quality Validation**:
- [ ] Code compiles cleanly
- [ ] No code quality regressions
- [ ] Maintainability preserved or improved
- [ ] Documentation updated (if needed)

**Security Validation**:
- [ ] Security vulnerability resolved
- [ ] No new security issues introduced
- [ ] Security best practices followed

---

### Test Failure Response

**If Tests Fail**:

1. **Categorize Failure**:
   - Compilation error → Review breaking changes catalog
   - Runtime error → Debug with stack trace
   - Functional regression → Compare with .NET Framework behavior
   - Performance issue → Profile and optimize

2. **Address Systematically**:
   - Fix highest-priority issues first (security, critical functionality)
   - Use breaking changes catalog as reference
   - Consult migration documentation for specific APIs
   - Test fix in isolation before re-running full suite

3. **Re-validate**:
   - Re-run tests after fixes
   - Verify no new issues introduced
   - Document changes made

**Escalation Path**:
- If blocked on unknown issue: Consult .NET migration guides, Stack Overflow, GitHub issues
- If MSMQ replacement issues: Review chosen technology documentation
- If ASP.NET Core issues: Consult ASP.NET Core migration documentation

---

### Success Criteria

**Migration is Complete When**:
✅ All technical validation passes
✅ All functional validation passes  
✅ Performance acceptable
✅ Security validated
✅ Tests pass
✅ Application runs correctly
✅ No critical issues remain

---

## Complexity & Effort Assessment

### Per-Project Complexity

| Project | Complexity | LOC | Files | Packages | API Issues | Risk Factors |
| :--- | :---: | :---: | :---: | :---: | :---: | :--- |
| ContosoUniversity.csproj | 🔴 High | 3,392 | 56 | 45 → 36 | 92 | Framework transition, MSMQ, ASP.NET Core migration, SDK conversion |

**Complexity Rating Factors**:
- **High Complexity**: Major framework transition, architectural changes, web stack replacement
- **Contributing Factors**:
  - Cross-architectural boundary (.NET Framework → .NET Core)
  - 59 MSMQ API issues requiring replacement technology
  - 16 System.Web API issues requiring ASP.NET Core equivalents
  - 16 configuration system issues requiring migration pattern
  - SDK-style conversion required
  - Security vulnerability requiring immediate attention

### Phase Complexity Assessment

| Phase | Complexity | Key Challenges | Validation Criteria |
| :--- | :---: | :--- | :--- |
| Phase 0: Prerequisites | Low | SDK installation, environment verification | .NET 10.0 SDK available, global.json compatible (if present) |
| Phase 1: SDK Conversion | Medium | Project file restructure, reference preservation | Project loads in Visual Studio, builds (may have errors) |
| Phase 2: Package Updates | Medium-High | 26 package updates, 9 removals, security fix | Packages restore successfully, no conflicts |
| Phase 3: Code Migration | 🔴 High | 92 API issues, MSMQ replacement, ASP.NET Core migration | Code compiles, API calls replaced |
| Phase 4: Build Fixes | Medium-High | Compilation errors, breaking changes | Solution builds with 0 errors, 0 warnings |
| Phase 5: Testing | Medium | Functional validation, behavior verification | Tests pass, application functions correctly |

**Critical Path Phases**: Phase 3 (Code Migration) represents highest complexity due to architectural changes.

### Resource Requirements

**Required Skills**:
- ✅ **Essential**: .NET Core/ASP.NET Core expertise, C# proficiency
- ✅ **Essential**: Understanding of ASP.NET MVC → ASP.NET Core migration patterns
- ✅ **Important**: Message queue architecture (for MSMQ replacement decision)
- ✅ **Important**: Configuration management (.NET Core configuration system)
- ⚠️ **Helpful**: Entity Framework Core knowledge
- ⚠️ **Helpful**: ASP.NET Core middleware and dependency injection

**Team Capacity**:
- **Developers Required**: 1 developer (single project, sequential execution)
- **Parallel Work**: Not applicable (linear dependency chain)
- **Architectural Decisions**: Requires 1 technical lead for MSMQ replacement decision

**Knowledge Gaps to Address**:
- ASP.NET Core fundamentals (if team familiar only with ASP.NET Framework)
- .NET Core configuration system (appsettings.json, IConfiguration)
- ASP.NET Core routing, middleware pipeline, dependency injection
- Modern message queue options (if replacing MSMQ)

### Dependency Ordering Impact

**Sequential Execution Required**: All phases must execute in order due to strict dependencies.

**Phase Dependencies**:
```
Phase 0 (Prerequisites)
    ↓
Phase 1 (SDK Conversion) ← Blocks all other work
    ↓
Phase 2 (Package Updates) ← Depends on target framework set
    ↓
Phase 3 (Code Migration) ← Depends on updated packages
    ↓
Phase 4 (Build Fixes) ← Depends on migrated code
    ↓
Phase 5 (Testing) ← Depends on successful build
```

**No Parallelization Opportunities**: Single project, linear dependency chain.

### Relative Complexity Ratings

**Scale**: Low (simple changes) → Medium (moderate refactoring) → High (architectural changes)

- **SDK Conversion**: Medium - Automated tool available, but requires validation
- **Package Updates**: Medium-High - Many packages, security concern, framework references change
- **MSMQ Migration**: 🔴 High - Architectural replacement, 59 API usages, requires technology decision
- **ASP.NET Core Migration**: 🔴 High - Complete web stack replacement, new patterns
- **Configuration Migration**: Medium - Systematic mapping, different file format
- **API Compatibility Fixes**: Medium-High - 92 issues, but mostly straightforward replacements

**Overall Assessment**: High complexity due to architectural changes despite single project scope.

---

## Source Control Strategy

### Branching Strategy

**Branch Structure**:
- **Source Branch**: `main` (original .NET Framework 4.8 code)
- **Upgrade Branch**: `upgrade-to-NET10` (migration work)
- **Branch Type**: Feature branch for entire migration

**Rationale**:
- Single feature branch for all migration work (All-At-Once strategy)
- Enables atomic merge of complete migration
- Provides instant rollback capability
- Preserves original code until migration validated

---

### Commit Strategy

**Approach**: **Phase-Based Commits** (single commit per phase)

**Recommended Commit Sequence**:

1. **Initial Commit**: Branch creation and baseline
   ```bash
   git checkout -b upgrade-to-NET10
   git commit --allow-empty -m "chore: initialize .NET 10.0 upgrade branch"
   ```

2. **Phase 0 Commit**: Prerequisites documentation
   ```bash
   git add .
   git commit -m "docs: document MSMQ replacement decision and prerequisites"
   ```

3. **Phase 1 Commit**: SDK conversion
   ```bash
   git add ContosoUniversity.csproj ContosoUniversity.sln
   git commit -m "refactor: convert project to SDK-style format for .NET 10.0"
   ```

4. **Phase 2 Commit**: Package updates
   ```bash
   git add ContosoUniversity.csproj
   git commit -m "deps: update packages for .NET 10.0 compatibility and security fix"
   ```

5. **Phase 3 Commit**: Code migrations (may split if large)
   ```bash
   git add .
   git commit -m "refactor: migrate MSMQ to [chosen technology]"

   git add .
   git commit -m "refactor: migrate configuration to appsettings.json"

   git add .
   git commit -m "refactor: migrate to ASP.NET Core web stack"
   ```

6. **Phase 4 Commit**: Build fixes
   ```bash
   git add .
   git commit -m "fix: resolve compilation errors from .NET 10.0 migration"
   ```

7. **Phase 5 Commit**: Test updates (if needed)
   ```bash
   git add .
   git commit -m "test: update tests for .NET 10.0 compatibility"
   ```

**Alternative: Single Atomic Commit** (if preferred):
```bash
# After all phases complete
git add .
git commit -m "feat: migrate ContosoUniversity from .NET Framework 4.8 to .NET 10.0

- Convert project to SDK-style format
- Update target framework to net10.0
- Update 26 packages, remove 12 incompatible packages
- Fix security vulnerability in Microsoft.Data.SqlClient
- Replace MSMQ with [chosen technology]
- Migrate configuration from Web.config to appsettings.json
- Migrate from ASP.NET Framework to ASP.NET Core
- Resolve 92 API compatibility issues
- Update file upload APIs to IFormFile
- Migrate Global.asax to Program.cs
- Update bundling/minification approach"
```

**Commit Message Format**:
```
<type>: <short summary>

<optional detailed description>

<optional breaking changes>
```

**Types**: `feat`, `fix`, `refactor`, `docs`, `test`, `chore`, `deps`

---

### Review and Merge Process

**Pre-Merge Checklist**:
- [ ] All phases complete
- [ ] Solution builds with 0 errors
- [ ] All tests pass
- [ ] Manual validation successful
- [ ] No security vulnerabilities
- [ ] Code reviewed (if team process requires)
- [ ] Documentation updated
- [ ] Breaking changes documented

**Pull Request Template**:
```markdown
## .NET Framework 4.8 → .NET 10.0 Migration

### Summary
Migrate ContosoUniversity from .NET Framework 4.8 to .NET 10.0.

### Changes
- ✅ SDK-style project format
- ✅ Target framework: net10.0
- ✅ 26 packages updated, 12 removed, 1 security fix
- ✅ MSMQ replaced with [technology]
- ✅ Configuration migrated to appsettings.json
- ✅ ASP.NET Core migration complete
- ✅ 92 API issues resolved

### Testing
- [x] Solution builds
- [x] Tests pass
- [x] Manual validation complete
- [x] Security validated

### Breaking Changes
- MSMQ replaced with [technology] - requires [configuration changes]
- Configuration now in appsettings.json instead of Web.config
- ASP.NET Core patterns - middleware, DI, routing changes

### Deployment Notes
- Requires .NET 10.0 runtime on server
- Update appsettings.json with production values
- Configure [message queue] connection strings
- Update IIS hosting model if applicable
```

**Merge Criteria**:
- All checklist items complete
- At least one code review approval (if required by team)
- CI/CD pipeline passes (if exists)
- Stakeholder sign-off obtained

---

### Rollback Plan

**Git-Based Rollback**:

**Instant Rollback** (if migration not yet merged):
```bash
# Switch back to main branch
git checkout main

# Original .NET Framework 4.8 code immediately available
```

**Post-Merge Rollback** (if migration merged but issues discovered):
```bash
# Revert merge commit
git revert -m 1 <merge-commit-hash>

# Or reset to before merge (if not pushed to remote)
git reset --hard <commit-before-merge>
```

**Branch Preservation**:
- Keep `upgrade-to-NET10` branch after merge for reference
- Tag merge point: `git tag v2.0-net10.0`
- Document rollback procedure in deployment guide

---

### Source Control Best Practices

**During Migration**:
1. **Commit Frequently**: Commit after each phase completion
2. **Descriptive Messages**: Clear commit messages explain what and why
3. **Atomic Commits**: Each commit represents a logical unit of work
4. **No Merge Conflicts**: Single developer on feature branch reduces conflicts
5. **Branch Backup**: Push `upgrade-to-NET10` to remote regularly

**Before Merge**:
1. **Rebase on Main**: Ensure branch up-to-date with latest main (if main changed)
2. **Squash if Needed**: Consider squashing commits for cleaner history (optional)
3. **Final Review**: Review all changes one final time
4. **Tag Pre-Merge**: Tag main branch before merge for easy rollback

**After Merge**:
1. **Tag Release**: Tag merged commit with version number
2. **Delete Local Branch**: Clean up local feature branch (preserve remote)
3. **Document**: Update changelog, release notes, deployment guide
4. **Deploy**: Follow deployment procedure to production

---

### Integration with All-At-Once Strategy

**Strategy Alignment**:
- **Single Feature Branch**: All work on one branch (All-At-Once)
- **Atomic Merge**: Entire migration merged as cohesive unit
- **No Partial Deployments**: Cannot deploy until complete
- **Full Rollback**: Can only rollback entire migration

**Commit Strategy Supports**:
- **Phase Tracking**: Each phase has commit for progress tracking
- **Bisect Support**: Can use `git bisect` if issues found
- **Review Efficiency**: Reviewers can review per-phase commits
- **Rollback Granularity**: Can rollback to specific phase if needed during development

**All changes committed as single feature branch unit, merged atomically upon completion.**

---

## Success Criteria

### Technical Criteria

**All technical requirements must be met for migration to be considered successful.**

#### Project Structure
- [ ] ContosoUniversity.csproj converted to SDK-style format
- [ ] Target framework set to `net10.0`
- [ ] Project loads correctly in Visual Studio
- [ ] Solution structure intact (all files preserved)

#### Package Management
- [ ] All incompatible packages removed (12 packages)
- [ ] All packages updated to .NET 10.0 compatible versions (26 packages)
- [ ] Security vulnerability resolved (Microsoft.Data.SqlClient 2.1.4 → 7.0.0)
- [ ] No package dependency conflicts
- [ ] No vulnerable packages remain
- [ ] No deprecated packages (or documented exceptions)
- [ ] `dotnet restore` succeeds

#### Build Success
- [ ] Solution builds with 0 errors
- [ ] Solution builds with 0 warnings (or documented acceptable warnings)
- [ ] All projects build successfully
- [ ] Output assemblies generated correctly
- [ ] `dotnet build` succeeds consistently

#### API Compatibility
- [ ] All 92 API compatibility issues resolved:
  - [ ] 59 MSMQ issues resolved (replaced with modern message queue)
  - [ ] 16 configuration issues resolved (migrated to appsettings.json)
  - [ ] 16 System.Web issues resolved (migrated to ASP.NET Core)
  - [ ] 1 minor API issue resolved (TimeSpan)
- [ ] No remaining `System.Messaging` references
- [ ] No remaining `System.Configuration.ConfigurationManager` usage
- [ ] No remaining `System.Web` references (except documented compatibility)

#### Code Migration
- [ ] MSMQ replaced with chosen message queue technology
- [ ] Message queue operations work correctly (send/receive)
- [ ] Configuration migrated to appsettings.json
- [ ] All app settings accessible via IConfiguration
- [ ] Connection strings load correctly
- [ ] Global.asax replaced with Program.cs
- [ ] Route registration migrated to ASP.NET Core
- [ ] File upload APIs updated to IFormFile
- [ ] Bundling/minification approach implemented

#### Testing
- [ ] All unit tests pass (if test suite exists)
- [ ] All integration tests pass (if test suite exists)
- [ ] No test failures
- [ ] Test coverage maintained or improved

---

### Quality Criteria

**Code quality and maintainability standards must be preserved.**

#### Code Quality
- [ ] No code quality regressions
- [ ] Code compiles cleanly
- [ ] No compiler warnings (or documented acceptable warnings)
- [ ] Code follows .NET coding standards
- [ ] No technical debt introduced

#### Test Coverage
- [ ] Existing test coverage maintained
- [ ] New tests added for new patterns (if applicable)
- [ ] All critical paths tested
- [ ] Edge cases covered

#### Documentation
- [ ] Code comments updated where needed
- [ ] README updated with .NET 10.0 requirements
- [ ] Deployment guide updated
- [ ] Breaking changes documented
- [ ] MSMQ replacement documented
- [ ] Configuration changes documented

---

### Process Criteria

**All-At-Once strategy requirements must be fulfilled.**

#### Strategy Adherence
- [ ] All phases completed in sequence
- [ ] No skipped steps
- [ ] All migration steps followed per plan
- [ ] Phase validation performed at each checkpoint
- [ ] Decision gates passed

#### Source Control
- [ ] All changes on `upgrade-to-NET10` branch
- [ ] Appropriate commits made per phase
- [ ] Commit messages clear and descriptive
- [ ] No uncommitted changes
- [ ] Branch ready for merge review

#### All-At-Once Strategy Principles
- [ ] Single atomic operation (all projects migrated together)
- [ ] Coordinated changes across all components
- [ ] No intermediate partial deployments
- [ ] Complete migration validated before merge

---

### Functional Criteria

**Application must function correctly in all aspects.**

#### Application Startup
- [ ] Application starts without errors
- [ ] No exceptions during startup
- [ ] Startup time acceptable (comparable to or better than .NET Framework baseline)
- [ ] All services initialize correctly

#### Core Functionality
- [ ] Home page loads
- [ ] All pages/routes accessible
- [ ] Navigation works correctly
- [ ] Static files serve (CSS, JS, images)
- [ ] Forms work correctly
- [ ] All CRUD operations function

#### Database Operations
- [ ] Database connection succeeds
- [ ] Entity Framework queries execute
- [ ] CRUD operations work (Create, Read, Update, Delete)
- [ ] Transactions work correctly
- [ ] Data integrity maintained
- [ ] Migrations run successfully (if applicable)

#### Message Queue Operations (MSMQ Replacement)
- [ ] Message queue client initializes
- [ ] Connection established
- [ ] Send operations work
- [ ] Receive operations work
- [ ] Message serialization/deserialization works
- [ ] Error handling functions
- [ ] Performance acceptable

#### Configuration Management
- [ ] appsettings.json loads correctly
- [ ] All settings accessible
- [ ] Connection strings resolve
- [ ] Environment-specific configuration works
- [ ] Configuration validation works

#### File Operations (if applicable)
- [ ] File upload works
- [ ] Files saved to correct location
- [ ] File download/retrieval works
- [ ] File permissions correct

#### Authentication/Authorization (if applicable)
- [ ] Login works
- [ ] Logout works
- [ ] User roles enforced
- [ ] Authorization rules correct
- [ ] Session management works

#### User Workflows
- [ ] All major user scenarios tested end-to-end
- [ ] Business logic unchanged
- [ ] Expected behavior maintained
- [ ] No functional regressions

---

### Performance Criteria

**Performance must be acceptable or improved.**

#### Performance Metrics
- [ ] Application startup time: ≤ .NET Framework baseline or better
- [ ] Page load times: comparable or better
- [ ] Database query performance: comparable or better
- [ ] Message queue operations: acceptable latency
- [ ] Memory usage: acceptable
- [ ] CPU usage: acceptable
- [ ] No obvious performance regressions

#### Benchmarking (if baseline available)
- [ ] Key operations benchmarked against .NET Framework 4.8
- [ ] Performance maintained or improved
- [ ] No critical performance degradations

---

### Security Criteria

**Security must be maintained or improved.**

#### Security Validation
- [ ] Microsoft.Data.SqlClient security vulnerability resolved (2.1.4 → 7.0.0)
- [ ] No vulnerable packages: `dotnet list package --vulnerable` returns none
- [ ] No new security warnings
- [ ] HTTPS works correctly
- [ ] Authentication/authorization unchanged or improved
- [ ] No security regressions

#### Security Best Practices
- [ ] Secure configuration management (no secrets in appsettings.json)
- [ ] Connection strings secured
- [ ] Message queue credentials secured
- [ ] Security headers configured (if applicable)
- [ ] Input validation maintained

---

### Deployment Criteria

**Application must be deployable to target environment.**

#### Deployment Readiness
- [ ] .NET 10.0 runtime requirements documented
- [ ] Deployment guide updated
- [ ] Configuration migration guide created
- [ ] Rollback procedure documented
- [ ] Infrastructure requirements documented (message queue, etc.)

#### Production Considerations
- [ ] Production configuration values identified
- [ ] Message queue service configured (or plan documented)
- [ ] Database migration plan ready (if schema changes)
- [ ] Monitoring and logging configured
- [ ] Error handling appropriate for production

---

### Stakeholder Sign-Off

**Key stakeholders must approve migration.**

#### Approvals Required
- [ ] Development team: Technical validation complete
- [ ] QA team: Testing complete (if separate QA process)
- [ ] Product owner: Functional validation complete
- [ ] Technical lead: Architecture decisions approved (MSMQ replacement, etc.)
- [ ] Operations: Deployment readiness confirmed

---

### Definition of Done

**Migration is COMPLETE when**:

✅ **All Technical Criteria Met**
- SDK-style, net10.0, all packages updated, builds clean, APIs resolved

✅ **All Quality Criteria Met**
- Code quality maintained, tests pass, documentation updated

✅ **All Process Criteria Met**
- Strategy followed, source control ready, phases complete

✅ **All Functional Criteria Met**
- Application starts, core functionality works, no regressions

✅ **All Performance Criteria Met**
- Performance acceptable, no critical degradations

✅ **All Security Criteria Met**
- Vulnerabilities resolved, security maintained

✅ **Deployment Ready**
- Deployment guide ready, infrastructure prepared

✅ **Stakeholder Approval**
- All required approvals obtained

---

### Post-Migration Success

**After deployment, success is confirmed by**:
- [ ] Application running in production on .NET 10.0
- [ ] No critical issues in first 24 hours
- [ ] Monitoring shows expected behavior
- [ ] User acceptance confirmed
- [ ] Performance meets expectations

**Long-term success markers**:
- Improved performance and scalability
- Better maintainability with modern .NET
- Access to latest .NET features
- Supported platform with regular updates
- Foundation for future enhancements
