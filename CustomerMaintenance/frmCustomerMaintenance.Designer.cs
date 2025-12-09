namespace CustomerMaintenance;

partial class frmCustomerMaintenance
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        btnExit = new Button();
        btnAdd = new Button();
        dgvCustomers = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
        SuspendLayout();
        // 
        // btnExit
        // 
        btnExit.Location = new Point(987, 505);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(107, 38);
        btnExit.TabIndex = 1;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = true;
        btnExit.Click += btnExit_Click;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(23, 505);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(107, 38);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // dgvCustomers
        // 
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.AllowUserToDeleteRows = false;
        dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCustomers.Location = new Point(23, 56);
        dgvCustomers.Name = "dgvCustomers";
        dgvCustomers.ReadOnly = true;
        dgvCustomers.RowHeadersWidth = 62;
        dgvCustomers.RowTemplate.Height = 33;
        dgvCustomers.Size = new Size(1071, 411);
        dgvCustomers.TabIndex = 2;
        dgvCustomers.CellContentClick += dgvCustomers_CellContentClick;
        // 
        // frmCustomerMaintenance
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnExit;
        ClientSize = new Size(1118, 560);
        Controls.Add(dgvCustomers);
        Controls.Add(btnAdd);
        Controls.Add(btnExit);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Name = "frmCustomerMaintenance";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Customer Maintenance";
        Load += frmCustomerDisplay_Load;
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
        ResumeLayout(false);

    }

    #endregion
    private Button btnExit;
    private Button btnAdd;
    private DataGridView dgvCustomers;
}