# RenderBill - Bank Receipt Generator

## Overview
This project is a bank receipt generator web application that creates realistic bank transfer receipts. Originally a Windows Forms desktop application written in C#, it has been successfully converted to an ASP.NET Core web application for cross-platform compatibility and deployment on Replit.

**Purpose**: Generate realistic bank transfer receipt images for demonstration and educational purposes.

**Status**: ✅ Fully functional web application running on ASP.NET Core 8.0

## Recent Changes (November 4, 2025)
- Converted Windows Forms desktop application to ASP.NET Core web application
- Implemented cross-platform image rendering using System.Drawing.Common with libgdiplus
- Created responsive web UI with Bootstrap for the receipt generator form
- Set up workflow to run on port 5000 with proper host configuration for Replit
- Organized assets (fonts, images, icons) into wwwroot directory structure
- Configured for deployment with proper Kestrel settings

## Project Architecture

### Technology Stack
- **Framework**: ASP.NET Core 8.0 (Razor Pages)
- **Language**: C# 12
- **Image Processing**: System.Drawing.Common (with libgdiplus for Linux support)
- **UI**: Bootstrap 5 + Razor Pages
- **Fonts**: Custom TTF/OTF fonts (San Francisco, Roboto, Helvetica, etc.)

### Directory Structure
```
WebApp/
├── Pages/
│   ├── Index.cshtml          # Main form UI
│   └── Index.cshtml.cs       # Form handling logic
├── Services/
│   └── RenderBillService.cs  # Core bill rendering logic
├── wwwroot/
│   ├── phoi/
│   │   ├── bill/             # Bank receipt templates (JPG/PNG)
│   │   ├── icon/             # Bank icons and UI elements
│   │   ├── network/          # Network signal icons
│   │   └── pin/              # Battery icons
│   └── fonts/                # Font files for rendering
└── Program.cs                # Application entry point
```

### Key Components

#### RenderBillService
Core service that handles bill generation:
- Loads bank receipt templates
- Renders text with custom fonts and precise positioning
- Draws icons (bank logos, battery, signal strength, Dynamic Island)
- Supports multiple banks (MBBank, ACB, BIDV, etc.)
- Outputs PNG images

#### Supported Banks
- MBBank (default)
- ACB
- BIDV
- Vietcombank
- Techcombank
- And more

### Configuration

#### Port and Host
- **Port**: 5000 (configured in Program.cs)
- **Host**: 0.0.0.0 (allows external access via Replit proxy)
- **Workflow**: `webapp` - runs `cd WebApp && dotnet run`

#### System Dependencies
- **libgdiplus**: Required for System.Drawing.Common on Linux
- **.NET 8.0 SDK**: Installed via Replit modules

## How to Use

### Running Locally
The application runs automatically via the configured workflow. To manually start:
```bash
cd WebApp
dotnet run
```

The app will be available at http://localhost:5000

### Generating a Receipt
1. Fill in the form fields:
   - Recipient Name
   - Account Number
   - Amount
   - Bank selection
   - Transfer time
   - Device time
   - Transfer content
   - Main account details
   - Balance
   - Transfer type (Default or BDSD)

2. Click "Generate Receipt"

3. The receipt image will be displayed below the form

4. Download the generated image using the "Download Image" button

## Development Notes

### Cross-Platform Compatibility
The original Windows Forms application used System.Drawing with Windows-specific components. The conversion involved:
- Replacing WinForms UI with ASP.NET Core Razor Pages
- Using System.Drawing.Common (compatible with Linux via libgdiplus)
- Adjusting file paths for web deployment
- Implementing service-based architecture

### Asset Management
- All assets (fonts, images, icons) must be in `wwwroot/` for web access
- Paths are resolved relative to the web root
- Font files support Vietnamese characters via TTF/OTF files

### Known Limitations
- System.Drawing.Common shows platform compatibility warnings (expected and safe)
- Limited to MBBank templates in current deployment
- Font rendering may vary slightly between Windows and Linux

## Author
**Original Author**: DuBai Bảo
- Converted from PHP to C# Windows Forms
- Further adapted to ASP.NET Core web application for Replit

## License
MIT License - Free to use for educational and demonstration purposes
