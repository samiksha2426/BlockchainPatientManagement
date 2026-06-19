# Blockchain Patient Management System Architecture

This document provides a detailed breakdown of the system architecture to help you build your flowchart and project documentation. 

The application follows a monolithic, desktop-based architecture using C# Windows Forms, with a custom-built blockchain for data immutability. It is divided into four main layers:

## 1. Presentation Layer (GUI / Forms)
This is what the user interacts with. It handles user inputs and strictly enforces role-based access control.
- **Authentication**: `LoginForm` and `RegisterForm`.
- **Role Dashboard (`MainForm`)**: The central hub. Elements dynamically hide/show depending on whether the user is an Admin, Doctor, or Patient.
- **Input Forms**: `AddPatientForm`, `AddDoctorForm`, `AddTreatmentForm`, `AddBillForm`, and the newly added `PatientHealthForm`.
- **View Forms**: `ViewPatientsForm`, `ViewDoctorsForm`, etc., which display formatted data to the user using `DataGridViews`.

## 2. Business Logic & State Layer (`PatientManagementSystem` & `ApplicationData`)
This layer acts as the "Brain" connecting the UI to the underlying math and data.
- **State Management**: Keeps track of all in-memory lists (Patients, Doctors, Treatments, Bills, Health Reports).
- **Core Operations**: Methods like `AddPatient()`, `AddTreatment()`, and `VerifyBlockchainIntegrity()`. It performs initial data validation before formatting it for the blockchain.
- **Persistence (`blockchain_data.json`)**: Whenever an action alters state, the entire `ApplicationData` wrapper is serialized into a JSON file, simulating a local node database.

## 3. Cryptography Engine (`CryptoManager`)
Handles all security-related responsibilities independent of the blockchain structure.
- **Hashing**: Converts plain-text passwords into secure SHA-256 hashes.
- **Digital Signatures**: Generates RSA Public/Private Key pairs for Doctors. When a Doctor creates a bill or treatment, this engine signs the data with the Private Key so its authenticity can be mathematically verified later.

## 4. Blockchain Layer (`Blockchain` & `Block`)
The core immutable ledger ensuring all medical records remain tamper-proof.
- **`Block` Class**: Represents a highly secure data packet containing:
  - `Index` & `Timestamp`
  - `Data` (The serialized JSON string of a Patient, Bill, Treatment, etc.)
  - `PreviousHash` (The SHA-256 hash of the block that came right before it)
  - `Nonce` (Number used for mining)
- **Proof of Work (`MineBlock`)**: Enforces a computational puzzle (Difficulty) to generate a valid hash, simulating realistic blockchain block time constraints.
- **Immutability Validation (`IsChainValid`)**: Crawls the chain at any point to detect if even a single character in any old block has been changed (which would break the hash linking).

---

## Architecture Flowchart

You can use the following flow logic to build your visual chart. 

```mermaid
flowchart TD
    %% Define User Roles
    subgraph Users ["Actors"]
        A[Admin]
        D[Doctor]
        P[Patient]
    end

    %% Presentation Layer
    subgraph UI ["Presentation Layer (Windows Forms)"]
        Login[Login / Register]
        Dashboard[Main Dashboard\nRole-Based Access]
        
        Input[Data Entry Forms\ne.g., Add Treatment, Upload Report]
        Views[Data Views & Grids\ne.g., View Bills, My Health]
        Tools[Verification Tools\ne.g., Check Integrity]
    end

    %% Application Logic Layer
    subgraph Logic ["Business Logic (PatientManagementSystem)"]
        State[In-Memory State\nLists of Patients, Doctors, etc.]
        Auth[Role Context / Session]
        Action[Action Parsers\nBuild Objects]
    end

    %% Cryptography and Storage Layers
    subgraph Crypto ["Cryptography (CryptoManager)"]
        SHA256[SHA-256\nPassword Hashing]
        RSA[RSA\nDigital Signatures & Keys]
    end

    subgraph BC ["Blockchain Protocol"]
        BlockCreation[Block Creation\nPackage Data & PrevHash]
        PoW[Proof of Work\nMining & Nonce Generation]
        Ledger[Immutable Chain\nList of Blocks]
    end

    subgraph Storage ["Local Storage"]
        JSON[(blockchain_data.json)]
    end

    %% Relationships
    A --> Login
    D --> Login
    P --> Login

    Login --> Auth
    Auth --> Dashboard
    
    Dashboard --> Input
    Dashboard --> Views
    Dashboard --> Tools

    Input --> Action
    Views --> State
    Tools --> Ledger

    Action <--> Crypto
    Action --> State
    Action --> BlockCreation

    BlockCreation --> PoW
    PoW --> Ledger

    Ledger --> JSON
    State --> JSON
    JSON --> State
```
