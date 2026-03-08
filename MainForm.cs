using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ELG;

public partial class MainForm : Form
{
    private bool _isDarkTheme = true;
    private bool _isArabic = true;
    private bool _suppressEvents;

    public MainForm()
    {
        InitializeComponent();
        DoubleBuffered = true;
        TryApplyWindowIcon();

        // Default selections
        _suppressEvents = true;
        cmbTheme.SelectedIndex = 0;
        cmbLanguage.SelectedIndex = 0;
        LoadSettings();
        _suppressEvents = false;

        _isDarkTheme = cmbTheme.SelectedIndex == 0;
        _isArabic = cmbLanguage.SelectedIndex == 0;

        UpdateThemeComboItems();
        ApplyLanguage();
        ApplyTheme();

        txtExpireDate.Text = DateTime.Now.AddYears(1).ToString("yyyy-MM-dd");
    }

    private void TryApplyWindowIcon()
    {
        try
        {
            using var stream = typeof(MainForm).Assembly.GetManifestResourceStream("ELG.image.elg.ico");
            if (stream != null)
                Icon = new Icon(stream);
        }
        catch { }
    }

    private void LoadSettings()
    {
        try
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ELG", "settings.txt");
            if (File.Exists(path))
            {
                var lines = File.ReadAllLines(path);
                if (lines.Length >= 2)
                {
                    _suppressEvents = true;
                    cmbTheme.SelectedIndex = lines[0] == "1" ? 1 : 0;
                    cmbLanguage.SelectedIndex = lines[1] == "1" ? 1 : 0;
                    _suppressEvents = false;
                }
            }
        }
        catch
        {
            _suppressEvents = false;
        }
    }

    private void SaveSettings()
    {
        try
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ELG");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, "settings.txt");
            File.WriteAllText(path, $"{cmbTheme.SelectedIndex}\n{cmbLanguage.SelectedIndex}");
        }
        catch { }
    }

    private void cmbTheme_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressEvents) return;

        _isDarkTheme = cmbTheme.SelectedIndex == 0;
        ApplyTheme();
        SaveSettings();
    }

    private void cmbLanguage_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressEvents) return;

        _isArabic = cmbLanguage.SelectedIndex == 0;
        UpdateThemeComboItems();
        ApplyLanguage();
        ApplyTheme();
        SaveSettings();
    }

    private void UpdateThemeComboItems()
    {
        var idx = cmbTheme.SelectedIndex;

        _suppressEvents = true;
        cmbTheme.Items.Clear();
        if (_isArabic)
        {
            cmbTheme.Items.AddRange(new object[] { "غامق", "فاتح" });
        }
        else
        {
            cmbTheme.Items.AddRange(new object[] { "Dark", "Light" });
        }
        cmbTheme.SelectedIndex = idx < 0 ? 0 : Math.Min(idx, cmbTheme.Items.Count - 1);
        _suppressEvents = false;
    }

    private void ApplyTheme()
    {
        if (_isDarkTheme)
        {
            BackColor = Color.FromArgb(37, 37, 38);
            lblTitle.ForeColor = Color.FromArgb(240, 240, 240);
            lblCustomerName.ForeColor = Color.FromArgb(180, 180, 180);
            lblExpireDate.ForeColor = Color.FromArgb(180, 180, 180);
            lblMachineId.ForeColor = Color.FromArgb(180, 180, 180);
            lblTheme.ForeColor = Color.FromArgb(180, 180, 180);
            lblLanguage.ForeColor = Color.FromArgb(180, 180, 180);
            chkOpenFolder.ForeColor = Color.FromArgb(180, 180, 180);
            lblStatus.ForeColor = Color.FromArgb(140, 140, 140);
            txtCustomerName.BackColor = Color.FromArgb(45, 45, 48);
            txtCustomerName.ForeColor = Color.White;
            txtExpireDate.BackColor = Color.FromArgb(45, 45, 48);
            txtExpireDate.ForeColor = Color.White;
            txtMachineId.BackColor = Color.FromArgb(45, 45, 48);
            txtMachineId.ForeColor = Color.White;
            cmbTheme.BackColor = Color.FromArgb(45, 45, 48);
            cmbTheme.ForeColor = Color.White;
            cmbLanguage.BackColor = Color.FromArgb(45, 45, 48);
            cmbLanguage.ForeColor = Color.White;
        }
        else
        {
            BackColor = Color.FromArgb(243, 243, 243);
            lblTitle.ForeColor = Color.FromArgb(33, 33, 33);
            lblCustomerName.ForeColor = Color.FromArgb(66, 66, 66);
            lblExpireDate.ForeColor = Color.FromArgb(66, 66, 66);
            lblMachineId.ForeColor = Color.FromArgb(66, 66, 66);
            lblTheme.ForeColor = Color.FromArgb(66, 66, 66);
            lblLanguage.ForeColor = Color.FromArgb(66, 66, 66);
            chkOpenFolder.ForeColor = Color.FromArgb(66, 66, 66);
            lblStatus.ForeColor = Color.FromArgb(97, 97, 97);
            txtCustomerName.BackColor = Color.White;
            txtCustomerName.ForeColor = Color.Black;
            txtExpireDate.BackColor = Color.White;
            txtExpireDate.ForeColor = Color.Black;
            txtMachineId.BackColor = Color.White;
            txtMachineId.ForeColor = Color.Black;
            cmbTheme.BackColor = Color.White;
            cmbTheme.ForeColor = Color.Black;
            cmbLanguage.BackColor = Color.White;
            cmbLanguage.ForeColor = Color.Black;
        }
    }

    private void ApplyLanguage()
    {
        RightToLeft = _isArabic ? RightToLeft.Yes : RightToLeft.No;
        RightToLeftLayout = _isArabic;

        lblTheme.Text = _isArabic ? "الثيم:" : "Theme:";
        lblLanguage.Text = _isArabic ? "اللغة:" : "Language:";
        lblTitle.Text = "ELG - Edary License Generator";
        lblCustomerName.Text = _isArabic ? "اسم العميل:" : "Customer Name:";
        lblExpireDate.Text = _isArabic ? "تاريخ الانتهاء (YYYY-MM-DD):" : "Expiration Date (YYYY-MM-DD):";
        lblMachineId.Text = _isArabic ? "Machine ID (من تطبيق الجهاز المستهدف):" : "Machine ID (from target device app):";
        txtCustomerName.PlaceholderText = _isArabic ? "أدخل اسم العميل" : "Enter customer name";
        txtExpireDate.PlaceholderText = "2025-12-31";
        txtMachineId.PlaceholderText = _isArabic ? "الصق Machine ID من الجهاز المستهدف" : "Paste Machine ID from target device";
        chkOpenFolder.Text = _isArabic ? "فتح مجلد الرخصة بعد الإنشاء" : "Open license folder after creation";
        btnGenerate.Text = _isArabic ? "إنشاء الرخصة" : "Generate License";
        lblStatus.Text = _isArabic ? "أدخل البيانات واضغط \"إنشاء الرخصة\"" : "Enter the data and click \"Generate License\"";
        Text = "ELG - Edary License Generator";
    }

    private void btnGenerate_Click(object sender, EventArgs e)
    {
        var customerName = txtCustomerName.Text?.Trim() ?? "";
        var expireDate = txtExpireDate.Text?.Trim() ?? "";
        var machineId = txtMachineId.Text?.Trim() ?? "";

        if (string.IsNullOrEmpty(customerName))
        {
            ShowError(_isArabic ? "يرجى إدخال اسم العميل" : "Please enter customer name");
            txtCustomerName.Focus();
            return;
        }
        if (string.IsNullOrEmpty(expireDate))
        {
            ShowError(_isArabic ? "يرجى إدخال تاريخ الانتهاء (YYYY-MM-DD)" : "Please enter expiration date (YYYY-MM-DD)");
            txtExpireDate.Focus();
            return;
        }
        if (string.IsNullOrEmpty(machineId))
        {
            ShowError(_isArabic ? "يرجى إدخال Machine ID من الجهاز المستهدف" : "Please enter Machine ID from target device");
            txtMachineId.Focus();
            return;
        }

        var userFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var privateKeyPath = Path.Combine(userFolder, "private_key.pem");
        if (!File.Exists(privateKeyPath))
            privateKeyPath = Path.Combine(Environment.CurrentDirectory, "private_key.pem");

        if (!File.Exists(privateKeyPath))
        {
            var msg = _isArabic
                ? $"لم يتم العثور على private_key.pem\n\nتم البحث في:\n{userFolder}\n{Environment.CurrentDirectory}"
                : $"private_key.pem not found.\n\nSearched in:\n{userFolder}\n{Environment.CurrentDirectory}";
            ShowError(msg);
            return;
        }

        try
        {
            var payload = $"{customerName}|{machineId}|{expireDate}";
            var privateKeyPem = File.ReadAllText(privateKeyPath);
            var payloadBytes = Encoding.UTF8.GetBytes(payload);

            using var rsa = RSA.Create();
            rsa.ImportFromPem(privateKeyPem);
            var signatureBytes = rsa.SignData(payloadBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            var signatureBase64 = Convert.ToBase64String(signatureBytes);

            var license = new LicenseData
            {
                CustomerName = customerName,
                MachineId = machineId,
                ExpireDate = expireDate,
                Signature = signatureBase64
            };

            var json = JsonSerializer.Serialize(license, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            });

            var outputDir = Path.Combine(Environment.CurrentDirectory, "licenses");
            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);
            var safeName = string.Join("_", customerName.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries)).Trim();
            if (string.IsNullOrEmpty(safeName)) safeName = "license";
            var outputPath = Path.Combine(outputDir, $"{safeName}.license.key");
            File.WriteAllText(outputPath, json);

            var fullPath = Path.GetFullPath(outputPath);
            lblStatus.Text = (_isArabic ? "تم إنشاء الرخصة بنجاح!\n" : "License created successfully!\n") + fullPath;
            lblStatus.ForeColor = Color.FromArgb(76, 175, 80);

            if (chkOpenFolder.Checked)
            {
                try
                {
                    System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{fullPath}\"");
                }
                catch { }
            }
        }
        catch (Exception ex)
        {
            ShowError((_isArabic ? "خطأ: " : "Error: ") + ex.Message);
        }
    }

    private void ShowError(string message)
    {
        lblStatus.Text = message;
        lblStatus.ForeColor = Color.FromArgb(244, 67, 54);
        MessageBox.Show(message, _isArabic ? "خطأ" : "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    sealed class LicenseData
    {
        [JsonPropertyName("customerName")]
        public string CustomerName { get; set; } = "";

        [JsonPropertyName("machineId")]
        public string MachineId { get; set; } = "";

        [JsonPropertyName("expireDate")]
        public string ExpireDate { get; set; } = "";

        [JsonPropertyName("signature")]
        public string Signature { get; set; } = "";
    }
}
