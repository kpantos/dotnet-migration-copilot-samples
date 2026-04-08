# ContosoUniversity .NET Framework 4.8 to .NET 10.0 Upgrade Tasks

## Overview

This document tracks the execution of the ContosoUniversity project upgrade from .NET Framework 4.8 to .NET 10.0. The project will be converted to SDK-style format, migrated from ASP.NET Framework to ASP.NET Core, with all package updates and code migrations performed in a single atomic operation.

**Progress**: 4/4 tasks complete (100%) ![0%](https://progress-bar.xyz/100)

---

## Tasks

### [✓] TASK-001: Verify prerequisites *(Completed: 2026-04-07 16:28)*
**References**: Plan §Prerequisites

- [✓] (1) Verify .NET 10.0 SDK installed per Plan §Prerequisites
- [✓] (2) .NET 10.0 SDK version 10.0.x present (**Verify**)
- [✓] (3) Check global.json compatibility if file exists in repository
- [✓] (4) Global.json compatible with .NET 10.0 or no conflicts exist (**Verify**)
- [✓] (5) Document MSMQ replacement technology decision per Plan §Prerequisites (Azure Service Bus, RabbitMQ, or other modern message queue)
- [✓] (6) MSMQ replacement technology selected and documented (**Verify**)

---

### [✓] TASK-002: Atomic framework and dependency upgrade with code migration *(Completed: 2026-04-08 08:16)*
**References**: Plan §Implementation Steps, Plan §Package Update Reference, Plan §Breaking Changes Catalog

- [✓] (1) Convert ContosoUniversity.csproj to SDK-style format per Plan §Step 2
- [✓] (2) Update TargetFramework to net10.0 per Plan §Step 3
- [✓] (3) Project file is SDK-style format with net10.0 target (**Verify**)
- [✓] (4) Remove incompatible packages per Plan §Step 4 Package Update Reference (12 packages: Microsoft.AspNet.Mvc, Microsoft.AspNet.Razor, Microsoft.AspNet.WebPages, Microsoft.AspNet.Web.Optimization, and 8 others)
- [✓] (5) Update packages to .NET 10.0 versions per Plan §Step 4 Package Update Reference (26 packages: EF Core 10.0.5, Microsoft.Extensions 10.0.5, Microsoft.Data.SqlClient 7.0.0 for security fix, and others)
- [✓] (6) Replace Antlr with Antlr4 if needed per Plan §Step 4
- [✓] (7) All package operations completed successfully (**Verify**)
- [✓] (8) Restore dependencies
- [✓] (9) All dependencies restored successfully (**Verify**)
- [✓] (10) Migrate MSMQ to chosen replacement technology per Plan §Step 5 Section A (59 API occurrences: MessageQueue → ServiceBusClient/RabbitMQ, Message → ServiceBusMessage, message queue operations to async patterns)
- [✓] (11) Migrate configuration system to appsettings.json per Plan §Step 5 Section B (16 API occurrences: ConfigurationManager → IConfiguration injection)
- [✓] (12) Migrate ASP.NET Framework to ASP.NET Core per Plan §Step 5 Section C (Global.asax → Program.cs, RouteConfig → MapControllerRoute, HttpPostedFileBase → IFormFile, bundling/minification approach)
- [✓] (13) Build solution and fix all compilation errors per Plan §Breaking Changes Catalog
- [✓] (14) Solution builds with 0 errors (**Verify**)

---

### [✓] TASK-003: Run full test suite and validate upgrade *(Completed: 2026-04-08 08:18)*
**References**: Plan §Step 7 Testing and Validation

- [✓] (1) Run automated tests per Plan §Testing and Validation (if test project exists)
- [✓] (2) Fix any test failures referencing Plan §Breaking Changes Catalog for common issues
- [✓] (3) Re-run tests after fixes
- [✓] (4) All tests pass with 0 failures (**Verify**)

---

### [✓] TASK-004: Final commit *(Completed: 2026-04-08 08:19)*
**References**: Plan §Source Control Strategy

- [✓] (1) Commit all changes with message: "feat: migrate ContosoUniversity from .NET Framework 4.8 to .NET 10.0"

---












