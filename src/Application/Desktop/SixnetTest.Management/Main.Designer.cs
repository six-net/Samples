// "Company © 2025. All rights reserved."

namespace SixnetTest.Management
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            spc_main = new SplitContainer();
            tabc_main = new TabControl();
            tabp_install = new TabPage();
            tabc_records = new TabControl();
            tabc_records_page_new_records = new TabPage();
            dgv_records = new DataGridView();
            RecordId = new DataGridViewTextBoxColumn();
            AppVersion = new DataGridViewTextBoxColumn();
            Note = new DataGridViewTextBoxColumn();
            tabc_records_page_history_records = new TabPage();
            dgv_history_records = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Version = new DataGridViewTextBoxColumn();
            CurrentAppVersion = new DataGridViewTextBoxColumn();
            Description = new DataGridViewTextBoxColumn();
            ProcessDate = new DataGridViewTextBoxColumn();
            UpdateDate = new DataGridViewTextBoxColumn();
            ExecutionCount = new DataGridViewTextBoxColumn();
            Operation = new DataGridViewButtonColumn();
            label_server_info = new Label();
            btn_edit_datasource = new Button();
            btn_add_datasource = new Button();
            txtbox_current = new TextBox();
            btn_delete = new Button();
            btn_install = new Button();
            label2 = new Label();
            combox_versions = new ComboBox();
            label3 = new Label();
            combox_datasource = new ComboBox();
            label1 = new Label();
            tab_license = new TabPage();
            rtxt_license = new RichTextBox();
            btn_resolve_license_code = new Button();
            btn_create_license = new Button();
            groupBox1 = new GroupBox();
            rtx_device_code = new RichTextBox();
            label10 = new Label();
            dtp_license_notice_date = new DateTimePicker();
            dtp_license_exp_date = new DateTimePicker();
            dtp_license_start_date = new DateTimePicker();
            combox_license_validate_method = new ComboBox();
            combox_license_type = new ComboBox();
            label9 = new Label();
            label6 = new Label();
            label5 = new Label();
            label8 = new Label();
            txt_app_name = new TextBox();
            label7 = new Label();
            label4 = new Label();
            tab_util = new TabPage();
            btn_create_rsa_key = new Button();
            rtxtbox_message = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)spc_main).BeginInit();
            spc_main.Panel1.SuspendLayout();
            spc_main.Panel2.SuspendLayout();
            spc_main.SuspendLayout();
            tabc_main.SuspendLayout();
            tabp_install.SuspendLayout();
            tabc_records.SuspendLayout();
            tabc_records_page_new_records.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_records).BeginInit();
            tabc_records_page_history_records.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_history_records).BeginInit();
            tab_license.SuspendLayout();
            groupBox1.SuspendLayout();
            tab_util.SuspendLayout();
            SuspendLayout();
            // 
            // spc_main
            // 
            spc_main.Dock = DockStyle.Fill;
            spc_main.Location = new Point(0, 0);
            spc_main.Name = "spc_main";
            spc_main.Orientation = Orientation.Horizontal;
            // 
            // spc_main.Panel1
            // 
            spc_main.Panel1.Controls.Add(tabc_main);
            // 
            // spc_main.Panel2
            // 
            spc_main.Panel2.Controls.Add(rtxtbox_message);
            spc_main.Size = new Size(1026, 698);
            spc_main.SplitterDistance = 432;
            spc_main.TabIndex = 0;
            // 
            // tabc_main
            // 
            tabc_main.Controls.Add(tabp_install);
            tabc_main.Controls.Add(tab_license);
            tabc_main.Controls.Add(tab_util);
            tabc_main.Dock = DockStyle.Fill;
            tabc_main.Location = new Point(0, 0);
            tabc_main.Name = "tabc_main";
            tabc_main.SelectedIndex = 0;
            tabc_main.Size = new Size(1026, 432);
            tabc_main.TabIndex = 0;
            // 
            // tabp_install
            // 
            tabp_install.Controls.Add(tabc_records);
            tabp_install.Controls.Add(label_server_info);
            tabp_install.Controls.Add(btn_edit_datasource);
            tabp_install.Controls.Add(btn_add_datasource);
            tabp_install.Controls.Add(txtbox_current);
            tabp_install.Controls.Add(btn_delete);
            tabp_install.Controls.Add(btn_install);
            tabp_install.Controls.Add(label2);
            tabp_install.Controls.Add(combox_versions);
            tabp_install.Controls.Add(label3);
            tabp_install.Controls.Add(combox_datasource);
            tabp_install.Controls.Add(label1);
            tabp_install.Location = new Point(4, 26);
            tabp_install.Name = "tabp_install";
            tabp_install.Padding = new Padding(3);
            tabp_install.Size = new Size(1018, 402);
            tabp_install.TabIndex = 0;
            tabp_install.Text = "安装/更新";
            tabp_install.UseVisualStyleBackColor = true;
            // 
            // tabc_records
            // 
            tabc_records.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabc_records.Controls.Add(tabc_records_page_new_records);
            tabc_records.Controls.Add(tabc_records_page_history_records);
            tabc_records.Location = new Point(3, 99);
            tabc_records.Name = "tabc_records";
            tabc_records.SelectedIndex = 0;
            tabc_records.Size = new Size(1015, 300);
            tabc_records.TabIndex = 9;
            // 
            // tabc_records_page_new_records
            // 
            tabc_records_page_new_records.Controls.Add(dgv_records);
            tabc_records_page_new_records.Location = new Point(4, 26);
            tabc_records_page_new_records.Name = "tabc_records_page_new_records";
            tabc_records_page_new_records.Padding = new Padding(3);
            tabc_records_page_new_records.Size = new Size(1007, 270);
            tabc_records_page_new_records.TabIndex = 0;
            tabc_records_page_new_records.Text = "待更新记录";
            tabc_records_page_new_records.UseVisualStyleBackColor = true;
            // 
            // dgv_records
            // 
            dgv_records.AllowUserToAddRows = false;
            dgv_records.AllowUserToDeleteRows = false;
            dgv_records.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_records.BackgroundColor = Color.White;
            dgv_records.BorderStyle = BorderStyle.None;
            dgv_records.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_records.Columns.AddRange(new DataGridViewColumn[] { RecordId, AppVersion, Note });
            dgv_records.Dock = DockStyle.Fill;
            dgv_records.Location = new Point(3, 3);
            dgv_records.Name = "dgv_records";
            dgv_records.ReadOnly = true;
            dgv_records.RowHeadersVisible = false;
            dgv_records.Size = new Size(1001, 264);
            dgv_records.TabIndex = 1;
            // 
            // RecordId
            // 
            RecordId.DataPropertyName = "Id";
            RecordId.HeaderText = "记录编号";
            RecordId.Name = "RecordId";
            RecordId.ReadOnly = true;
            // 
            // AppVersion
            // 
            AppVersion.DataPropertyName = "Version";
            AppVersion.HeaderText = "记录版本";
            AppVersion.Name = "AppVersion";
            AppVersion.ReadOnly = true;
            // 
            // Note
            // 
            Note.DataPropertyName = "Note";
            Note.HeaderText = "描述";
            Note.Name = "Note";
            Note.ReadOnly = true;
            // 
            // tabc_records_page_history_records
            // 
            tabc_records_page_history_records.Controls.Add(dgv_history_records);
            tabc_records_page_history_records.Location = new Point(4, 26);
            tabc_records_page_history_records.Name = "tabc_records_page_history_records";
            tabc_records_page_history_records.Padding = new Padding(3);
            tabc_records_page_history_records.Size = new Size(1007, 270);
            tabc_records_page_history_records.TabIndex = 1;
            tabc_records_page_history_records.Text = "已更新记录";
            tabc_records_page_history_records.UseVisualStyleBackColor = true;
            // 
            // dgv_history_records
            // 
            dgv_history_records.AllowUserToAddRows = false;
            dgv_history_records.AllowUserToDeleteRows = false;
            dgv_history_records.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_history_records.BackgroundColor = Color.White;
            dgv_history_records.BorderStyle = BorderStyle.None;
            dgv_history_records.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_history_records.Columns.AddRange(new DataGridViewColumn[] { Id, Version, CurrentAppVersion, Description, ProcessDate, UpdateDate, ExecutionCount, Operation });
            dgv_history_records.Dock = DockStyle.Fill;
            dgv_history_records.Location = new Point(3, 3);
            dgv_history_records.Name = "dgv_history_records";
            dgv_history_records.ReadOnly = true;
            dgv_history_records.RowHeadersVisible = false;
            dgv_history_records.Size = new Size(1001, 264);
            dgv_history_records.TabIndex = 0;
            dgv_history_records.CellContentClick += dgv_history_records_CellContentClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "记录编号";
            Id.Name = "Id";
            Id.ReadOnly = true;
            // 
            // Version
            // 
            Version.DataPropertyName = "RecordAppVersion";
            Version.HeaderText = "记录版本";
            Version.Name = "Version";
            Version.ReadOnly = true;
            // 
            // CurrentAppVersion
            // 
            CurrentAppVersion.DataPropertyName = "CurrentAppVersion";
            CurrentAppVersion.HeaderText = "程序版本";
            CurrentAppVersion.Name = "CurrentAppVersion";
            CurrentAppVersion.ReadOnly = true;
            // 
            // Description
            // 
            Description.DataPropertyName = "Note";
            Description.HeaderText = "描述";
            Description.Name = "Description";
            Description.ReadOnly = true;
            // 
            // ProcessDate
            // 
            ProcessDate.DataPropertyName = "CreateDate";
            dataGridViewCellStyle1.Format = "F";
            dataGridViewCellStyle1.NullValue = null;
            ProcessDate.DefaultCellStyle = dataGridViewCellStyle1;
            ProcessDate.HeaderText = "初次更新时间";
            ProcessDate.Name = "ProcessDate";
            ProcessDate.ReadOnly = true;
            // 
            // UpdateDate
            // 
            UpdateDate.DataPropertyName = "UpdateDate";
            dataGridViewCellStyle2.Format = "F";
            dataGridViewCellStyle2.NullValue = null;
            UpdateDate.DefaultCellStyle = dataGridViewCellStyle2;
            UpdateDate.HeaderText = "最近更新时间";
            UpdateDate.Name = "UpdateDate";
            UpdateDate.ReadOnly = true;
            // 
            // ExecutionCount
            // 
            ExecutionCount.DataPropertyName = "ExecuteCount";
            ExecutionCount.HeaderText = "更新次数";
            ExecutionCount.Name = "ExecutionCount";
            ExecutionCount.ReadOnly = true;
            // 
            // Operation
            // 
            Operation.HeaderText = "操作";
            Operation.Name = "Operation";
            Operation.ReadOnly = true;
            Operation.Text = "重新执行";
            Operation.UseColumnTextForButtonValue = true;
            // 
            // label_server_info
            // 
            label_server_info.AutoSize = true;
            label_server_info.Location = new Point(80, 37);
            label_server_info.Name = "label_server_info";
            label_server_info.Size = new Size(0, 17);
            label_server_info.TabIndex = 8;
            // 
            // btn_edit_datasource
            // 
            btn_edit_datasource.Location = new Point(379, 9);
            btn_edit_datasource.Name = "btn_edit_datasource";
            btn_edit_datasource.Size = new Size(44, 25);
            btn_edit_datasource.TabIndex = 6;
            btn_edit_datasource.Text = "编辑";
            btn_edit_datasource.UseVisualStyleBackColor = true;
            btn_edit_datasource.Click += btn_edit_datasource_Click;
            // 
            // btn_add_datasource
            // 
            btn_add_datasource.Location = new Point(328, 9);
            btn_add_datasource.Name = "btn_add_datasource";
            btn_add_datasource.Size = new Size(45, 25);
            btn_add_datasource.TabIndex = 6;
            btn_add_datasource.Text = "添加";
            btn_add_datasource.UseVisualStyleBackColor = true;
            btn_add_datasource.Click += btn_add_datasource_Click;
            // 
            // txtbox_current
            // 
            txtbox_current.BackColor = Color.White;
            txtbox_current.Location = new Point(501, 12);
            txtbox_current.Name = "txtbox_current";
            txtbox_current.ReadOnly = true;
            txtbox_current.Size = new Size(242, 23);
            txtbox_current.TabIndex = 5;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(749, 12);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(95, 23);
            btn_delete.TabIndex = 4;
            btn_delete.Text = "删除当前程序";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Visible = false;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_install
            // 
            btn_install.Location = new Point(328, 57);
            btn_install.Name = "btn_install";
            btn_install.Size = new Size(95, 25);
            btn_install.TabIndex = 4;
            btn_install.Text = "安装目标版本";
            btn_install.UseVisualStyleBackColor = true;
            btn_install.Click += btn_install_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(438, 15);
            label2.Name = "label2";
            label2.Size = new Size(68, 17);
            label2.TabIndex = 2;
            label2.Text = "当前版本：";
            // 
            // combox_versions
            // 
            combox_versions.DropDownStyle = ComboBoxStyle.DropDownList;
            combox_versions.DropDownWidth = 150;
            combox_versions.FormattingEnabled = true;
            combox_versions.Location = new Point(80, 57);
            combox_versions.Name = "combox_versions";
            combox_versions.Size = new Size(242, 25);
            combox_versions.TabIndex = 1;
            combox_versions.SelectedIndexChanged += combox_versions_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 60);
            label3.Name = "label3";
            label3.Size = new Size(68, 17);
            label3.TabIndex = 0;
            label3.Text = "目标版本：";
            // 
            // combox_datasource
            // 
            combox_datasource.BackColor = SystemColors.Window;
            combox_datasource.DropDownStyle = ComboBoxStyle.DropDownList;
            combox_datasource.DropDownWidth = 150;
            combox_datasource.FormattingEnabled = true;
            combox_datasource.Location = new Point(80, 9);
            combox_datasource.Name = "combox_datasource";
            combox_datasource.Size = new Size(242, 25);
            combox_datasource.TabIndex = 1;
            combox_datasource.SelectedIndexChanged += combox_datasource_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 12);
            label1.Name = "label1";
            label1.Size = new Size(56, 17);
            label1.TabIndex = 0;
            label1.Text = "数据源：";
            // 
            // tab_license
            // 
            tab_license.Controls.Add(rtxt_license);
            tab_license.Controls.Add(btn_resolve_license_code);
            tab_license.Controls.Add(btn_create_license);
            tab_license.Controls.Add(groupBox1);
            tab_license.Location = new Point(4, 26);
            tab_license.Name = "tab_license";
            tab_license.Padding = new Padding(3);
            tab_license.Size = new Size(1018, 402);
            tab_license.TabIndex = 1;
            tab_license.Text = "认证授权";
            tab_license.UseVisualStyleBackColor = true;
            // 
            // rtxt_license
            // 
            rtxt_license.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtxt_license.Location = new Point(816, 3);
            rtxt_license.Name = "rtxt_license";
            rtxt_license.Size = new Size(199, 396);
            rtxt_license.TabIndex = 2;
            rtxt_license.Text = "";
            // 
            // btn_resolve_license_code
            // 
            btn_resolve_license_code.Location = new Point(718, 217);
            btn_resolve_license_code.Name = "btn_resolve_license_code";
            btn_resolve_license_code.Size = new Size(92, 32);
            btn_resolve_license_code.TabIndex = 1;
            btn_resolve_license_code.Text = "<<解析证书";
            btn_resolve_license_code.UseVisualStyleBackColor = true;
            btn_resolve_license_code.Click += btn_resolve_license_code_Click;
            // 
            // btn_create_license
            // 
            btn_create_license.Location = new Point(718, 147);
            btn_create_license.Name = "btn_create_license";
            btn_create_license.Size = new Size(92, 32);
            btn_create_license.TabIndex = 1;
            btn_create_license.Text = "生成证书>>";
            btn_create_license.UseVisualStyleBackColor = true;
            btn_create_license.Click += btn_create_license_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBox1.Controls.Add(rtx_device_code);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(dtp_license_notice_date);
            groupBox1.Controls.Add(dtp_license_exp_date);
            groupBox1.Controls.Add(dtp_license_start_date);
            groupBox1.Controls.Add(combox_license_validate_method);
            groupBox1.Controls.Add(combox_license_type);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txt_app_name);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(709, 396);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "证书信息";
            // 
            // rtx_device_code
            // 
            rtx_device_code.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            rtx_device_code.Location = new Point(6, 119);
            rtx_device_code.Name = "rtx_device_code";
            rtx_device_code.Size = new Size(690, 271);
            rtx_device_code.TabIndex = 7;
            rtx_device_code.Text = "";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 99);
            label10.Name = "label10";
            label10.Size = new Size(172, 17);
            label10.TabIndex = 6;
            label10.Text = "设备标识(一行代表一台设备)：";
            // 
            // dtp_license_notice_date
            // 
            dtp_license_notice_date.Location = new Point(535, 63);
            dtp_license_notice_date.Name = "dtp_license_notice_date";
            dtp_license_notice_date.Size = new Size(161, 23);
            dtp_license_notice_date.TabIndex = 5;
            // 
            // dtp_license_exp_date
            // 
            dtp_license_exp_date.Location = new Point(307, 62);
            dtp_license_exp_date.Name = "dtp_license_exp_date";
            dtp_license_exp_date.Size = new Size(161, 23);
            dtp_license_exp_date.TabIndex = 5;
            // 
            // dtp_license_start_date
            // 
            dtp_license_start_date.Location = new Point(68, 63);
            dtp_license_start_date.Name = "dtp_license_start_date";
            dtp_license_start_date.Size = new Size(161, 23);
            dtp_license_start_date.TabIndex = 5;
            // 
            // combox_license_validate_method
            // 
            combox_license_validate_method.FormattingEnabled = true;
            combox_license_validate_method.Location = new Point(535, 25);
            combox_license_validate_method.Name = "combox_license_validate_method";
            combox_license_validate_method.Size = new Size(161, 25);
            combox_license_validate_method.TabIndex = 3;
            // 
            // combox_license_type
            // 
            combox_license_type.FormattingEnabled = true;
            combox_license_type.Location = new Point(307, 25);
            combox_license_type.Name = "combox_license_type";
            combox_license_type.Size = new Size(161, 25);
            combox_license_type.TabIndex = 3;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(474, 67);
            label9.Name = "label9";
            label9.Size = new Size(68, 17);
            label9.TabIndex = 0;
            label9.Text = "提醒时间：";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(474, 31);
            label6.Name = "label6";
            label6.Size = new Size(68, 17);
            label6.TabIndex = 2;
            label6.Text = "校验方式：";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(245, 31);
            label5.Name = "label5";
            label5.Size = new Size(68, 17);
            label5.TabIndex = 2;
            label5.Text = "证书类型：";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(245, 67);
            label8.Name = "label8";
            label8.Size = new Size(68, 17);
            label8.TabIndex = 0;
            label8.Text = "过期时间：";
            // 
            // txt_app_name
            // 
            txt_app_name.Location = new Point(68, 25);
            txt_app_name.Name = "txt_app_name";
            txt_app_name.Size = new Size(161, 23);
            txt_app_name.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 67);
            label7.Name = "label7";
            label7.Size = new Size(68, 17);
            label7.TabIndex = 0;
            label7.Text = "生效时间：";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 31);
            label4.Name = "label4";
            label4.Size = new Size(68, 17);
            label4.TabIndex = 0;
            label4.Text = "应用名称：";
            // 
            // tab_util
            // 
            tab_util.Controls.Add(btn_create_rsa_key);
            tab_util.Location = new Point(4, 26);
            tab_util.Name = "tab_util";
            tab_util.Padding = new Padding(3);
            tab_util.Size = new Size(1018, 402);
            tab_util.TabIndex = 2;
            tab_util.Text = "辅助工具";
            tab_util.UseVisualStyleBackColor = true;
            // 
            // btn_create_rsa_key
            // 
            btn_create_rsa_key.Location = new Point(8, 6);
            btn_create_rsa_key.Name = "btn_create_rsa_key";
            btn_create_rsa_key.Size = new Size(92, 30);
            btn_create_rsa_key.TabIndex = 0;
            btn_create_rsa_key.Text = "生成RSA密钥";
            btn_create_rsa_key.UseVisualStyleBackColor = true;
            btn_create_rsa_key.Click += btn_create_rsa_key_Click;
            // 
            // rtxtbox_message
            // 
            rtxtbox_message.Dock = DockStyle.Fill;
            rtxtbox_message.Location = new Point(0, 0);
            rtxtbox_message.Name = "rtxtbox_message";
            rtxtbox_message.Size = new Size(1026, 262);
            rtxtbox_message.TabIndex = 0;
            rtxtbox_message.Text = "";
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1026, 698);
            Controls.Add(spc_main);
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sixnet程序维护工具";
            FormClosed += Main_FormClosed;
            spc_main.Panel1.ResumeLayout(false);
            spc_main.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)spc_main).EndInit();
            spc_main.ResumeLayout(false);
            tabc_main.ResumeLayout(false);
            tabp_install.ResumeLayout(false);
            tabp_install.PerformLayout();
            tabc_records.ResumeLayout(false);
            tabc_records_page_new_records.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_records).EndInit();
            tabc_records_page_history_records.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_history_records).EndInit();
            tab_license.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tab_util.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer spc_main;
        private TabControl tabc_main;
        private TabPage tabp_install;
        private Label label1;
        private ComboBox combox_datasource;
        private Label label2;
        private RichTextBox rtxtbox_message;
        private Button btn_delete;
        private Button btn_install;
        private ComboBox combox_versions;
        private Label label3;
        private TextBox txtbox_current;
        private Button btn_add_datasource;
        private Button btn_edit_datasource;
        private Label label_server_info;
        private TabPage tab_license;
        private GroupBox groupBox1;
        private TextBox txt_app_name;
        private Label label4;
        private TabPage tab_util;
        private Button btn_create_rsa_key;
        private Button btn_create_license;
        private RichTextBox rtxt_license;
        private Label label5;
        private ComboBox combox_license_validate_method;
        private ComboBox combox_license_type;
        private DateTimePicker dtp_license_start_date;
        private Label label7;
        private DateTimePicker dtp_license_notice_date;
        private DateTimePicker dtp_license_exp_date;
        private Label label9;
        private Label label6;
        private Label label8;
        private Label label10;
        private RichTextBox rtx_device_code;
        private Button btn_resolve_license_code;
        private TabControl tabc_records;
        private TabPage tabc_records_page_new_records;
        private TabPage tabc_records_page_history_records;
        private DataGridView dgv_records;
        private DataGridView dgv_history_records;
        private DataGridViewTextBoxColumn RecordId;
        private DataGridViewTextBoxColumn AppVersion;
        private DataGridViewTextBoxColumn Note;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Version;
        private DataGridViewTextBoxColumn CurrentAppVersion;
        private DataGridViewTextBoxColumn Description;
        private DataGridViewTextBoxColumn ProcessDate;
        private DataGridViewTextBoxColumn UpdateDate;
        private DataGridViewTextBoxColumn ExecutionCount;
        private DataGridViewButtonColumn Operation;
    }
}
