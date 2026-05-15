using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QLYDOAN
{
    public class FormMain : Form
    {
        private MenuStrip menuStrip1;
        private DataGridView dgvNhanVien;

        private TextBox txtMaNV;
        private TextBox txtHoTen;
        private TextBox txtDiaChi;
        private TextBox txtDienThoai;
        private DateTimePicker dtpNgaySinh;

        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnTimKiem;

        private ComboBox cboTimTen;

        public FormMain()
        {
            TaoGiaoDien();
            Load += FormMain_Load;
        }

        private void TaoGiaoDien()
        {
            Text = "Quản lý đồ ăn";
            Width = 980;
            Height = 670;
            StartPosition = FormStartPosition.CenterScreen;

            TaoMenu();

            Label lblTitle = new Label();
            lblTitle.Text = "QUẢN LÝ NHÂN VIÊN";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Left = 0;
            lblTitle.Top = 35;
            lblTitle.Width = 960;
            lblTitle.Height = 35;

            Label lblMaNV = new Label();
            lblMaNV.Text = "Mã NV:";
            lblMaNV.Left = 40;
            lblMaNV.Top = 90;
            lblMaNV.Width = 90;

            txtMaNV = new TextBox();
            txtMaNV.Left = 140;
            txtMaNV.Top = 85;
            txtMaNV.Width = 220;

            Label lblHoTen = new Label();
            lblHoTen.Text = "Họ tên:";
            lblHoTen.Left = 40;
            lblHoTen.Top = 130;
            lblHoTen.Width = 90;

            txtHoTen = new TextBox();
            txtHoTen.Left = 140;
            txtHoTen.Top = 125;
            txtHoTen.Width = 220;

            Label lblNgaySinh = new Label();
            lblNgaySinh.Text = "Ngày sinh:";
            lblNgaySinh.Left = 40;
            lblNgaySinh.Top = 170;
            lblNgaySinh.Width = 90;

            dtpNgaySinh = new DateTimePicker();
            dtpNgaySinh.Left = 140;
            dtpNgaySinh.Top = 165;
            dtpNgaySinh.Width = 220;
            dtpNgaySinh.Format = DateTimePickerFormat.Short;

            Label lblDiaChi = new Label();
            lblDiaChi.Text = "Địa chỉ:";
            lblDiaChi.Left = 440;
            lblDiaChi.Top = 90;
            lblDiaChi.Width = 90;

            txtDiaChi = new TextBox();
            txtDiaChi.Left = 540;
            txtDiaChi.Top = 85;
            txtDiaChi.Width = 260;

            Label lblDienThoai = new Label();
            lblDienThoai.Text = "Điện thoại:";
            lblDienThoai.Left = 440;
            lblDienThoai.Top = 130;
            lblDienThoai.Width = 90;

            txtDienThoai = new TextBox();
            txtDienThoai.Left = 540;
            txtDienThoai.Top = 125;
            txtDienThoai.Width = 260;

            btnThem = new Button();
            btnThem.Text = "Thêm";
            btnThem.Left = 140;
            btnThem.Top = 225;
            btnThem.Width = 90;
            btnThem.Click += btnThem_Click;

            btnSua = new Button();
            btnSua.Text = "Sửa";
            btnSua.Left = 240;
            btnSua.Top = 225;
            btnSua.Width = 90;
            btnSua.Click += btnSua_Click;

            btnXoa = new Button();
            btnXoa.Text = "Xóa";
            btnXoa.Left = 340;
            btnXoa.Top = 225;
            btnXoa.Width = 90;
            btnXoa.Click += btnXoa_Click;

            btnLamMoi = new Button();
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Left = 440;
            btnLamMoi.Top = 225;
            btnLamMoi.Width = 100;
            btnLamMoi.Click += btnLamMoi_Click;

            Label lblTim = new Label();
            lblTim.Text = "Tìm theo tên:";
            lblTim.Left = 40;
            lblTim.Top = 280;
            lblTim.Width = 100;

            cboTimTen = new ComboBox();
            cboTimTen.Left = 140;
            cboTimTen.Top = 275;
            cboTimTen.Width = 300;
            cboTimTen.DropDownStyle = ComboBoxStyle.DropDown;

            btnTimKiem = new Button();
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.Left = 460;
            btnTimKiem.Top = 273;
            btnTimKiem.Width = 100;
            btnTimKiem.Click += btnTimKiem_Click;

            dgvNhanVien = new DataGridView();
            dgvNhanVien.Left = 40;
            dgvNhanVien.Top = 325;
            dgvNhanVien.Width = 880;
            dgvNhanVien.Height = 270;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;

            Controls.Add(lblTitle);
            Controls.Add(lblMaNV);
            Controls.Add(txtMaNV);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblNgaySinh);
            Controls.Add(dtpNgaySinh);
            Controls.Add(lblDiaChi);
            Controls.Add(txtDiaChi);
            Controls.Add(lblDienThoai);
            Controls.Add(txtDienThoai);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(lblTim);
            Controls.Add(cboTimTen);
            Controls.Add(btnTimKiem);
            Controls.Add(dgvNhanVien);
        }

        private void TaoMenu()
        {
            menuStrip1 = new MenuStrip();

            ToolStripMenuItem menuHeThong = new ToolStripMenuItem("Hệ thống");
            ToolStripMenuItem menuThongTin = new ToolStripMenuItem("Thông tin project");
            ToolStripMenuItem menuExit = new ToolStripMenuItem("Exit");

            ToolStripMenuItem menuNhanVien = new ToolStripMenuItem("Quản lí nhân viên");
            ToolStripMenuItem menuMonAn = new ToolStripMenuItem("Quản lí món ăn");

            menuThongTin.Click += menuThongTin_Click;
            menuExit.Click += menuExit_Click;
            menuNhanVien.Click += menuNhanVien_Click;
            menuMonAn.Click += menuMonAn_Click;

            menuHeThong.DropDownItems.Add(menuThongTin);
            menuHeThong.DropDownItems.Add(menuExit);

            menuStrip1.Items.Add(menuHeThong);
            menuStrip1.Items.Add(menuNhanVien);
            menuStrip1.Items.Add(menuMonAn);

            MainMenuStrip = menuStrip1;
            Controls.Add(menuStrip1);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            LoadComboBoxTenNhanVien();
        }

        private void LoadNhanVien()
        {
            using (SqlConnection conn = KetNoiDB.LayKetNoi())
            {
                try
                {
                    string sql = "SELECT MaNV, HoTen, NgaySinh, DiaChi, DienThoai FROM NhanVien";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvNhanVien.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải nhân viên!\n" + ex.Message);
                }
            }
        }

        private void LoadComboBoxTenNhanVien()
        {
            cboTimTen.Items.Clear();

            using (SqlConnection conn = KetNoiDB.LayKetNoi())
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT HoTen FROM NhanVien";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlDataReader rdr = cmd.ExecuteReader();

                    while (rdr.Read())
                    {
                        cboTimTen.Items.Add(rdr["HoTen"].ToString());
                    }

                    rdr.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải ComboBox!\n" + ex.Message);
                }
            }
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

                txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtDienThoai.Text = row.Cells["DienThoai"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text.Trim() == "" || txtHoTen.Text.Trim() == "" ||
                txtDiaChi.Text.Trim() == "" || txtDienThoai.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            using (SqlConnection conn = KetNoiDB.LayKetNoi())
            {
                try
                {
                    conn.Open();

                    string sql = @"INSERT INTO NhanVien(MaNV, HoTen, NgaySinh, DiaChi, DienThoai)
                                   VALUES(@ma, @hoten, @ngaysinh, @diachi, @dienthoai)";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@hoten", txtHoTen.Text.Trim());
                    cmd.Parameters.AddWithValue("@ngaysinh", dtpNgaySinh.Value);
                    cmd.Parameters.AddWithValue("@diachi", txtDiaChi.Text.Trim());
                    cmd.Parameters.AddWithValue("@dienthoai", txtDienThoai.Text.Trim());

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Thêm nhân viên thành công!");
                    LoadNhanVien();
                    LoadComboBoxTenNhanVien();
                    XoaTextBox();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thêm!\n" + ex.Message);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            using (SqlConnection conn = KetNoiDB.LayKetNoi())
            {
                try
                {
                    conn.Open();

                    string sql = @"UPDATE NhanVien
                                   SET HoTen = @hoten,
                                       NgaySinh = @ngaysinh,
                                       DiaChi = @diachi,
                                       DienThoai = @dienthoai
                                   WHERE MaNV = @ma";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@hoten", txtHoTen.Text.Trim());
                    cmd.Parameters.AddWithValue("@ngaysinh", dtpNgaySinh.Value);
                    cmd.Parameters.AddWithValue("@diachi", txtDiaChi.Text.Trim());
                    cmd.Parameters.AddWithValue("@dienthoai", txtDienThoai.Text.Trim());

                    int kq = cmd.ExecuteNonQuery();

                    if (kq > 0)
                    {
                        MessageBox.Show("Sửa nhân viên thành công!");
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy nhân viên cần sửa!");
                    }

                    LoadNhanVien();
                    LoadComboBoxTenNhanVien();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi sửa!\n" + ex.Message);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc muốn xóa nhân viên này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (hoi == DialogResult.No)
            {
                return;
            }

            using (SqlConnection conn = KetNoiDB.LayKetNoi())
            {
                try
                {
                    conn.Open();

                    string sql = "DELETE FROM NhanVien WHERE MaNV = @ma";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaNV.Text.Trim());

                    int kq = cmd.ExecuteNonQuery();

                    if (kq > 0)
                    {
                        MessageBox.Show("Xóa nhân viên thành công!");
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy nhân viên cần xóa!");
                    }

                    LoadNhanVien();
                    LoadComboBoxTenNhanVien();
                    XoaTextBox();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa!\n" + ex.Message);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadNhanVien();
            LoadComboBoxTenNhanVien();
            XoaTextBox();
            cboTimTen.Text = "";
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = KetNoiDB.LayKetNoi())
            {
                try
                {
                    string sql = "SELECT MaNV, HoTen, NgaySinh, DiaChi, DienThoai FROM NhanVien WHERE HoTen LIKE @hoten";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@hoten", "%" + cboTimTen.Text.Trim() + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvNhanVien.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tìm kiếm!\n" + ex.Message);
                }
            }
        }

        private void XoaTextBox()
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            dtpNgaySinh.Value = DateTime.Now;
        }

        private void menuThongTin_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Project: Quản lý đồ ăn\n" +
                "Database: QLYDOAN\n" +
                "Công nghệ: C# WinForms + ADO.NET + SQL Server\n" +
                "Chức năng: Đăng nhập, quản lý nhân viên, tìm kiếm nhân viên.",
                "Thông tin project");
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuNhanVien_Click(object sender, EventArgs e)
        {
            LoadNhanVien();
            MessageBox.Show("Đang ở chức năng quản lý nhân viên.");
        }

        private void menuMonAn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng quản lý món ăn có thể làm tiếp sau.");
        }
    }
}
