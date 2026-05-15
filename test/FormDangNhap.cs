using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QLYDOAN
{
    public class FormDangNhap : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnDangNhap;
        private Button btnThoat;

        public FormDangNhap()
        {
            TaoGiaoDien();
        }

        private void TaoGiaoDien()
        {
            Text = "Đăng nhập";
            Width = 420;
            Height = 260;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label lblTitle = new Label();
            lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            lblTitle.Font = new Font("Arial", 15, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Left = 0;
            lblTitle.Top = 20;
            lblTitle.Width = 400;
            lblTitle.Height = 35;

            Label lblUser = new Label();
            lblUser.Text = "Username:";
            lblUser.Left = 55;
            lblUser.Top = 80;
            lblUser.Width = 90;

            txtUsername = new TextBox();
            txtUsername.Left = 150;
            txtUsername.Top = 75;
            txtUsername.Width = 190;

            Label lblPass = new Label();
            lblPass.Text = "Password:";
            lblPass.Left = 55;
            lblPass.Top = 120;
            lblPass.Width = 90;

            txtPassword = new TextBox();
            txtPassword.Left = 150;
            txtPassword.Top = 115;
            txtPassword.Width = 190;
            txtPassword.PasswordChar = '*';

            btnDangNhap = new Button();
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.Left = 95;
            btnDangNhap.Top = 165;
            btnDangNhap.Width = 110;
            btnDangNhap.Click += btnDangNhap_Click;

            btnThoat = new Button();
            btnThoat.Text = "Thoát";
            btnThoat.Left = 220;
            btnThoat.Top = 165;
            btnThoat.Width = 110;
            btnThoat.Click += btnThoat_Click;

            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(txtUsername);
            Controls.Add(lblPass);
            Controls.Add(txtPassword);
            Controls.Add(btnDangNhap);
            Controls.Add(btnThoat);
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập Username và Password!");
                return;
            }

            using (SqlConnection conn = KetNoiDB.LayKetNoi())
            {
                try
                {
                    conn.Open();

                    string sql = "SELECT COUNT(*) FROM Account WHERE NguoiDung = @user AND MatKhau = @pass";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());

                    int kq = (int)cmd.ExecuteScalar();

                    if (kq > 0)
                    {
                        MessageBox.Show("Đăng nhập thành công!");

                        FormMain f = new FormMain();
                        Hide();
                        f.ShowDialog();
                        Show();

                        txtPassword.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Sai Username hoặc Password!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối CSDL!\n" + ex.Message);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
