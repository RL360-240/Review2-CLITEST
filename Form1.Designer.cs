namespace Review2
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.clientsTab = new System.Windows.Forms.TabPage();
            this.vehicleTabs = new System.Windows.Forms.TabPage();
            this.rentalsTab = new System.Windows.Forms.TabPage();
            this.clientNit = new System.Windows.Forms.TextBox();
            this.clientName = new System.Windows.Forms.TextBox();
            this.clientAddress = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.addClient = new System.Windows.Forms.Button();
            this.clientGView = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.clientsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clientGView)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.clientsTab);
            this.tabControl1.Controls.Add(this.vehicleTabs);
            this.tabControl1.Controls.Add(this.rentalsTab);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(802, 453);
            this.tabControl1.TabIndex = 0;
            // 
            // clientsTab
            // 
            this.clientsTab.Controls.Add(this.clientGView);
            this.clientsTab.Controls.Add(this.addClient);
            this.clientsTab.Controls.Add(this.label3);
            this.clientsTab.Controls.Add(this.label2);
            this.clientsTab.Controls.Add(this.label1);
            this.clientsTab.Controls.Add(this.clientAddress);
            this.clientsTab.Controls.Add(this.clientName);
            this.clientsTab.Controls.Add(this.clientNit);
            this.clientsTab.Location = new System.Drawing.Point(4, 25);
            this.clientsTab.Name = "clientsTab";
            this.clientsTab.Padding = new System.Windows.Forms.Padding(3);
            this.clientsTab.Size = new System.Drawing.Size(794, 424);
            this.clientsTab.TabIndex = 0;
            this.clientsTab.Text = "Clients";
            this.clientsTab.UseVisualStyleBackColor = true;
            // 
            // vehicleTabs
            // 
            this.vehicleTabs.Location = new System.Drawing.Point(4, 25);
            this.vehicleTabs.Name = "vehicleTabs";
            this.vehicleTabs.Padding = new System.Windows.Forms.Padding(3);
            this.vehicleTabs.Size = new System.Drawing.Size(794, 424);
            this.vehicleTabs.TabIndex = 1;
            this.vehicleTabs.Text = "Vehicles";
            this.vehicleTabs.UseVisualStyleBackColor = true;
            // 
            // rentalsTab
            // 
            this.rentalsTab.Location = new System.Drawing.Point(4, 25);
            this.rentalsTab.Name = "rentalsTab";
            this.rentalsTab.Size = new System.Drawing.Size(794, 424);
            this.rentalsTab.TabIndex = 2;
            this.rentalsTab.Text = "Rentals";
            this.rentalsTab.UseVisualStyleBackColor = true;
            // 
            // clientNit
            // 
            this.clientNit.Location = new System.Drawing.Point(80, 22);
            this.clientNit.Name = "clientNit";
            this.clientNit.Size = new System.Drawing.Size(149, 25);
            this.clientNit.TabIndex = 0;
            // 
            // clientName
            // 
            this.clientName.Location = new System.Drawing.Point(342, 22);
            this.clientName.Name = "clientName";
            this.clientName.Size = new System.Drawing.Size(149, 25);
            this.clientName.TabIndex = 1;
            // 
            // clientAddress
            // 
            this.clientAddress.Location = new System.Drawing.Point(618, 22);
            this.clientAddress.Name = "clientAddress";
            this.clientAddress.Size = new System.Drawing.Size(149, 25);
            this.clientAddress.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "NIT";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(283, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "Nombre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(550, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "Dirección";
            // 
            // addClient
            // 
            this.addClient.Location = new System.Drawing.Point(670, 72);
            this.addClient.Name = "addClient";
            this.addClient.Size = new System.Drawing.Size(97, 29);
            this.addClient.TabIndex = 6;
            this.addClient.Text = "Agregar";
            this.addClient.UseVisualStyleBackColor = true;
            this.addClient.Click += new System.EventHandler(this.addClient_Click);
            // 
            // clientGView
            // 
            this.clientGView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.clientGView.Location = new System.Drawing.Point(8, 107);
            this.clientGView.Name = "clientGView";
            this.clientGView.RowHeadersWidth = 51;
            this.clientGView.RowTemplate.Height = 27;
            this.clientGView.Size = new System.Drawing.Size(776, 306);
            this.clientGView.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.clientsTab.ResumeLayout(false);
            this.clientsTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clientGView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage clientsTab;
        private System.Windows.Forms.TabPage vehicleTabs;
        private System.Windows.Forms.TabPage rentalsTab;
        private System.Windows.Forms.TextBox clientNit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox clientAddress;
        private System.Windows.Forms.TextBox clientName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button addClient;
        private System.Windows.Forms.DataGridView clientGView;
    }
}

