using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;

namespace BlockchainPatientGUI
{
    // Block structure for the blockchain
    public class Block
    {
        public int Index { get; set; }
        public DateTime Timestamp { get; set; }
        public string Data { get; set; }
        public string PreviousHash { get; set; }
        public string Hash { get; set; }
        public int Nonce { get; set; }

        public Block() { }

        public Block(int index, string data, string previousHash)
        {
            Index = index;
            Timestamp = DateTime.UtcNow;
            Data = data;
            PreviousHash = previousHash;
            Hash = CalculateHash();
        }

        public string CalculateHash()
        {
            string rawData = $"{Index}{Timestamp}{Data}{PreviousHash}{Nonce}";
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                return Convert.ToHexString(bytes).ToLower();
            }
        }

        public void MineBlock(int difficulty)
        {
            string target = new string('0', difficulty);
            Console.WriteLine($"Mining block {Index}...");
            
            var startTime = DateTime.Now;
            while (Hash.Substring(0, difficulty) != target)
            {
                Nonce++;
                Hash = CalculateHash();
            }
            
            var endTime = DateTime.Now;
            Console.WriteLine($"Block {Index} mined: {Hash}");
            Console.WriteLine($"Mining took: {(endTime - startTime).TotalMilliseconds}ms with {Nonce} attempts");
        }
    }

    // Patient data structure
    public class Patient
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string MedicalHistory { get; set; }
        public string PasswordHash { get; set; }
        public string BlockchainHash { get; set; }
        public DateTime CreatedDate { get; set; }

        public override string ToString()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    // Doctor data structure
    public class Doctor
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Specialty { get; set; }
        public string LicenseNumber { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int YearsOfExperience { get; set; }
        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }
        public string PasswordHash { get; set; }
        public string BlockchainHash { get; set; }
        public DateTime CreatedDate { get; set; }

        public override string ToString()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    // Medical Bill data structure
    public class MedicalBill
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string ServiceDescription { get; set; }
        public decimal Amount { get; set; }
        public DateTime ServiceDate { get; set; }
        public string Doctor { get; set; }
        public string DoctorSignature { get; set; }
        public string BlockchainHash { get; set; }
        public DateTime CreatedDate { get; set; }

        public override string ToString()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    // Treatment data structure
    public class Treatment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string Notes { get; set; }
        public string ReportFilePath { get; set; }
        public string DoctorSignature { get; set; }
        public string BlockchainHash { get; set; }
        public DateTime CreatedDate { get; set; }

        public override string ToString()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    // Patient Health Report data structure
    public class PatientReport
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string ReportFilePath { get; set; }
        public int HealthScore { get; set; }
        public string Suggestions { get; set; }
        public string BlockchainHash { get; set; }
        public DateTime CreatedDate { get; set; }

        public override string ToString()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    // Blockchain implementation
    public class Blockchain
    {
        public List<Block> Chain { get; set; }
        public int Difficulty { get; set; }

        public Blockchain()
        {
            Chain = new List<Block>();
            Difficulty = 2; // Difficulty level for mining
        }

        public void InitializeGenesis()
        {
            if (Chain.Count == 0)
            {
                var genesisBlock = new Block(0, "Genesis Block - Patient Management System", "0");
                genesisBlock.MineBlock(Difficulty);
                Chain.Add(genesisBlock);
            }
        }

        public Block GetLatestBlock()
        {
            return Chain[Chain.Count - 1];
        }

        public void AddBlock(Block newBlock)
        {
            newBlock.PreviousHash = GetLatestBlock().Hash;
            newBlock.MineBlock(Difficulty);
            Chain.Add(newBlock);
        }

        public bool IsChainValid()
        {
            for (int i = 1; i < Chain.Count; i++)
            {
                Block currentBlock = Chain[i];
                Block previousBlock = Chain[i - 1];

                if (currentBlock.Hash != currentBlock.CalculateHash())
                {
                    return false;
                }

                if (currentBlock.PreviousHash != previousBlock.Hash)
                {
                    return false;
                }
            }
            return true;
        }

        public void DisplayChain()
        {
            Console.WriteLine("\n=== BLOCKCHAIN STATUS ===");
            Console.WriteLine($"Total Blocks: {Chain.Count}");
            Console.WriteLine($"Difficulty Level: {Difficulty}");
            Console.WriteLine($"Chain Valid: {IsChainValid()}");
            Console.WriteLine($"Latest Block Hash: {GetLatestBlock().Hash}");
            Console.WriteLine("========================\n");
        }

        public void DisplayFullChain()
        {
            Console.WriteLine("\n=== FULL BLOCKCHAIN ===");
            foreach (var block in Chain)
            {
                Console.WriteLine($"Block {block.Index}:");
                Console.WriteLine($"  Timestamp: {block.Timestamp}");
                Console.WriteLine($"  Previous Hash: {block.PreviousHash}");
                Console.WriteLine($"  Hash: {block.Hash}");
                Console.WriteLine($"  Nonce: {block.Nonce}");
                Console.WriteLine($"  Data: {block.Data.Substring(0, Math.Min(50, block.Data.Length))}...");
                Console.WriteLine();
            }
            Console.WriteLine("=====================\n");
        }
    }

    public static class CryptoManager
    {
        public static (string PublicKey, string PrivateKey) GenerateKeys()
        {
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                var pub = Convert.ToBase64String(rsa.ExportRSAPublicKey());
                var priv = Convert.ToBase64String(rsa.ExportRSAPrivateKey());
                return (pub, priv);
            }
        }

        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToHexString(bytes).ToLower();
            }
        }

        public static string SignData(string data, string privateKey)
        {
            if (string.IsNullOrEmpty(privateKey)) return "";
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.ImportRSAPrivateKey(Convert.FromBase64String(privateKey), out _);
                byte[] bytes = Encoding.UTF8.GetBytes(data);
                byte[] signature = rsa.SignData(bytes, CryptoConfig.MapNameToOID("SHA256"));
                return Convert.ToBase64String(signature);
            }
        }

        public static bool VerifySignature(string data, string signature, string publicKey)
        {
            if (string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(publicKey)) return false;
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                try {
                    rsa.ImportRSAPublicKey(Convert.FromBase64String(publicKey), out _);
                    byte[] bytes = Encoding.UTF8.GetBytes(data);
                    byte[] signBytes = Convert.FromBase64String(signature);
                    return rsa.VerifyData(bytes, CryptoConfig.MapNameToOID("SHA256"), signBytes);
                } catch { return false; }
            }
        }
    }

    public class ApplicationData
    {
        public Blockchain Blockchain { get; set; }
        public List<Patient> Patients { get; set; }
        public List<Doctor> Doctors { get; set; }
        public List<MedicalBill> Bills { get; set; }
        public List<Treatment> Treatments { get; set; }
        public List<PatientReport> PatientReports { get; set; }
        public int NextPatientId { get; set; }
        public int NextDoctorId { get; set; }
        public int NextBillId { get; set; }
        public int NextTreatmentId { get; set; }
        public int NextReportId { get; set; }
    }

    // Main patient management system
    public class PatientManagementSystem
    {
        private Blockchain blockchain;
        private List<Patient> patients;
        private List<Doctor> doctors;
        private List<MedicalBill> bills;
        private List<Treatment> treatments;
        private List<PatientReport> patientReports;
        private int nextPatientId = 1001;
        private int nextDoctorId = 3001;
        private int nextBillId = 2001;
        private int nextTreatmentId = 4001;
        private int nextReportId = 5001;

        public PatientManagementSystem()
        {
            LoadData();
        }

        public void SaveData()
        {
            var data = new ApplicationData
            {
                Blockchain = blockchain,
                Patients = patients,
                Doctors = doctors,
                Bills = bills,
                Treatments = treatments,
                PatientReports = patientReports,
                NextPatientId = nextPatientId,
                NextDoctorId = nextDoctorId,
                NextBillId = nextBillId,
                NextTreatmentId = nextTreatmentId,
                NextReportId = nextReportId
            };
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("blockchain_data.json", json);
        }

        private void LoadData()
        {
            if (File.Exists("blockchain_data.json"))
            {
                try
                {
                    string json = File.ReadAllText("blockchain_data.json");
                    var data = JsonSerializer.Deserialize<ApplicationData>(json);
                    if (data != null)
                    {
                        blockchain = data.Blockchain;
                        patients = data.Patients;
                        doctors = data.Doctors;
                        bills = data.Bills;
                        treatments = data.Treatments;
                        patientReports = data.PatientReports ?? new List<PatientReport>();
                        nextPatientId = data.NextPatientId;
                        nextDoctorId = data.NextDoctorId;
                        nextBillId = data.NextBillId;
                        nextTreatmentId = data.NextTreatmentId;
                        nextReportId = data.NextReportId > 0 ? data.NextReportId : 5001;
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error loading save file: " + ex.Message);
                }
            }

            blockchain = new Blockchain();
            blockchain.InitializeGenesis();
            patients = new List<Patient>();
            doctors = new List<Doctor>();
            bills = new List<MedicalBill>();
            treatments = new List<Treatment>();
            patientReports = new List<PatientReport>();
            LoadSampleData();
            SaveData();
        }

        private void LoadSampleData()
        {
            string dummyHash = CryptoManager.HashPassword("password123");
            // Add sample patients (silently for GUI)
            AddPatientSilent("John", "Doe", "john.doe@email.com", "555-0101", new DateTime(1985, 3, 15), "Hypertension, Diabetes", dummyHash);
            AddPatientSilent("Jane", "Smith", "jane.smith@email.com", "555-0102", new DateTime(1990, 7, 22), "Asthma", dummyHash);
            AddPatientSilent("Michael", "Johnson", "m.johnson@email.com", "555-0103", new DateTime(1978, 11, 8), "Heart Surgery", dummyHash);
            
            // Add sample bills (silently for GUI)
            AddBillSilent(1001, "Annual Physical Examination", 250.00m, "Dr. Sarah Mitchell");
            AddBillSilent(1002, "Chest X-Ray", 450.00m, "Dr. Michael Chen");
            AddBillSilent(1003, "Cardiac Stress Test", 850.00m, "Dr. Robert Hayes");

            // Add sample doctors (silently for GUI)
            AddDoctorSilent("Sarah", "Mitchell", "General Practice", "LIC-78901", "s.mitchell@clinic.com", "555-0201", 12, dummyHash);
            AddDoctorSilent("Michael", "Chen", "Radiology", "LIC-45678", "m.chen@clinic.com", "555-0202", 8, dummyHash);
            AddDoctorSilent("Robert", "Hayes", "Cardiology", "LIC-12345", "r.hayes@clinic.com", "555-0203", 20, dummyHash);
        }

        public void AddPatient(string firstName, string lastName, string email, string phone, DateTime dob, string medicalHistory, string passwordHash)
        {
            var patient = new Patient
            {
                Id = nextPatientId++,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Phone = phone,
                DateOfBirth = dob,
                MedicalHistory = medicalHistory,
                PasswordHash = passwordHash,
                CreatedDate = DateTime.Now
            };

            // Add to blockchain
            var block = new Block(blockchain.Chain.Count, patient.ToString(), blockchain.GetLatestBlock().Hash);
            blockchain.AddBlock(block);
            patient.BlockchainHash = block.Hash;

            patients.Add(patient);
            SaveData();
        }

        private void AddPatientSilent(string firstName, string lastName, string email, string phone, DateTime dob, string medicalHistory, string passwordHash)
        {
            var patient = new Patient
            {
                Id = nextPatientId++,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Phone = phone,
                DateOfBirth = dob,
                MedicalHistory = medicalHistory,
                PasswordHash = passwordHash,
                CreatedDate = DateTime.Now
            };

            // Add to blockchain
            var block = new Block(blockchain.Chain.Count, patient.ToString(), blockchain.GetLatestBlock().Hash);
            blockchain.AddBlock(block);
            patient.BlockchainHash = block.Hash;

            patients.Add(patient);
        }

        public void AddBill(int patientId, string service, decimal amount, string doctor)
        {
            var bill = new MedicalBill
            {
                Id = nextBillId++,
                PatientId = patientId,
                ServiceDescription = service,
                Amount = amount,
                ServiceDate = DateTime.Now,
                Doctor = doctor,
                CreatedDate = DateTime.Now
            };

            var doctorObj = doctors.FirstOrDefault(d => d.LastName.Contains(doctor) || d.FirstName.Contains(doctor));
            if (doctorObj != null && !string.IsNullOrEmpty(doctorObj.PrivateKey))
            {
                bill.DoctorSignature = CryptoManager.SignData($"{patientId}{service}{amount}{doctor}", doctorObj.PrivateKey);
            }

            // Add to blockchain
            var block = new Block(blockchain.Chain.Count, bill.ToString(), blockchain.GetLatestBlock().Hash);
            blockchain.AddBlock(block);
            bill.BlockchainHash = block.Hash;

            bills.Add(bill);
            SaveData();
        }

        private void AddBillSilent(int patientId, string service, decimal amount, string doctor)
        {
            var bill = new MedicalBill
            {
                Id = nextBillId++,
                PatientId = patientId,
                ServiceDescription = service,
                Amount = amount,
                ServiceDate = DateTime.Now,
                Doctor = doctor,
                CreatedDate = DateTime.Now
            };

            var doctorObj = doctors.FirstOrDefault(d => d.LastName.Contains(doctor) || d.FirstName.Contains(doctor));
            if (doctorObj != null && !string.IsNullOrEmpty(doctorObj.PrivateKey))
            {
                bill.DoctorSignature = CryptoManager.SignData($"{patientId}{service}{amount}{doctor}", doctorObj.PrivateKey);
            }

            // Add to blockchain
            var block = new Block(blockchain.Chain.Count, bill.ToString(), blockchain.GetLatestBlock().Hash);
            blockchain.AddBlock(block);
            bill.BlockchainHash = block.Hash;

            bills.Add(bill);
        }

        public void AddDoctor(string firstName, string lastName, string specialty, string license, string email, string phone, int exp, string passwordHash)
        {
            var keys = CryptoManager.GenerateKeys();
            var doctor = new Doctor
            {
                Id = nextDoctorId++,
                FirstName = firstName,
                LastName = lastName,
                Specialty = specialty,
                LicenseNumber = license,
                Email = email,
                Phone = phone,
                YearsOfExperience = exp,
                PublicKey = keys.PublicKey,
                PrivateKey = keys.PrivateKey,
                PasswordHash = passwordHash,
                CreatedDate = DateTime.Now
            };
            var block = new Block(blockchain.Chain.Count, doctor.ToString(), blockchain.GetLatestBlock().Hash);
            blockchain.AddBlock(block);
            doctor.BlockchainHash = block.Hash;
            doctors.Add(doctor);
            SaveData();
        }

        private void AddDoctorSilent(string firstName, string lastName, string specialty, string license, string email, string phone, int exp, string passwordHash)
        {
            var keys = CryptoManager.GenerateKeys();
            var doctor = new Doctor
            {
                Id = nextDoctorId++,
                FirstName = firstName,
                LastName = lastName,
                Specialty = specialty,
                LicenseNumber = license,
                Email = email,
                Phone = phone,
                YearsOfExperience = exp,
                PublicKey = keys.PublicKey,
                PrivateKey = keys.PrivateKey,
                PasswordHash = passwordHash,
                CreatedDate = DateTime.Now
            };
            var block = new Block(blockchain.Chain.Count, doctor.ToString(), blockchain.GetLatestBlock().Hash);
            blockchain.AddBlock(block);
            doctor.BlockchainHash = block.Hash;
            doctors.Add(doctor);
        }

        public void AddTreatment(int patientId, int doctorId, string notes, string reportFilePath)
        {
            var treatment = new Treatment
            {
                Id = nextTreatmentId++,
                PatientId = patientId,
                DoctorId = doctorId,
                Notes = notes,
                ReportFilePath = reportFilePath,
                CreatedDate = DateTime.Now
            };

            var doctorObj = doctors.FirstOrDefault(d => d.Id == doctorId);
            if (doctorObj != null && !string.IsNullOrEmpty(doctorObj.PrivateKey))
            {
                treatment.DoctorSignature = CryptoManager.SignData($"{patientId}{doctorId}{notes}", doctorObj.PrivateKey);
            }

            var block = new Block(blockchain.Chain.Count, treatment.ToString(), blockchain.GetLatestBlock().Hash);
            blockchain.AddBlock(block);
            treatment.BlockchainHash = block.Hash;

            treatments.Add(treatment);
            SaveData();
        }

        private void AddTreatmentSilent(int patientId, int doctorId, string notes, string reportFilePath)
        {
            var treatment = new Treatment
            {
                Id = nextTreatmentId++,
                PatientId = patientId,
                DoctorId = doctorId,
                Notes = notes,
                ReportFilePath = reportFilePath,
                CreatedDate = DateTime.Now
            };

            var doctorObj = doctors.FirstOrDefault(d => d.Id == doctorId);
            if (doctorObj != null && !string.IsNullOrEmpty(doctorObj.PrivateKey))
            {
                treatment.DoctorSignature = CryptoManager.SignData($"{patientId}{doctorId}{notes}", doctorObj.PrivateKey);
            }

            var block = new Block(blockchain.Chain.Count, treatment.ToString(), blockchain.GetLatestBlock().Hash);
            blockchain.AddBlock(block);
            treatment.BlockchainHash = block.Hash;

            treatments.Add(treatment);
        }

        public void AddPatientReport(int patientId, string reportFilePath)
        {
            Random rnd = new Random();
            int score = rnd.Next(35, 101); // Random health score between 35 and 100
            
            string suggestions = "";
            if (score >= 80)
            {
                suggestions = "Great job! Keep maintaining your current healthy lifestyle and balanced diet.";
            }
            else if (score >= 50)
            {
                suggestions = "Your health is fair. Consider regular checkups, regular exercise, and improving your diet.";
            }
            else
            {
                suggestions = "Your health score indicates potential issues. Please consult your doctor for a detailed checkup.";
            }

            var report = new PatientReport
            {
                Id = nextReportId++,
                PatientId = patientId,
                ReportFilePath = reportFilePath,
                HealthScore = score,
                Suggestions = suggestions,
                CreatedDate = DateTime.Now
            };

            var block = new Block(blockchain.Chain.Count, report.ToString(), blockchain.GetLatestBlock().Hash);
            blockchain.AddBlock(block);
            report.BlockchainHash = block.Hash;

            patientReports.Add(report);
            SaveData();
        }

        public void DisplayPatients()
        {
            Console.WriteLine("\n=== PATIENT RECORDS ===");
            if (patients.Count == 0)
            {
                Console.WriteLine("No patients found.");
                return;
            }

            foreach (var patient in patients)
            {
                Console.WriteLine($"ID: {patient.Id}");
                Console.WriteLine($"Name: {patient.FirstName} {patient.LastName}");
                Console.WriteLine($"Email: {patient.Email}");
                Console.WriteLine($"Phone: {patient.Phone}");
                Console.WriteLine($"DOB: {patient.DateOfBirth:yyyy-MM-dd}");
                Console.WriteLine($"Medical History: {patient.MedicalHistory}");
                Console.WriteLine($"Blockchain Hash: {patient.BlockchainHash}");
                Console.WriteLine($"Created: {patient.CreatedDate}");
                Console.WriteLine(new string('-', 50));
            }
            Console.WriteLine("=======================\n");
        }

        public void DisplayBills()
        {
            Console.WriteLine("\n=== MEDICAL BILLS ===");
            if (bills.Count == 0)
            {
                Console.WriteLine("No bills found.");
                return;
            }

            foreach (var bill in bills)
            {
                var patient = patients.FirstOrDefault(p => p.Id == bill.PatientId);
                Console.WriteLine($"Bill ID: {bill.Id}");
                Console.WriteLine($"Patient: {patient?.FirstName} {patient?.LastName} (ID: {bill.PatientId})");
                Console.WriteLine($"Service: {bill.ServiceDescription}");
                Console.WriteLine($"Amount: ${bill.Amount:F2}");
                Console.WriteLine($"Doctor: {bill.Doctor}");
                Console.WriteLine($"Service Date: {bill.ServiceDate}");
                Console.WriteLine($"Blockchain Hash: {bill.BlockchainHash}");
                Console.WriteLine(new string('-', 50));
            }
            Console.WriteLine("====================\n");
        }

        public void SearchPatient(string searchTerm)
        {
            Console.WriteLine($"\nSearching for: {searchTerm}");
            var results = patients.Where(p => 
                p.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                p.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                p.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("No patients found matching the search term.");
                return;
            }

            Console.WriteLine($"Found {results.Count} patient(s):");
            foreach (var patient in results)
            {
                Console.WriteLine($"- {patient.FirstName} {patient.LastName} (ID: {patient.Id}, Email: {patient.Email})");
            }
            Console.WriteLine();
        }

        public void DisplayStatistics()
        {
            Console.WriteLine("\n=== SYSTEM STATISTICS ===");
            Console.WriteLine($"Total Patients: {patients.Count}");
            Console.WriteLine($"Total Bills: {bills.Count}");
            Console.WriteLine($"Total Revenue: ${bills.Sum(b => b.Amount):F2}");
            Console.WriteLine($"Average Bill Amount: ${(bills.Count > 0 ? bills.Average(b => b.Amount) : 0):F2}");
            Console.WriteLine($"Blockchain Blocks: {blockchain.Chain.Count}");
            Console.WriteLine($"Blockchain Valid: {blockchain.IsChainValid()}");
            Console.WriteLine("=========================\n");
        }

        public void VerifyBlockchainIntegrity()
        {
            Console.WriteLine("\n=== BLOCKCHAIN VERIFICATION ===");
            bool isValid = blockchain.IsChainValid();

            bool signaturesValid = true;
            foreach (var bill in bills)
            {
                var doc = doctors.FirstOrDefault(d => d.LastName.Contains(bill.Doctor) || d.FirstName.Contains(bill.Doctor));
                if (doc != null && !string.IsNullOrEmpty(bill.DoctorSignature))
                {
                    if (!CryptoManager.VerifySignature($"{bill.PatientId}{bill.ServiceDescription}{bill.Amount}{bill.Doctor}", bill.DoctorSignature, doc.PublicKey))
                    {
                        signaturesValid = false;
                    }
                }
            }

            foreach (var t in treatments)
            {
                var doc = doctors.FirstOrDefault(d => d.Id == t.DoctorId);
                if (doc != null && !string.IsNullOrEmpty(t.DoctorSignature))
                {
                    if (!CryptoManager.VerifySignature($"{t.PatientId}{t.DoctorId}{t.Notes}", t.DoctorSignature, doc.PublicKey))
                    {
                        signaturesValid = false;
                    }
                }
            }

            isValid = isValid && signaturesValid;

            Console.WriteLine($"Blockchain Integrity: {(isValid ? "VALID" : "INVALID")}");
            
            if (isValid)
            {
                Console.WriteLine("✓ All blocks are properly linked");
                Console.WriteLine("✓ All hashes are correct");
                Console.WriteLine("✓ Cryptographic signatures mathematically verified");
                Console.WriteLine("✓ Data integrity maintained");
            }
            else
            {
                Console.WriteLine("✗ System has been tampered with or signatures are invalid!");
            }
            Console.WriteLine("===============================\n");
        }

        // GUI-accessible properties and methods
        public List<Patient> GetPatients() => patients;
        public List<Doctor> GetDoctors() => doctors;
        public List<MedicalBill> GetBills() => bills;
        public List<Treatment> GetTreatments() => treatments;
        public List<PatientReport> GetPatientReports() => patientReports;
        public Blockchain GetBlockchain() => blockchain;
    }

    // Main Windows Forms application
    public partial class MainForm : Form
    {
        private PatientManagementSystem patientSystem;
        private Panel mainPanel;
        private Label titleLabel;

        public MainForm()
        {
            InitializeComponent();
            patientSystem = new PatientManagementSystem();

            this.Shown += (s, e) =>
            {
                var login = new LoginForm(patientSystem);
                if (login.ShowDialog() != DialogResult.OK)
                {
                    Application.Exit();
                }
                else
                {
                    ApplyRoleRestrictions();
                }
            };
        }

        private void ApplyRoleRestrictions()
        {
            if (SessionContext.CurrentRole == UserRole.Doctor)
            {
                foreach (Control c in mainPanel.Controls)
                {
                    if (c is Button btn && (btn.Text == "👨‍⚕️ Add Doctor" || btn.Text == "📊 System Statistics" || btn.Text == "📈 My Health Score"))
                    {
                        btn.Enabled = false;
                        btn.BackColor = Color.LightGray;
                    }
                }
            }
            else if (SessionContext.CurrentRole == UserRole.Patient)
            {
                foreach (Control c in mainPanel.Controls)
                {
                    if (c is Button btn)
                    {
                        if (btn.Text != "🧾 View All Bills" && 
                            btn.Text != "🏥 View Treatments" && 
                            btn.Text != "📈 My Health Score" &&
                            btn.Text != "❌ Exit")
                        {
                            btn.Enabled = false;
                            btn.BackColor = Color.LightGray;
                        }
                    }
                }
            }
        }

        private void InitializeComponent()
        {
            this.Size = new Size(800, 680);
            this.Text = "Blockchain Patient Management System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);

            // Title label
            titleLabel = new Label
            {
                Text = "🔗 Blockchain Patient Management System",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 25, 112),
                AutoSize = false,
                Size = new Size(750, 50),
                Location = new Point(25, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(titleLabel);

            // Main panel for buttons
            mainPanel = new Panel
            {
                Location = new Point(50, 90),
                Size = new Size(700, 540),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(mainPanel);

            CreateButtons();
        }

        private void CreateButtons()
        {
            var buttonData = new[]
            {
                new { Text = "👤 Add Patient", Color = Color.FromArgb(76, 175, 80), Action = new EventHandler(AddPatient_Click) },
                new { Text = "💳 Add Medical Bill", Color = Color.FromArgb(33, 150, 243), Action = new EventHandler(AddBill_Click) },
                new { Text = "👨‍⚕️ Add Doctor", Color = Color.FromArgb(0, 188, 212), Action = new EventHandler(AddDoctor_Click) },
                new { Text = "📝 Add Treatment", Color = Color.FromArgb(103, 58, 183), Action = new EventHandler(AddTreatment_Click) },
                new { Text = "📋 View All Patients", Color = Color.FromArgb(156, 39, 176), Action = new EventHandler(ViewPatients_Click) },
                new { Text = "🧾 View All Bills", Color = Color.FromArgb(255, 152, 0), Action = new EventHandler(ViewBills_Click) },
                new { Text = "🩺 View All Doctors", Color = Color.FromArgb(233, 30, 99), Action = new EventHandler(ViewDoctors_Click) },
                new { Text = "🏥 View Treatments", Color = Color.FromArgb(63, 81, 181), Action = new EventHandler(ViewTreatments_Click) },
                new { Text = "🔍 Search Patient", Color = Color.FromArgb(96, 125, 139), Action = new EventHandler(SearchPatient_Click) },
                new { Text = "📊 System Statistics", Color = Color.FromArgb(121, 85, 72), Action = new EventHandler(Statistics_Click) },
                new { Text = "⛓️ Blockchain Status", Color = Color.FromArgb(244, 67, 54), Action = new EventHandler(BlockchainStatus_Click) },
                new { Text = "🗂️ Full Blockchain", Color = Color.FromArgb(158, 158, 158), Action = new EventHandler(FullBlockchain_Click) },
                new { Text = "✅ Verify Integrity", Color = Color.FromArgb(139, 195, 74), Action = new EventHandler(VerifyIntegrity_Click) },
                new { Text = "📈 My Health Score", Color = Color.FromArgb(0, 150, 136), Action = new EventHandler(MyHealthScore_Click) }
            };

            for (int i = 0; i < buttonData.Length; i++)
            {
                var btn = new Button
                {
                    Text = buttonData[i].Text,
                    Size = new Size(200, 60),
                    Location = new Point(25 + (i % 3) * 220, 30 + (i / 3) * 80),
                    BackColor = buttonData[i].Color,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += buttonData[i].Action;
                mainPanel.Controls.Add(btn);
            }

            // Exit button
            var exitBtn = new Button
            {
                Text = "❌ Exit",
                Size = new Size(200, 60),
                Location = new Point(250, 450),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            exitBtn.FlatAppearance.BorderSize = 0;
            exitBtn.Click += (s, e) => Application.Exit();
            mainPanel.Controls.Add(exitBtn);
        }

        // Event handlers for buttons
        private void AddPatient_Click(object sender, EventArgs e)
        {
            var form = new AddPatientForm(patientSystem);
            form.ShowDialog();
        }

        private void AddBill_Click(object sender, EventArgs e)
        {
            var form = new AddBillForm(patientSystem);
            form.ShowDialog();
        }

        private void ViewPatients_Click(object sender, EventArgs e)
        {
            var form = new ViewPatientsForm(patientSystem);
            form.ShowDialog();
        }

        private void ViewBills_Click(object sender, EventArgs e)
        {
            var form = new ViewBillsForm(patientSystem);
            form.ShowDialog();
        }

        private void SearchPatient_Click(object sender, EventArgs e)
        {
            var form = new SearchPatientForm(patientSystem);
            form.ShowDialog();
        }

        private void Statistics_Click(object sender, EventArgs e)
        {
            var form = new StatisticsForm(patientSystem);
            form.ShowDialog();
        }

        private void BlockchainStatus_Click(object sender, EventArgs e)
        {
            var form = new BlockchainStatusForm(patientSystem);
            form.ShowDialog();
        }

        private void FullBlockchain_Click(object sender, EventArgs e)
        {
            var form = new FullBlockchainForm(patientSystem);
            form.ShowDialog();
        }

        private void VerifyIntegrity_Click(object sender, EventArgs e)
        {
            var form = new VerifyIntegrityForm(patientSystem);
            form.ShowDialog();
        }

        private void AddDoctor_Click(object sender, EventArgs e)
        {
            var form = new AddDoctorForm(patientSystem);
            form.ShowDialog();
        }

        private void ViewDoctors_Click(object sender, EventArgs e)
        {
            var form = new ViewDoctorsForm(patientSystem);
            form.ShowDialog();
        }

        private void AddTreatment_Click(object sender, EventArgs e)
        {
            var form = new AddTreatmentForm(patientSystem);
            form.ShowDialog();
        }

        private void ViewTreatments_Click(object sender, EventArgs e)
        {
            var form = new ViewTreatmentsForm(patientSystem);
            form.ShowDialog();
        }

        private void MyHealthScore_Click(object sender, EventArgs e)
        {
            var form = new PatientHealthForm(patientSystem);
            form.ShowDialog();
        }
    }

    // Program entry point
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            try
            {
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Add Patient Form
    public class AddPatientForm : Form
    {
        private PatientManagementSystem patientSystem;
        private TextBox firstNameBox, lastNameBox, emailBox, phoneBox, medicalHistoryBox, passwordBox;
        private DateTimePicker dobPicker;
        private Button addButton, cancelButton;

        public AddPatientForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 400);
            this.Text = "Add Patient - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Title
            var titleLabel = new Label
            {
                Text = "Add New Patient",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(200, 30)
            };
            this.Controls.Add(titleLabel);

            // First Name
            var firstNameLabel = new Label { Text = "First Name:", Location = new Point(20, 60), Size = new Size(100, 20) };
            firstNameBox = new TextBox { Location = new Point(130, 58), Size = new Size(320, 20) };
            this.Controls.Add(firstNameLabel);
            this.Controls.Add(firstNameBox);

            // Last Name
            var lastNameLabel = new Label { Text = "Last Name:", Location = new Point(20, 90), Size = new Size(100, 20) };
            lastNameBox = new TextBox { Location = new Point(130, 88), Size = new Size(320, 20) };
            this.Controls.Add(lastNameLabel);
            this.Controls.Add(lastNameBox);

            // Email
            var emailLabel = new Label { Text = "Email:", Location = new Point(20, 120), Size = new Size(100, 20) };
            emailBox = new TextBox { Location = new Point(130, 118), Size = new Size(320, 20) };
            this.Controls.Add(emailLabel);
            this.Controls.Add(emailBox);

            // Phone
            var phoneLabel = new Label { Text = "Phone:", Location = new Point(20, 150), Size = new Size(100, 20) };
            phoneBox = new TextBox { Location = new Point(130, 148), Size = new Size(320, 20) };
            this.Controls.Add(phoneLabel);
            this.Controls.Add(phoneBox);

            // Date of Birth
            var dobLabel = new Label { Text = "Date of Birth:", Location = new Point(20, 180), Size = new Size(100, 20) };
            dobPicker = new DateTimePicker { Location = new Point(130, 178), Size = new Size(320, 20), Format = DateTimePickerFormat.Short };
            this.Controls.Add(dobLabel);
            this.Controls.Add(dobPicker);

            // Medical History
            var historyLabel = new Label { Text = "Medical History:", Location = new Point(20, 210), Size = new Size(100, 20) };
            medicalHistoryBox = new TextBox { Location = new Point(130, 208), Size = new Size(320, 50), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.Controls.Add(historyLabel);
            this.Controls.Add(medicalHistoryBox);

            // Password
            var passLabel = new Label { Text = "Temp Password:", Location = new Point(20, 270), Size = new Size(100, 20) };
            passwordBox = new TextBox { Location = new Point(130, 268), Size = new Size(320, 20) };
            this.Controls.Add(passLabel);
            this.Controls.Add(passwordBox);

            // Buttons
            addButton = new Button
            {
                Text = "Add Patient",
                Location = new Point(280, 320),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            addButton.Click += AddButton_Click;
            this.Controls.Add(addButton);

            cancelButton = new Button
            {
                Text = "Cancel",
                Location = new Point(370, 320),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            cancelButton.Click += (s, e) => this.Close();
            this.Controls.Add(cancelButton);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(firstNameBox.Text) ||
                string.IsNullOrWhiteSpace(lastNameBox.Text) ||
                string.IsNullOrWhiteSpace(emailBox.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                patientSystem.AddPatient(
                    firstNameBox.Text.Trim(),
                    lastNameBox.Text.Trim(),
                    emailBox.Text.Trim(),
                    phoneBox.Text.Trim(),
                    dobPicker.Value,
                    medicalHistoryBox.Text.Trim(),
                    CryptoManager.HashPassword(passwordBox.Text.Trim())
                );

                MessageBox.Show("Patient added successfully to blockchain!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding patient: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Add Doctor Form
    public class AddDoctorForm : Form
    {
        private PatientManagementSystem patientSystem;
        private TextBox firstNameBox, lastNameBox, emailBox, phoneBox, specialtyBox, licenseBox, expBox, passwordBox;
        private Button addButton, cancelButton;

        public AddDoctorForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 400);
            this.Text = "Add Doctor - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title
            var titleLabel = new Label
            {
                Text = "Add New Doctor",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(200, 30)
            };
            this.Controls.Add(titleLabel);

            // Function to add a label-textbox pair quickly
            int AddField(string labelText, int startY, out TextBox box)
            {
                var lbl = new Label { Text = labelText, Location = new Point(20, startY), Size = new Size(130, 20) };
                box = new TextBox { Location = new Point(160, startY - 2), Size = new Size(290, 20) };
                this.Controls.Add(lbl);
                this.Controls.Add(box);
                return startY + 30;
            }

            int currentY = 60;
            currentY = AddField("First Name:", currentY, out firstNameBox);
            currentY = AddField("Last Name:", currentY, out lastNameBox);
            currentY = AddField("Specialty:", currentY, out specialtyBox);
            currentY = AddField("License Number:", currentY, out licenseBox);
            currentY = AddField("Email:", currentY, out emailBox);
            currentY = AddField("Phone:", currentY, out phoneBox);
            currentY = AddField("Years Experience:", currentY, out expBox);
            currentY = AddField("Temp Password:", currentY, out passwordBox);

            // Buttons
            addButton = new Button
            {
                Text = "Add Doctor",
                Location = new Point(280, 310),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            addButton.Click += AddButton_Click;
            this.Controls.Add(addButton);

            cancelButton = new Button
            {
                Text = "Cancel",
                Location = new Point(370, 310),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            cancelButton.Click += (s, e) => this.Close();
            this.Controls.Add(cancelButton);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(firstNameBox.Text) || string.IsNullOrWhiteSpace(lastNameBox.Text) || string.IsNullOrWhiteSpace(licenseBox.Text))
            {
                MessageBox.Show("Please fill in first name, last name, and license number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int exp = 0;
            if (!string.IsNullOrWhiteSpace(expBox.Text) && !int.TryParse(expBox.Text, out exp))
            {
                MessageBox.Show("Please enter a valid numeric value for years of experience.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                patientSystem.AddDoctor(
                    firstNameBox.Text.Trim(),
                    lastNameBox.Text.Trim(),
                    specialtyBox.Text.Trim(),
                    licenseBox.Text.Trim(),
                    emailBox.Text.Trim(),
                    phoneBox.Text.Trim(),
                    exp,
                    CryptoManager.HashPassword(passwordBox.Text.Trim())
                );
                MessageBox.Show("Doctor added successfully to blockchain!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding doctor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // View Patients Form
    public class ViewPatientsForm : Form
    {
        private PatientManagementSystem patientSystem;
        private DataGridView patientsGrid;

        public ViewPatientsForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
            LoadPatients();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1000, 600);
            this.Text = "View Patients - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;

            var titleLabel = new Label
            {
                Text = "Patient Records (Stored on Blockchain)",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(400, 30)
            };
            this.Controls.Add(titleLabel);

            patientsGrid = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(940, 500),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            this.Controls.Add(patientsGrid);
        }

        private void LoadPatients()
        {
            var patients = patientSystem.GetPatients();
            var displayData = patients.Select(p => new
            {
                ID = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Email = p.Email,
                Phone = p.Phone,
                DateOfBirth = p.DateOfBirth.ToString("yyyy-MM-dd"),
                MedicalHistory = p.MedicalHistory,
                BlockchainHash = p.BlockchainHash,
                CreatedDate = p.CreatedDate.ToString("yyyy-MM-dd HH:mm")
            }).ToList();

            patientsGrid.DataSource = displayData;
            
            // Format columns
            patientsGrid.Columns["BlockchainHash"].Width = 200;
            patientsGrid.Columns["MedicalHistory"].Width = 150;
        }
    }

    // Add Bill Form
    public class AddBillForm : Form
    {
        private PatientManagementSystem patientSystem;
        private ComboBox patientComboBox, doctorComboBox;
        private TextBox serviceBox, amountBox;
        private DateTimePicker serviceDatePicker;
        private Button addButton, cancelButton;

        public AddBillForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 300);
            this.Text = "Add Medical Bill - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var titleLabel = new Label
            {
                Text = "Add Medical Bill",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(200, 30)
            };
            this.Controls.Add(titleLabel);

            // Patient Selection
            var patientLabel = new Label { Text = "Patient:", Location = new Point(20, 60), Size = new Size(100, 20) };
            patientComboBox = new ComboBox { Location = new Point(130, 58), Size = new Size(320, 20), DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(patientLabel);
            this.Controls.Add(patientComboBox);

            // Service Description
            var serviceLabel = new Label { Text = "Service:", Location = new Point(20, 90), Size = new Size(100, 20) };
            serviceBox = new TextBox { Location = new Point(130, 88), Size = new Size(320, 20) };
            this.Controls.Add(serviceLabel);
            this.Controls.Add(serviceBox);

            // Amount
            var amountLabel = new Label { Text = "Amount ($):", Location = new Point(20, 120), Size = new Size(100, 20) };
            amountBox = new TextBox { Location = new Point(130, 118), Size = new Size(320, 20) };
            this.Controls.Add(amountLabel);
            this.Controls.Add(amountBox);

            // Doctor
            var doctorLabel = new Label { Text = "Doctor:", Location = new Point(20, 150), Size = new Size(100, 20) };
            doctorComboBox = new ComboBox { Location = new Point(130, 148), Size = new Size(320, 20), DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(doctorLabel);
            this.Controls.Add(doctorComboBox);

            // Service Date
            var dateLabel = new Label { Text = "Service Date:", Location = new Point(20, 180), Size = new Size(100, 20) };
            serviceDatePicker = new DateTimePicker { Location = new Point(130, 178), Size = new Size(320, 20), Format = DateTimePickerFormat.Short };
            this.Controls.Add(dateLabel);
            this.Controls.Add(serviceDatePicker);

            // Buttons
            addButton = new Button
            {
                Text = "Add Bill",
                Location = new Point(280, 220),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            addButton.Click += AddButton_Click;
            this.Controls.Add(addButton);

            cancelButton = new Button
            {
                Text = "Cancel",
                Location = new Point(370, 220),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            cancelButton.Click += (s, e) => this.Close();
            this.Controls.Add(cancelButton);
        }

        private void LoadData()
        {
            var patients = patientSystem.GetPatients();
            patientComboBox.DisplayMember = "Text";
            patientComboBox.ValueMember = "Value";
            patientComboBox.DataSource = patients.Select(p => new { Text = $"{p.FirstName} {p.LastName} (ID: {p.Id})", Value = p.Id }).ToList();

            var doctors = patientSystem.GetDoctors();
            doctorComboBox.DisplayMember = "Text";
            doctorComboBox.ValueMember = "Value";
            doctorComboBox.DataSource = doctors.Select(d => new { Text = $"Dr. {d.FirstName} {d.LastName} ({d.Specialty})", Value = d.LastName }).ToList();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (patientComboBox.SelectedValue == null ||
                string.IsNullOrWhiteSpace(serviceBox.Text) ||
                string.IsNullOrWhiteSpace(amountBox.Text) ||
                doctorComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(amountBox.Text, out decimal amount))
            {
                MessageBox.Show("Please enter a valid amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                patientSystem.AddBill(
                    (int)patientComboBox.SelectedValue,
                    serviceBox.Text.Trim(),
                    amount,
                    doctorComboBox.SelectedValue.ToString()
                );

                MessageBox.Show("Medical bill added successfully to blockchain!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding bill: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
