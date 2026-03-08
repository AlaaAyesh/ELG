namespace ELG;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblCustomerName = new Label();
        txtCustomerName = new TextBox();
        lblExpireDate = new Label();
        txtExpireDate = new TextBox();
        lblMachineId = new Label();
        txtMachineId = new TextBox();
        btnGenerate = new Button();
        lblStatus = new Label();
        chkOpenFolder = new CheckBox();
        lblTheme = new Label();
        cmbTheme = new ComboBox();
        lblLanguage = new Label();
        cmbLanguage = new ComboBox();
        SuspendLayout();
        // 
        // lblTheme
        // 
        lblTheme.AutoSize = true;
        lblTheme.Font = new Font("Segoe UI", 9F);
        lblTheme.ForeColor = Color.FromArgb(180, 180, 180);
        lblTheme.Location = new Point(28, 8);
        lblTheme.Name = "lblTheme";
        lblTheme.Size = new Size(35, 15);
        lblTheme.TabIndex = 10;
        lblTheme.Text = "الثيم:";
        // 
        // cmbTheme
        // 
        cmbTheme.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTheme.Font = new Font("Segoe UI", 9F);
        cmbTheme.BackColor = Color.FromArgb(45, 45, 48);
        cmbTheme.ForeColor = Color.White;
        cmbTheme.FormattingEnabled = true;
        cmbTheme.Items.AddRange(new object[] { "غامق", "فاتح" });
        cmbTheme.Location = new Point(70, 5);
        cmbTheme.Name = "cmbTheme";
        cmbTheme.Size = new Size(80, 23);
        cmbTheme.TabIndex = 11;
        cmbTheme.SelectedIndexChanged += cmbTheme_SelectedIndexChanged;
        // 
        // lblLanguage
        // 
        lblLanguage.AutoSize = true;
        lblLanguage.Font = new Font("Segoe UI", 9F);
        lblLanguage.ForeColor = Color.FromArgb(180, 180, 180);
        lblLanguage.Location = new Point(168, 8);
        lblLanguage.Name = "lblLanguage";
        lblLanguage.Size = new Size(38, 15);
        lblLanguage.TabIndex = 12;
        lblLanguage.Text = "اللغة:";
        // 
        // cmbLanguage
        // 
        cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLanguage.Font = new Font("Segoe UI", 9F);
        cmbLanguage.BackColor = Color.FromArgb(45, 45, 48);
        cmbLanguage.ForeColor = Color.White;
        cmbLanguage.FormattingEnabled = true;
        cmbLanguage.Items.AddRange(new object[] { "العربية", "English" });
        cmbLanguage.Location = new Point(212, 5);
        cmbLanguage.Name = "cmbLanguage";
        cmbLanguage.Size = new Size(90, 23);
        cmbLanguage.TabIndex = 13;
        cmbLanguage.SelectedIndexChanged += cmbLanguage_SelectedIndexChanged;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 15F);
        lblTitle.ForeColor = Color.FromArgb(240, 240, 240);
        lblTitle.Location = new Point(28, 44);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(290, 28);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "ELG - Edary License Generator";
        // 
        // lblCustomerName
        // 
        lblCustomerName.AutoSize = true;
        lblCustomerName.Font = new Font("Segoe UI", 9.5F);
        lblCustomerName.ForeColor = Color.FromArgb(180, 180, 180);
        lblCustomerName.Location = new Point(28, 92);
        lblCustomerName.Name = "lblCustomerName";
        lblCustomerName.Size = new Size(67, 17);
        lblCustomerName.TabIndex = 1;
        lblCustomerName.Text = "اسم العميل:";
        // 
        // txtCustomerName
        // 
        txtCustomerName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtCustomerName.BackColor = Color.FromArgb(45, 45, 48);
        txtCustomerName.BorderStyle = BorderStyle.FixedSingle;
        txtCustomerName.Font = new Font("Segoe UI", 10F);
        txtCustomerName.ForeColor = Color.White;
        txtCustomerName.Location = new Point(28, 112);
        txtCustomerName.Name = "txtCustomerName";
        txtCustomerName.PlaceholderText = "أدخل اسم العميل";
        txtCustomerName.Size = new Size(344, 25);
        txtCustomerName.TabIndex = 2;
        // 
        // lblExpireDate
        // 
        lblExpireDate.AutoSize = true;
        lblExpireDate.Font = new Font("Segoe UI", 9.5F);
        lblExpireDate.ForeColor = Color.FromArgb(180, 180, 180);
        lblExpireDate.Location = new Point(28, 150);
        lblExpireDate.Name = "lblExpireDate";
        lblExpireDate.Size = new Size(107, 17);
        lblExpireDate.TabIndex = 3;
        lblExpireDate.Text = "تاريخ الانتهاء (YYYY-MM-DD):";
        // 
        // txtExpireDate
        // 
        txtExpireDate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtExpireDate.BackColor = Color.FromArgb(45, 45, 48);
        txtExpireDate.BorderStyle = BorderStyle.FixedSingle;
        txtExpireDate.Font = new Font("Segoe UI", 10F);
        txtExpireDate.ForeColor = Color.White;
        txtExpireDate.Location = new Point(28, 170);
        txtExpireDate.Name = "txtExpireDate";
        txtExpireDate.PlaceholderText = "2025-12-31";
        txtExpireDate.Size = new Size(344, 25);
        txtExpireDate.TabIndex = 4;
        // 
        // lblMachineId
        // 
        lblMachineId.AutoSize = true;
        lblMachineId.Font = new Font("Segoe UI", 9.5F);
        lblMachineId.ForeColor = Color.FromArgb(180, 180, 180);
        lblMachineId.Location = new Point(28, 208);
        lblMachineId.Name = "lblMachineId";
        lblMachineId.Size = new Size(186, 17);
        lblMachineId.TabIndex = 5;
        lblMachineId.Text = "Machine ID (من تطبيق الجهاز المستهدف):";
        // 
        // txtMachineId
        // 
        txtMachineId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtMachineId.BackColor = Color.FromArgb(45, 45, 48);
        txtMachineId.BorderStyle = BorderStyle.FixedSingle;
        txtMachineId.Font = new Font("Segoe UI", 10F);
        txtMachineId.ForeColor = Color.White;
        txtMachineId.Location = new Point(28, 228);
        txtMachineId.Multiline = true;
        txtMachineId.Name = "txtMachineId";
        txtMachineId.PlaceholderText = "الصق Machine ID من الجهاز المستهدف";
        txtMachineId.ScrollBars = ScrollBars.Vertical;
        txtMachineId.Size = new Size(344, 64);
        txtMachineId.TabIndex = 6;
        // 
        // btnGenerate
        // 
        btnGenerate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnGenerate.BackColor = Color.FromArgb(0, 122, 204);
        btnGenerate.Cursor = Cursors.Hand;
        btnGenerate.FlatAppearance.BorderSize = 0;
        btnGenerate.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 151, 251);
        btnGenerate.FlatStyle = FlatStyle.Flat;
        btnGenerate.Font = new Font("Segoe UI Semibold", 11F);
        btnGenerate.ForeColor = Color.White;
        btnGenerate.Location = new Point(28, 320);
        btnGenerate.Name = "btnGenerate";
        btnGenerate.Size = new Size(344, 44);
        btnGenerate.TabIndex = 7;
        btnGenerate.Text = "إنشاء الرخصة";
        btnGenerate.UseVisualStyleBackColor = false;
        btnGenerate.Click += btnGenerate_Click;
        // 
        // lblStatus
        // 
        lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoEllipsis = true;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.ForeColor = Color.FromArgb(140, 140, 140);
        lblStatus.Location = new Point(28, 378);
        lblStatus.Name = "lblStatus";
        lblStatus.Padding = new Padding(0, 4, 0, 0);
        lblStatus.Size = new Size(344, 52);
        lblStatus.TabIndex = 8;
        lblStatus.Text = "أدخل البيانات واضغط \"إنشاء الرخصة\"";
        lblStatus.UseMnemonic = false;
        // 
        // chkOpenFolder
        // 
        chkOpenFolder.AutoSize = true;
        chkOpenFolder.Checked = true;
        chkOpenFolder.CheckState = CheckState.Checked;
        chkOpenFolder.Cursor = Cursors.Hand;
        chkOpenFolder.Font = new Font("Segoe UI", 9F);
        chkOpenFolder.ForeColor = Color.FromArgb(180, 180, 180);
        chkOpenFolder.Location = new Point(28, 296);
        chkOpenFolder.Name = "chkOpenFolder";
        chkOpenFolder.Size = new Size(217, 19);
        chkOpenFolder.TabIndex = 9;
        chkOpenFolder.Text = "فتح مجلد الرخصة بعد الإنشاء";
        chkOpenFolder.UseVisualStyleBackColor = true;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(37, 37, 38);
        ClientSize = new Size(408, 458);
        Controls.Add(cmbLanguage);
        Controls.Add(lblLanguage);
        Controls.Add(cmbTheme);
        Controls.Add(lblTheme);
        Controls.Add(chkOpenFolder);
        Controls.Add(lblStatus);
        Controls.Add(btnGenerate);
        Controls.Add(txtMachineId);
        Controls.Add(lblMachineId);
        Controls.Add(txtExpireDate);
        Controls.Add(lblExpireDate);
        Controls.Add(txtCustomerName);
        Controls.Add(lblCustomerName);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = new Size(408, 458);
        Name = "MainForm";
        Padding = new Padding(4);
        RightToLeft = RightToLeft.No;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ELG";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblCustomerName;
    private TextBox txtCustomerName;
    private Label lblExpireDate;
    private TextBox txtExpireDate;
    private Label lblMachineId;
    private TextBox txtMachineId;
    private Button btnGenerate;
    private Label lblStatus;
    private CheckBox chkOpenFolder;
    private Label lblTheme;
    private ComboBox cmbTheme;
    private Label lblLanguage;
    private ComboBox cmbLanguage;
}
