# Blockchain Patient Management GUI

A Windows Forms GUI blockchain application for managing patient records and medical bills using SHA-256 cryptographic hashing and proof-of-work mining.

## Features

- **🔗 Blockchain Technology**: Uses SHA-256 hashing with proof-of-work consensus
- **👤 Patient Management**: Add, view, and search patient records with intuitive GUI forms
- **💳 Medical Bills**: Track medical services and billing information
- **🔐 Data Integrity**: All records are immutably stored on the blockchain with visible hashes
- **⛏️ Mining Simulation**: Each transaction requires mining with configurable difficulty
- **✅ Blockchain Verification**: Verify the integrity of the entire chain
- **🖥️ User-Friendly GUI**: Windows Forms interface with popup windows for all operations
- **📊 Statistics Dashboard**: View system statistics and blockchain status
- **🔍 Search Functionality**: Fast patient search with results display

## Requirements

- .NET 8.0 or later
- Windows (Windows Forms GUI)

## How to Run

### Method 1: Using the batch file (Windows)
```cmd
run.bat
```

### Method 2: Using .NET CLI
```cmd
dotnet run --project BlockchainCLI.csproj
```

### Method 3: Build and run executable
```cmd
dotnet build BlockchainCLI.csproj
dotnet run
```

## GUI Features

### Main Window
The application opens with a beautiful main window featuring:
- 🔗 **Blockchain Patient Management System** title
- Colorful buttons for each operation
- Clean, modern interface design

### Available Operations
1. **👤 Add Patient** - Popup form to register new patients with blockchain hash display
2. **💳 Add Medical Bill** - Form to create bills with patient selection dropdown
3. **📋 View All Patients** - Data grid showing all patients with blockchain hashes
4. **🧾 View All Bills** - Detailed bill view with patient information
5. **🔍 Search Patient** - Search interface with live results grid
6. **📊 System Statistics** - Dashboard showing blockchain metrics
7. **⛓️ Blockchain Status** - Real-time blockchain health and validation
8. **🗂️ Full Blockchain** - Complete blockchain data viewer
9. **✅ Verify Integrity** - Blockchain validation with detailed results
10. **❌ Exit** - Close the application

## Sample Data

The application loads sample data on startup including:
- 3 sample patients (John Doe, Jane Smith, Michael Johnson)
- 3 sample medical bills

## Blockchain Details

- **Algorithm**: SHA-256
- **Consensus**: Proof of Work
- **Difficulty**: 2 (configurable)
- **Block Structure**: Index, Timestamp, Data, Previous Hash, Hash, Nonce

Each patient record and medical bill is stored as a separate block in the blockchain, ensuring data immutability and transparency.

## Files

- `Program.cs` - Main blockchain logic and GUI main form
- `Forms.cs` - Additional GUI forms (patient, bill, blockchain viewers)
- `BlockchainCLI.csproj` - .NET Windows Forms project configuration
- `run.bat` - Windows batch file for easy GUI execution
- `README.md` - This documentation

## Key GUI Highlights

- **Blockchain Hash Display**: Every patient and bill shows its unique blockchain hash
- **Real-time Mining**: Watch blocks being mined when adding new records
- **Data Validation**: Input validation with user-friendly error messages
- **Responsive Design**: Clean, modern Windows Forms interface
- **Sample Data**: Pre-loaded with 3 patients and 3 bills for demonstration
