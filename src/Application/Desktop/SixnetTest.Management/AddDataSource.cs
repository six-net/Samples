// "Company © 2025. All rights reserved."

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Sixnet.Development.Data;

using SixnetTest.Management.Configuration;

namespace SixnetTest.Management
{
    public partial class AddDataSource : Form
    {
        SixnetDataSourceSetting currentSetting;
        public AddDataSource(SixnetDataSourceSetting currentSetting = null)
        {
            InitializeComponent();
            var databaseTypes = SixnetDatabaseType.Oracle.GetEnumNameValues()
                .Select(c => new ComboxItem()
                {
                    Name = c.Name.Localize(),
                    Value = c.Value.ToString()
                })
                .ToList();
            combox_type.Items.Clear();
            combox_type.Items.AddRange(databaseTypes.ToArray());
            this.currentSetting = currentSetting;
            txtbox_name.Text = currentSetting?.Name;
            combox_type.SelectedIndex = databaseTypes.FindIndex(c => Enum.Parse<SixnetDatabaseType>(c.Value) == currentSetting?.DatabaseType);
            txtbox_host.Text = currentSetting?.Host;
            txtbox_port.Text = currentSetting?.Port;
            txtbox_database_name.Text = currentSetting?.DatabaseName;
            txtbox_username.Text = currentSetting?.UserName;
            txtbox_pwd.Text = currentSetting?.Password;
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            var name = txtbox_name.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("请填写连接名称");
                return;
            }
            var type = combox_type.SelectedItem as ComboxItem;
            if (type == null)
            {
                MessageBox.Show("请选择数据库类型");
                return;
            }
            var serverType = Enum.Parse<SixnetDatabaseType>(type.Value);
            var host = txtbox_host.Text?.Trim();
            if (string.IsNullOrWhiteSpace(host))
            {
                MessageBox.Show("请填写连接地址");
                return;
            }
            var port = txtbox_port.Text?.Trim();
            var dbName = txtbox_database_name.Text?.Trim();
            var userName = txtbox_username.Text?.Trim();
            var pwd = txtbox_pwd.Text?.Trim();
            if (serverType != SixnetDatabaseType.SQLite)
            {
                if (string.IsNullOrWhiteSpace(dbName))
                {
                    MessageBox.Show("请填写数据库名");
                    return;
                }
                if (string.IsNullOrWhiteSpace(userName))
                {
                    MessageBox.Show("请填写登录用户名");
                    return;
                }
                if (string.IsNullOrWhiteSpace(pwd))
                {
                    MessageBox.Show("请填写登录密码");
                    return;
                }
            }
            var conn = host;
            var timeOut = 36000;
            switch (serverType)
            {
                case SixnetDatabaseType.SQLServer:
                    if (string.IsNullOrWhiteSpace(port))
                    {
                        port = "1433";
                    }
                    conn = $"Server={host},{port};database={dbName};uid={userName};pwd={pwd};MultipleActiveResultSets=True;TrustServerCertificate=true;Connect Timeout={timeOut};";
                    break;
                case SixnetDatabaseType.Oracle:
                    if (string.IsNullOrWhiteSpace(port))
                    {
                        port = "1521";
                    }
                    conn = $"Data Source={host}:{port}/{dbName};user id={userName};password={pwd};Connection Timeout={timeOut};";
                    break;
                case SixnetDatabaseType.MySQL:
                    if (string.IsNullOrWhiteSpace(port))
                    {
                        port = "3306";
                    }
                    conn = $"Server={host};Port={port};Database={dbName};Uid={userName};Pwd={pwd};charset=utf8;Allow User Variables=true;Connection Timeout={timeOut};Default Command Timeout={timeOut};AllowLoadLocalInfile=true;";
                    break;
                case SixnetDatabaseType.PostgreSQL:
                    if (string.IsNullOrWhiteSpace(port))
                    {
                        port = "5432";
                    }
                    conn = $"Host={host};port={port};Database={dbName};user id={userName};password={pwd};Encoding=UTF8;Timeout=30;Command Timeout={timeOut};";
                    break;
                case SixnetDatabaseType.DaMeng:
                    if (string.IsNullOrWhiteSpace(port))
                    {
                        port = "5236";
                    }
                    conn = $"Server={host}:{port};user={userName};password={pwd};";
                    break;
                case SixnetDatabaseType.SQLite:
                    conn = $"Data Source={host};Default Timeout={timeOut};";
                    break;
                case SixnetDatabaseType.Kingbase:
                    if (string.IsNullOrWhiteSpace(port))
                    {
                        port = "54321";
                    }
                    conn = $"Host={host};port={port};Database={dbName};user id={userName};password={pwd};Encoding=UTF8;Timeout=30;Command Timeout={timeOut};";
                    break;
            }
            var setting = new SixnetDataSourceSetting()
            {
                Id = currentSetting?.Id ?? 0,
                Name = name,
                DatabaseType = serverType,
                Host = host,
                DatabaseName = dbName,
                Port = port,
                UserName = userName,
                Password = pwd,
                ConnectionString = conn
            };
            DataSourceManager.SaveDataSourceSettings(setting);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btn_delete_Click_1(object sender, EventArgs e)
        {
            if(currentSetting!=null && MessageBox.Show("确认删除该数据源吗?","提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DataSourceManager.DeleteDataSourceSetting(currentSetting?.Id ?? 0);
            }
            Close();
            DialogResult = DialogResult.OK;
        }
    }
}
