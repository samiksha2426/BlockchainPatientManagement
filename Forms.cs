using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BlockchainPatientGUI
{
    public enum UserRole { Admin, Doctor, Patient }

    public static class SessionContext
    {
        public static UserRole CurrentRole { get; set; }
        public static Doctor CurrentDoctor { get; set; }
        public static Patient CurrentPatient { get; set; }
    }

    public class LoginForm : Form
    {
        private PatientManagementSystem system;
        private TextBox userBox, passBox;
        private Button loginBtn;

        public bool IsAuthenticated { get; private set; } = false;

        public LoginForm(PatientManagementSystem sys)
        {
            system = sys;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 370);
            this.Text = "Login - Medical Blockchain Security";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);

            var topPanel = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(25, 25, 112) };
            var title = new Label { Text = "SYSTEM AUTHENTICATION", ForeColor = Color.White, Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            topPanel.Controls.Add(title);
            this.Controls.Add(topPanel);

            this.Controls.Add(new Label { Text = "User Portal Email ('admin' for Root):", Location = new Point(80, 100), Size = new Size(300, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(64,64,64) });
            userBox = new TextBox { Location = new Point(80, 125), Size = new Size(330, 25), Font = new Font("Segoe UI", 12) };
            this.Controls.Add(userBox);

            this.Controls.Add(new Label { Text = "Password:", Location = new Point(80, 165), Size = new Size(300, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(64,64,64) });
            passBox = new TextBox { Location = new Point(80, 190), Size = new Size(330, 25), PasswordChar = '•', Font = new Font("Segoe UI", 12) };
            this.Controls.Add(passBox);

            loginBtn = new Button
            {
                Text = "SECURE LOGIN",
                Location = new Point(80, 240),
                Size = new Size(330, 45),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            loginBtn.FlatAppearance.BorderSize = 0;
            loginBtn.Click += LoginBtn_Click;
            this.Controls.Add(loginBtn);

            var registerBtn = new Button
            {
                Text = "Create New Account",
                Location = new Point(80, 295),
                Size = new Size(330, 30),
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(33, 150, 243),
                Font = new Font("Segoe UI", 10, FontStyle.Underline | FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            registerBtn.FlatAppearance.BorderSize = 0;
            registerBtn.Click += (s, e) => {
                var regForm = new RegisterForm(system);
                if (regForm.ShowDialog() == DialogResult.OK) {
                   MessageBox.Show("Registration successful. Please login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            this.Controls.Add(registerBtn);
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            string u = userBox.Text.Trim();
            string p = passBox.Text.Trim();
            string inputHash = CryptoManager.HashPassword(p);

            if (u == "admin" && p == "admin")
            {
                SessionContext.CurrentRole = UserRole.Admin;
                IsAuthenticated = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            var doc = system.GetDoctors().FirstOrDefault(d => d.Email.Equals(u, StringComparison.OrdinalIgnoreCase));
            if (doc != null && doc.PasswordHash == inputHash)
            {
                SessionContext.CurrentRole = UserRole.Doctor;
                SessionContext.CurrentDoctor = doc;
                IsAuthenticated = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            var pat = system.GetPatients().FirstOrDefault(pT => pT.Email.Equals(u, StringComparison.OrdinalIgnoreCase));
            if (pat != null && pat.PasswordHash == inputHash)
            {
                SessionContext.CurrentRole = UserRole.Patient;
                SessionContext.CurrentPatient = pat;
                IsAuthenticated = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            MessageBox.Show("Registration not found or password incorrect.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public class RegisterForm : Form
    {
        private PatientManagementSystem system;
        private TextBox firstBox, lastBox, emailBox, passBox;
        private ComboBox roleCombo;
        private Button regBtn;

        public RegisterForm(PatientManagementSystem sys)
        {
            system = sys;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(400, 480);
            this.Text = "Register - Medical Blockchain";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var titleLabel = new Label { Text = "Create Account", Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(30, 20), Size = new Size(200, 30) };
            this.Controls.Add(titleLabel);

            this.Controls.Add(new Label { Text = "Account Role:", Location = new Point(30, 60), Size = new Size(100, 20) });
            roleCombo = new ComboBox { Location = new Point(130, 58), Size = new Size(220, 20), DropDownStyle = ComboBoxStyle.DropDownList };
            roleCombo.Items.AddRange(new object[] { "Patient", "Doctor" });
            roleCombo.SelectedIndex = 0;
            this.Controls.Add(roleCombo);

            this.Controls.Add(new Label { Text = "First Name:", Location = new Point(30, 100), Size = new Size(100, 20) });
            firstBox = new TextBox { Location = new Point(130, 98), Size = new Size(220, 20) };
            this.Controls.Add(firstBox);

            this.Controls.Add(new Label { Text = "Last Name:", Location = new Point(30, 140), Size = new Size(100, 20) });
            lastBox = new TextBox { Location = new Point(130, 138), Size = new Size(220, 20) };
            this.Controls.Add(lastBox);

            this.Controls.Add(new Label { Text = "Email Address:", Location = new Point(30, 180), Size = new Size(100, 20) });
            emailBox = new TextBox { Location = new Point(130, 178), Size = new Size(220, 20) };
            this.Controls.Add(emailBox);

            this.Controls.Add(new Label { Text = "Secure Password:", Location = new Point(30, 220), Size = new Size(100, 20) });
            passBox = new TextBox { Location = new Point(130, 218), Size = new Size(220, 20), PasswordChar = '*' };
            this.Controls.Add(passBox);

            regBtn = new Button
            {
                Text = "Register Account",
                Location = new Point(130, 280),
                Size = new Size(220, 40),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            regBtn.Click += RegBtn_Click;
            this.Controls.Add(regBtn);
        }

        private void RegBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(firstBox.Text) || string.IsNullOrWhiteSpace(emailBox.Text) || string.IsNullOrWhiteSpace(passBox.Text))
            {
                MessageBox.Show("Please fill out Name, Email, and Password.");
                return;
            }

            string hash = CryptoManager.HashPassword(passBox.Text.Trim());

            if (roleCombo.SelectedItem.ToString() == "Patient")
            {
                system.AddPatient(firstBox.Text.Trim(), lastBox.Text.Trim(), emailBox.Text.Trim(), "000-0000", DateTime.Now, "Self Registered", hash);
            }
            else
            {
                system.AddDoctor(firstBox.Text.Trim(), lastBox.Text.Trim(), "General", "PENDING", emailBox.Text.Trim(), "000-0000", 0, hash);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

    // View Doctors Form
    public class ViewDoctorsForm : Form
    {
        private PatientManagementSystem patientSystem;
        private DataGridView doctorsGrid;

        public ViewDoctorsForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
            LoadDoctors();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1000, 600);
            this.Text = "View Doctors - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;

            var titleLabel = new Label
            {
                Text = "Doctor Records (Stored on Blockchain)",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(400, 30)
            };
            this.Controls.Add(titleLabel);

            doctorsGrid = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(940, 500),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            this.Controls.Add(doctorsGrid);
        }

        private void LoadDoctors()
        {
            var doctors = patientSystem.GetDoctors();
            var displayData = doctors.Select(d => new
            {
                ID = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                Specialty = d.Specialty,
                License = d.LicenseNumber,
                Email = d.Email,
                Phone = d.Phone,
                Exp = d.YearsOfExperience,
                BlockchainHash = d.BlockchainHash,
                CreatedDate = d.CreatedDate.ToString("yyyy-MM-dd HH:mm")
            }).ToList();

            doctorsGrid.DataSource = displayData;
            
            // Format columns
            doctorsGrid.Columns["BlockchainHash"].Width = 200;
        }
    }

    // View Bills Form
    public class ViewBillsForm : Form
    {
        private PatientManagementSystem patientSystem;
        private DataGridView billsGrid;

        public ViewBillsForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
            LoadBills();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1200, 600);
            this.Text = "View Medical Bills - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;

            var titleLabel = new Label
            {
                Text = "Medical Bills (Stored on Blockchain)",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(400, 30)
            };
            this.Controls.Add(titleLabel);

            billsGrid = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(1140, 500),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            this.Controls.Add(billsGrid);
        }

        private void LoadBills()
        {
            var bills = patientSystem.GetBills();
            var patients = patientSystem.GetPatients();
            var displayData = bills.Select(b => new
            {
                BillID = b.Id,
                PatientID = b.PatientId,
                PatientName = patients.FirstOrDefault(p => p.Id == b.PatientId)?.FirstName + " " + 
                            patients.FirstOrDefault(p => p.Id == b.PatientId)?.LastName,
                Service = b.ServiceDescription,
                Amount = b.Amount.ToString("C"),
                Doctor = b.Doctor,
                ServiceDate = b.ServiceDate.ToString("yyyy-MM-dd"),
                BlockchainHash = b.BlockchainHash,
                CreatedDate = b.CreatedDate.ToString("yyyy-MM-dd HH:mm")
            }).ToList();

            billsGrid.DataSource = displayData;
            
            // Format columns
            billsGrid.Columns["BlockchainHash"].Width = 200;
            billsGrid.Columns["Service"].Width = 200;
        }
    }

    // Search Patient Form
    public class SearchPatientForm : Form
    {
        private PatientManagementSystem patientSystem;
        private TextBox searchBox;
        private DataGridView resultsGrid;
        private Button searchButton;

        public SearchPatientForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(800, 500);
            this.Text = "Search Patients - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;

            var titleLabel = new Label
            {
                Text = "Search Patient Records",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(300, 30)
            };
            this.Controls.Add(titleLabel);

            var searchLabel = new Label { Text = "Search Term:", Location = new Point(20, 60), Size = new Size(100, 20) };
            searchBox = new TextBox { Location = new Point(130, 58), Size = new Size(400, 20) };
            searchButton = new Button
            {
                Text = "Search",
                Location = new Point(540, 57),
                Size = new Size(80, 23),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            searchButton.Click += SearchButton_Click;

            this.Controls.Add(searchLabel);
            this.Controls.Add(searchBox);
            this.Controls.Add(searchButton);

            resultsGrid = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(740, 350),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            this.Controls.Add(resultsGrid);
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(searchBox.Text))
            {
                MessageBox.Show("Please enter a search term.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var searchTerm = searchBox.Text.Trim();
            var patients = patientSystem.GetPatients();
            var results = patients.Where(p => 
                p.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                p.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                p.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            ).Select(p => new
            {
                ID = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Email = p.Email,
                Phone = p.Phone,
                DateOfBirth = p.DateOfBirth.ToString("yyyy-MM-dd"),
                BlockchainHash = p.BlockchainHash
            }).ToList();

            resultsGrid.DataSource = results;
            
            if (results.Count == 0)
            {
                MessageBox.Show("No patients found matching the search term.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    // Statistics Form
    public class StatisticsForm : Form
    {
        private PatientManagementSystem patientSystem;

        public StatisticsForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
            LoadStatistics();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 400);
            this.Text = "System Statistics - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var titleLabel = new Label
            {
                Text = "System Statistics",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(200, 30)
            };
            this.Controls.Add(titleLabel);
        }

        private void LoadStatistics()
        {
            var patients = patientSystem.GetPatients();
            var doctors = patientSystem.GetDoctors();
            var bills = patientSystem.GetBills();
            var blockchain = patientSystem.GetBlockchain();

            var stats = new[]
            {
                $"📊 Total Patients: {patients.Count}",
                $"👨‍⚕️ Total Doctors: {doctors.Count}",
                $"🧾 Total Bills: {bills.Count}",
                $"💰 Total Revenue: ${bills.Sum(b => b.Amount):F2}",
                $"📈 Average Bill: ${(bills.Count > 0 ? bills.Average(b => b.Amount) : 0):F2}",
                $"⛓️ Blockchain Blocks: {blockchain.Chain.Count}",
                $"✅ Blockchain Valid: {blockchain.IsChainValid()}",
                $"🔐 Latest Block Hash: {blockchain.GetLatestBlock().Hash.Substring(0, 20)}..."
            };

            for (int i = 0; i < stats.Length; i++)
            {
                var statLabel = new Label
                {
                    Text = stats[i],
                    Font = new Font("Segoe UI", 12),
                    Location = new Point(30, 70 + i * 35),
                    Size = new Size(400, 25),
                    ForeColor = Color.FromArgb(25, 25, 112)
                };
                this.Controls.Add(statLabel);
            }
        }
    }

    // Blockchain Status Form
    public class BlockchainStatusForm : Form
    {
        private PatientManagementSystem patientSystem;

        public BlockchainStatusForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
            LoadStatus();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(600, 300);
            this.Text = "Blockchain Status - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var titleLabel = new Label
            {
                Text = "⛓️ Blockchain Status",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(300, 30),
                ForeColor = Color.FromArgb(244, 67, 54)
            };
            this.Controls.Add(titleLabel);
        }

        private void LoadStatus()
        {
            var blockchain = patientSystem.GetBlockchain();
            var isValid = blockchain.IsChainValid();

            var statusInfo = new[]
            {
                $"Total Blocks: {blockchain.Chain.Count}",
                $"Difficulty Level: {blockchain.Difficulty}",
                $"Chain Valid: {(isValid ? "✅ VALID" : "❌ INVALID")}",
                $"Latest Block Hash:",
                $"  {blockchain.GetLatestBlock().Hash}",
                $"Genesis Block Hash:",
                $"  {blockchain.Chain[0].Hash}"
            };

            for (int i = 0; i < statusInfo.Length; i++)
            {
                var infoLabel = new Label
                {
                    Text = statusInfo[i],
                    Font = new Font("Consolas", i == 3 || i == 5 ? 10 : 11),
                    Location = new Point(30, 70 + i * 25),
                    Size = new Size(520, 20),
                    ForeColor = isValid ? Color.FromArgb(76, 175, 80) : Color.FromArgb(244, 67, 54)
                };
                this.Controls.Add(infoLabel);
            }
        }
    }

    // Full Blockchain Form
    public class FullBlockchainForm : Form
    {
        private PatientManagementSystem patientSystem;
        private RichTextBox blockchainText;

        public FullBlockchainForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
            LoadFullBlockchain();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(900, 600);
            this.Text = "Full Blockchain - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;

            var titleLabel = new Label
            {
                Text = "🗂️ Complete Blockchain Data",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(300, 30)
            };
            this.Controls.Add(titleLabel);

            blockchainText = new RichTextBox
            {
                Location = new Point(20, 60),
                Size = new Size(840, 500),
                ReadOnly = true,
                Font = new Font("Consolas", 9),
                BackColor = Color.FromArgb(248, 249, 250)
            };
            this.Controls.Add(blockchainText);
        }

        private void LoadFullBlockchain()
        {
            var blockchain = patientSystem.GetBlockchain();
            var text = "=== FULL BLOCKCHAIN ===\n\n";

            foreach (var block in blockchain.Chain)
            {
                text += $"Block {block.Index}:\n";
                text += $"  Timestamp: {block.Timestamp}\n";
                text += $"  Previous Hash: {block.PreviousHash}\n";
                text += $"  Hash: {block.Hash}\n";
                text += $"  Nonce: {block.Nonce}\n";
                text += $"  Data: {(block.Data.Length > 100 ? block.Data.Substring(0, 100) + "..." : block.Data)}\n";
                text += new string('-', 80) + "\n\n";
            }

            blockchainText.Text = text;
        }
    }

    // Verify Integrity Form
    public class VerifyIntegrityForm : Form
    {
        private PatientManagementSystem patientSystem;

        public VerifyIntegrityForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
            VerifyIntegrity();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 250);
            this.Text = "Verify Blockchain Integrity - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var titleLabel = new Label
            {
                Text = "🔍 Blockchain Verification",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(300, 30)
            };
            this.Controls.Add(titleLabel);
        }

        private void VerifyIntegrity()
        {
            var blockchain = patientSystem.GetBlockchain();
            bool isValid = blockchain.IsChainValid();

            var resultLabel = new Label
            {
                Text = $"Blockchain Integrity: {(isValid ? "✅ VALID" : "❌ INVALID")}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(30, 70),
                Size = new Size(400, 30),
                ForeColor = isValid ? Color.FromArgb(76, 175, 80) : Color.FromArgb(244, 67, 54)
            };
            this.Controls.Add(resultLabel);

            var checks = isValid
                ? new[] { "✅ All blocks are properly linked", "✅ All hashes are correct", "✅ Data integrity maintained" }
                : new[] { "❌ Blockchain has been tampered with!", "❌ Hash validation failed", "❌ Data integrity compromised" };

            for (int i = 0; i < checks.Length; i++)
            {
                var checkLabel = new Label
                {
                    Text = checks[i],
                    Font = new Font("Segoe UI", 10),
                    Location = new Point(50, 110 + i * 25),
                    Size = new Size(350, 20),
                    ForeColor = isValid ? Color.FromArgb(76, 175, 80) : Color.FromArgb(244, 67, 54)
                };
                this.Controls.Add(checkLabel);
            }
        }
    }

    // Add Treatment Form
    public class AddTreatmentForm : Form
    {
        private PatientManagementSystem patientSystem;
        private ComboBox patientComboBox, doctorComboBox;
        private TextBox notesBox, reportPathBox;
        private Button browseButton, addButton, cancelButton;

        public AddTreatmentForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 350);
            this.Text = "Add Ongoing Treatment - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var titleLabel = new Label
            {
                Text = "📝 Add Ongoing Treatment",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(300, 30)
            };
            this.Controls.Add(titleLabel);

            int yOffset = 60;
            // Patient
            this.Controls.Add(new Label { Text = "Patient:", Location = new Point(20, yOffset), Size = new Size(100, 20) });
            patientComboBox = new ComboBox { Location = new Point(130, yOffset - 2), Size = new Size(320, 20), DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(patientComboBox);

            yOffset += 30;
            // Doctor
            this.Controls.Add(new Label { Text = "Doctor:", Location = new Point(20, yOffset), Size = new Size(100, 20) });
            doctorComboBox = new ComboBox { Location = new Point(130, yOffset - 2), Size = new Size(320, 20), DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(doctorComboBox);

            yOffset += 30;
            // Notes
            this.Controls.Add(new Label { Text = "Notes:", Location = new Point(20, yOffset), Size = new Size(100, 20) });
            notesBox = new TextBox { Location = new Point(130, yOffset - 2), Size = new Size(320, 60), Multiline = true };
            this.Controls.Add(notesBox);

            yOffset += 70;
            // Report Path
            this.Controls.Add(new Label { Text = "Report:", Location = new Point(20, yOffset), Size = new Size(100, 20) });
            reportPathBox = new TextBox { Location = new Point(130, yOffset - 2), Size = new Size(230, 20), ReadOnly = true };
            browseButton = new Button { Text = "Browse...", Location = new Point(370, yOffset - 3), Size = new Size(80, 22) };
            browseButton.Click += BrowseButton_Click;
            this.Controls.Add(reportPathBox);
            this.Controls.Add(browseButton);

            yOffset += 40;
            // Buttons
            addButton = new Button
            {
                Text = "Add Treatment",
                Location = new Point(250, yOffset),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(103, 58, 183),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            addButton.Click += AddButton_Click;
            this.Controls.Add(addButton);

            cancelButton = new Button
            {
                Text = "Cancel",
                Location = new Point(370, yOffset),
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
            patientComboBox.DataSource = patients.Select(p => new { Text = $"{p.FirstName} {p.LastName} (ID: {p.Id})", Value = p.Id }).ToList();
            patientComboBox.DisplayMember = "Text";
            patientComboBox.ValueMember = "Value";

            var doctors = patientSystem.GetDoctors();
            doctorComboBox.DataSource = doctors.Select(d => new { Text = $"Dr. {d.FirstName} {d.LastName} (ID: {d.Id})", Value = d.Id }).ToList();
            doctorComboBox.DisplayMember = "Text";
            doctorComboBox.ValueMember = "Value";
        }

        private void BrowseButton_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "All Files (*.*)|*.*|Text Files (*.txt)|*.txt|PDF Files (*.pdf)|*.pdf";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    reportPathBox.Text = ofd.FileName;
                }
            }
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (patientComboBox.SelectedValue == null || doctorComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select both a patient and a doctor.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                patientSystem.AddTreatment(
                    (int)patientComboBox.SelectedValue,
                    (int)doctorComboBox.SelectedValue,
                    notesBox.Text.Trim(),
                    reportPathBox.Text.Trim()
                );

                MessageBox.Show("Treatment added successfully to blockchain!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding treatment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // View Treatments Form
    public class ViewTreatmentsForm : Form
    {
        private PatientManagementSystem patientSystem;
        private DataGridView treatmentsGrid;
        private Button viewReportBtn;

        public ViewTreatmentsForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
            LoadTreatments();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1100, 600);
            this.Text = "View Treatments - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;

            var titleLabel = new Label
            {
                Text = "Ongoing Treatments (Stored on Blockchain)",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(450, 30)
            };
            this.Controls.Add(titleLabel);

            viewReportBtn = new Button
            {
                Text = "Open Attached Report",
                Location = new Point(880, 20),
                Size = new Size(180, 30),
                BackColor = Color.FromArgb(63, 81, 181),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            viewReportBtn.Click += ViewReportBtn_Click;
            this.Controls.Add(viewReportBtn);

            treatmentsGrid = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(1040, 480),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            this.Controls.Add(treatmentsGrid);
        }

        private void LoadTreatments()
        {
            var treatments = patientSystem.GetTreatments();
            var patients = patientSystem.GetPatients();
            var doctors = patientSystem.GetDoctors();

            var displayData = treatments.Select(t => new
            {
                TreatmentID = t.Id,
                PatientName = patients.FirstOrDefault(p => p.Id == t.PatientId)?.FirstName + " " + patients.FirstOrDefault(p => p.Id == t.PatientId)?.LastName,
                DoctorName = "Dr. " + doctors.FirstOrDefault(d => d.Id == t.DoctorId)?.LastName,
                Notes = t.Notes,
                HasReport = string.IsNullOrWhiteSpace(t.ReportFilePath) ? "No" : "Yes",
                ReportPath = t.ReportFilePath,
                Date = t.CreatedDate.ToString("yyyy-MM-dd HH:mm"),
                BlockchainHash = t.BlockchainHash
            }).ToList();

            treatmentsGrid.DataSource = displayData;

            // Format columns
            if (treatmentsGrid.Columns["BlockchainHash"] != null)
                treatmentsGrid.Columns["BlockchainHash"].Width = 200;
            if (treatmentsGrid.Columns["Notes"] != null)
                treatmentsGrid.Columns["Notes"].Width = 200;
            if (treatmentsGrid.Columns["ReportPath"] != null)
                treatmentsGrid.Columns["ReportPath"].Visible = false; // Internal referencing
        }

        private void ViewReportBtn_Click(object sender, EventArgs e)
        {
            if (treatmentsGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a treatment record first.", "Selection Needed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var rowIndex = treatmentsGrid.SelectedRows[0].Index;
            var path = treatmentsGrid.Rows[rowIndex].Cells["ReportPath"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(path))
            {
                MessageBox.Show("No report is attached to this treatment.", "No Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open report: {ex.Message}", "Error Opening File", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Patient Health Form
    public class PatientHealthForm : Form
    {
        private PatientManagementSystem patientSystem;
        private DataGridView reportsGrid;
        private TextBox reportPathBox;
        private Button browseButton, uploadButton;

        public PatientHealthForm(PatientManagementSystem system)
        {
            patientSystem = system;
            InitializeComponent();
            LoadReports();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1000, 600);
            this.Text = "My Health Score & Reports - Blockchain Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;

            var titleLabel = new Label
            {
                Text = "📈 My Health Score & Uploaded Reports",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(500, 30),
                ForeColor = Color.FromArgb(0, 150, 136)
            };
            this.Controls.Add(titleLabel);

            // Upload Section
            var uploadPanel = new Panel
            {
                Location = new Point(20, 70),
                Size = new Size(940, 80),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            this.Controls.Add(uploadPanel);

            var uploadLabel = new Label
            {
                Text = "Upload New Medical Report:",
                Location = new Point(15, 10),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            uploadPanel.Controls.Add(uploadLabel);

            reportPathBox = new TextBox
            {
                Location = new Point(15, 40),
                Size = new Size(500, 25),
                ReadOnly = true,
                Font = new Font("Segoe UI", 10)
            };
            uploadPanel.Controls.Add(reportPathBox);

            browseButton = new Button
            {
                Text = "Browse...",
                Location = new Point(530, 38),
                Size = new Size(100, 30),
                FlatStyle = FlatStyle.Flat
            };
            browseButton.Click += BrowseButton_Click;
            uploadPanel.Controls.Add(browseButton);

            uploadButton = new Button
            {
                Text = "Upload & Analyze",
                Location = new Point(650, 38),
                Size = new Size(150, 30),
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            uploadButton.Click += UploadButton_Click;
            uploadPanel.Controls.Add(uploadButton);

            // Grid Section
            var gridLabel = new Label
            {
                Text = "Past Reports & Health Scores:",
                Location = new Point(20, 170),
                Size = new Size(300, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            this.Controls.Add(gridLabel);

            reportsGrid = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(940, 340),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            };
            this.Controls.Add(reportsGrid);
        }

        private void BrowseButton_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "All Files (*.*)|*.*|Text Files (*.txt)|*.txt|PDF Files (*.pdf)|*.pdf";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    reportPathBox.Text = ofd.FileName;
                }
            }
        }

        private void UploadButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(reportPathBox.Text))
            {
                MessageBox.Show("Please select a file to upload.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (SessionContext.CurrentPatient == null)
            {
                MessageBox.Show("Error: You must be logged in as a patient to use this feature.", "Authentication Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Generate score and add report
                patientSystem.AddPatientReport(SessionContext.CurrentPatient.Id, reportPathBox.Text.Trim());
                MessageBox.Show("Report uploaded successfully! Your Health Score has been generated and securely saved to the blockchain.", "Analysis Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Clear the box and reload
                reportPathBox.Text = "";
                LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReports()
        {
            if (SessionContext.CurrentPatient == null) return;

            var allReports = patientSystem.GetPatientReports();
            var myReports = allReports.Where(r => r.PatientId == SessionContext.CurrentPatient.Id).ToList();

            var displayData = myReports.Select(r => new
            {
                Date = r.CreatedDate.ToString("yyyy-MM-dd HH:mm"),
                HealthScore = r.HealthScore,
                ScoreStatus = r.HealthScore >= 80 ? "🟢 Good" : (r.HealthScore >= 50 ? "🟡 Fair" : "🔴 Poor"),
                Suggestions = r.Suggestions,
                ReportPath = r.ReportFilePath,
                BlockchainHash = r.BlockchainHash
            }).ToList();

            reportsGrid.DataSource = displayData;

            // Format columns
            if (reportsGrid.Columns["Suggestions"] != null)
                reportsGrid.Columns["Suggestions"].Width = 350;
            if (reportsGrid.Columns["BlockchainHash"] != null)
                reportsGrid.Columns["BlockchainHash"].Width = 200;
            if (reportsGrid.Columns["ReportPath"] != null)
                reportsGrid.Columns["ReportPath"].Visible = false; // Hide path to declutter UI
            if (reportsGrid.Columns["HealthScore"] != null)
                reportsGrid.Columns["HealthScore"].Width = 100;
        }
    }
}