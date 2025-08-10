# SQL Server Setup Guide

## Prerequisites
This guide will help you set up SQL Server for the Product Management System project.

## Option 1: SQL Server Express (Recommended for Development)

### Step 1: Download SQL Server Express
1. Go to [Microsoft SQL Server Downloads](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
2. Download **SQL Server 2022 Express** (Free version)
3. Choose the **Basic** installation option

### Step 2: Install SQL Server Express
1. Run the downloaded installer
2. Choose "Basic" installation
3. Accept the license terms
4. Click "Install"
5. Wait for installation to complete

### Step 3: Install SQL Server Management Studio (SSMS)
1. Download [SQL Server Management Studio](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)
2. Install SSMS
3. Connect to your SQL Server instance using:
   - Server name: `.\SQLEXPRESS` or `localhost\SQLEXPRESS`
   - Authentication: Windows Authentication

### Step 4: Verify Installation
1. Open SSMS
2. Connect to your SQL Server instance
3. You should see your server in the Object Explorer

## Option 2: SQL Server LocalDB (Lightweight Alternative)

### Step 1: Install LocalDB
1. Download [SQL Server Express LocalDB](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
2. Choose "LocalDB" during installation
3. Install with default settings

### Step 2: Verify LocalDB
1. Open Command Prompt as Administrator
2. Run: `sqllocaldb info`
3. You should see available LocalDB instances

## Option 3: Docker (Advanced Users)

### Step 1: Install Docker Desktop
1. Download [Docker Desktop](https://www.docker.com/products/docker-desktop)
2. Install and restart your computer

### Step 2: Run SQL Server Container
```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong@Passw0rd" -p 1433:1433 --name sql1 --hostname sql1 -d mcr.microsoft.com/mssql/server:2022-latest
```

### Step 3: Update Connection String
Update `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=ProductManagementSystem;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true;MultipleActiveResultSets=true"
}
```

## Current Connection String Options

The project is currently configured with these connection string options:

### For SQL Server Express:
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=ProductManagementSystem;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

### For LocalDB:
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ProductManagementSystem;Trusted_Connection=true;MultipleActiveResultSets=true"
```

### For Default SQL Server Instance:
```json
"DefaultConnection": "Server=.;Database=ProductManagementSystem;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

## After SQL Server Installation

1. **Update Connection String**: Choose the appropriate connection string based on your installation
2. **Run Migration**: Execute `dotnet ef database update` from the API project directory
3. **Verify Database**: Check that the database and tables were created successfully

## Troubleshooting

### Common Issues:
1. **"Server not found"**: SQL Server service is not running
   - Solution: Start SQL Server service from Windows Services
2. **"Access denied"**: Windows Authentication issues
   - Solution: Run Visual Studio/Command Prompt as Administrator
3. **"Connection timeout"**: Firewall blocking connections
   - Solution: Allow SQL Server through Windows Firewall

### Check SQL Server Services:
1. Press `Win + R`, type `services.msc`
2. Look for "SQL Server (SQLEXPRESS)" or "SQL Server (MSSQLSERVER)"
3. Ensure the service is running

### Check SQL Server Configuration Manager:
1. Search for "SQL Server Configuration Manager" in Start menu
2. Verify TCP/IP is enabled
3. Check port numbers (default: 1433)

## Next Steps

After successfully setting up SQL Server:
1. Update the connection string in `appsettings.json`
2. Run `dotnet ef database update`
3. Verify the database creation
4. Proceed with the next development steps

## Support

If you encounter issues:
1. Check SQL Server error logs
2. Verify Windows Event Viewer for errors
3. Ensure all prerequisites are installed
4. Consider using SQLite for development if SQL Server setup is problematic 