using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDeCuong.FormThongTin
{
    public partial class frmMatKhauMoi : Form
    {
        public frmMatKhauMoi()
        {
            InitializeComponent();
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassMoi.Text) ||
                string.IsNullOrEmpty(txtXacNhan.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassMoi.Text != txtXacNhan.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DbQLDC db = new DbQLDC();
                string updateQuery = "UPDATE NguoiDung SET MatKhau = @passMoi WHERE TenDangNhap = @user";

                Dictionary<string, object> pUpdate = new Dictionary<string, object>();
                pUpdate.Add("@user", UserSession.TenDangNhap);
                pUpdate.Add("@passMoi", txtPassMoi.Text);

                if (db.ExecuteNonQuery(updateQuery, pUpdate))
                {
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtPassMoi.Text = "";
                    txtXacNhan.Text = "";
                    Application.Restart();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
