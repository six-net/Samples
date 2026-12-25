using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SixnetTest.Management
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        string GeneratePassword()
        {
            var nowDate = DateTimeOffset.Now;
            var timeVal = long.Parse(nowDate.ToString("yyyyMMdd")) << 2;
            var dayWeek = nowDate.DayOfWeek == 0 ? (16 >> 1) - 1 : (int)nowDate.DayOfWeek;
            return $"SNTM_{timeVal}{timeVal % dayWeek}{dayWeek}";
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            var pwd = txt_pwd.Text;
            if (string.IsNullOrWhiteSpace(pwd))
            {
                MessageBox.Show("请输入密码");
                return;
            }
            if (pwd != GeneratePassword())
            {
                MessageBox.Show("密码错误");
                return;
            }
            DialogResult = DialogResult.Yes;
            Close();
        }
    }
}
