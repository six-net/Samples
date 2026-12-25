// "Company © 2025. All rights reserved."

namespace SixnetTest.Management
{
    partial class AddDataSource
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
            label1 = new Label();
            txtbox_name = new TextBox();
            label2 = new Label();
            combox_type = new ComboBox();
            label3 = new Label();
            btn_save = new Button();
            btn_delete = new Button();
            txtbox_host = new TextBox();
            label4 = new Label();
            txtbox_port = new TextBox();
            label5 = new Label();
            txtbox_database_name = new TextBox();
            txtbox_username = new TextBox();
            label6 = new Label();
            txtbox_pwd = new TextBox();
            label7 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 23);
            label1.Name = "label1";
            label1.Size = new Size(68, 17);
            label1.TabIndex = 0;
            label1.Text = "连接名称：";
            // 
            // txtbox_name
            // 
            txtbox_name.Location = new Point(106, 20);
            txtbox_name.Name = "txtbox_name";
            txtbox_name.Size = new Size(206, 23);
            txtbox_name.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(333, 23);
            label2.Name = "label2";
            label2.Size = new Size(80, 17);
            label2.TabIndex = 2;
            label2.Text = "数据库类型：";
            // 
            // combox_type
            // 
            combox_type.FormattingEnabled = true;
            combox_type.Location = new Point(419, 20);
            combox_type.Name = "combox_type";
            combox_type.Size = new Size(206, 25);
            combox_type.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 64);
            label3.Name = "label3";
            label3.Size = new Size(68, 17);
            label3.TabIndex = 4;
            label3.Text = "连接地址：";
            // 
            // btn_save
            // 
            btn_save.Location = new Point(236, 189);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(75, 33);
            btn_save.TabIndex = 6;
            btn_save.Text = "保存";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(367, 189);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(75, 33);
            btn_delete.TabIndex = 6;
            btn_delete.Text = "删除";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click_1;
            // 
            // txtbox_host
            // 
            txtbox_host.Location = new Point(106, 61);
            txtbox_host.Name = "txtbox_host";
            txtbox_host.Size = new Size(206, 23);
            txtbox_host.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(345, 64);
            label4.Name = "label4";
            label4.Size = new Size(68, 17);
            label4.TabIndex = 4;
            label4.Text = "连接端口：";
            // 
            // txtbox_port
            // 
            txtbox_port.Location = new Point(419, 61);
            txtbox_port.Name = "txtbox_port";
            txtbox_port.Size = new Size(206, 23);
            txtbox_port.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 103);
            label5.Name = "label5";
            label5.Size = new Size(68, 17);
            label5.TabIndex = 4;
            label5.Text = "数据库名：";
            // 
            // txtbox_database_name
            // 
            txtbox_database_name.Location = new Point(105, 100);
            txtbox_database_name.Name = "txtbox_database_name";
            txtbox_database_name.Size = new Size(206, 23);
            txtbox_database_name.TabIndex = 1;
            // 
            // txtbox_username
            // 
            txtbox_username.Location = new Point(419, 101);
            txtbox_username.Name = "txtbox_username";
            txtbox_username.Size = new Size(206, 23);
            txtbox_username.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(345, 104);
            label6.Name = "label6";
            label6.Size = new Size(68, 17);
            label6.TabIndex = 4;
            label6.Text = "登录用户：";
            // 
            // txtbox_pwd
            // 
            txtbox_pwd.Location = new Point(106, 143);
            txtbox_pwd.Name = "txtbox_pwd";
            txtbox_pwd.Size = new Size(206, 23);
            txtbox_pwd.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(32, 146);
            label7.Name = "label7";
            label7.Size = new Size(68, 17);
            label7.TabIndex = 4;
            label7.Text = "登录密码：";
            // 
            // AddDataSource
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(681, 243);
            Controls.Add(btn_delete);
            Controls.Add(btn_save);
            Controls.Add(label4);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(combox_type);
            Controls.Add(label2);
            Controls.Add(txtbox_port);
            Controls.Add(txtbox_pwd);
            Controls.Add(txtbox_username);
            Controls.Add(txtbox_database_name);
            Controls.Add(txtbox_host);
            Controls.Add(txtbox_name);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddDataSource";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "添加数据源";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtbox_port;
        private Label label2;
        private ComboBox comboBox1;
        private Label label3;
        private RichTextBox richTextBox1;
        private Button button1;
        private Button button2;
        private TextBox txtbox_name;
        private ComboBox combox_type;
        private Button btn_save;
        private Button btn_delete;
        private TextBox txtbox_host;
        private Label label4;
        private Label label5;
        private TextBox txtbox_database_name;
        private TextBox txtbox_username;
        private Label label6;
        private TextBox txtbox_pwd;
        private Label label7;
    }
}