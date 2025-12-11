using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SalesApp
{
    public partial class frmQLNV : Form
    {
        private string connectionString = "Data Source=MSII\\PHATNLTMSSO;Initial Catalog=SalesDB;Integrated Security=True;TrustServerCertificate=True;";

        public frmQLNV()
        {
            InitializeComponent();
        }

        // ======================================================
        // ==============   LOAD DỮ LIỆU LÊN LƯỚI   =============
        // ======================================================
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT EmployeeID, FirstName, LastName, Gender, BirthDate, Address, Phone, Photo
                                     FROM dbo.Employee";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvView.DataSource = dt;

                    dgvView.Columns["EmployeeID"].HeaderText = "Mã NV";
                    dgvView.Columns["FirstName"].HeaderText = "Họ";
                    dgvView.Columns["LastName"].HeaderText = "Tên";
                    dgvView.Columns["Gender"].HeaderText = "Giới Tính";
                    dgvView.Columns["BirthDate"].HeaderText = "Ngày Sinh";
                    dgvView.Columns["Address"].HeaderText = "Địa Chỉ";
                    dgvView.Columns["Phone"].HeaderText = "Điện Thoại";
                    dgvView.Columns["Photo"].HeaderText = "Ảnh";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmQLNV_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // ======================================================
        // ==============   NÚT THÊM NHÂN VIÊN   ================
        // ======================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ Mã NV, Họ và Tên.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbMale.Checked && !rbFemale.Checked)
            {
                MessageBox.Show("Vui lòng chọn Giới tính.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtPhone.Text) &&
                !Regex.IsMatch(txtPhone.Text.Trim(), @"^\d{9,11}$"))
            {
                MessageBox.Show("Số điện thoại phải là 9–11 chữ số.", "Sai định dạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (picEmployee.Image == null || picEmployee.Tag == null)
            {
                MessageBox.Show("Vui lòng chọn ảnh nhân viên.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ===== 2) CHUẨN HOÁ DỮ LIỆU =====
            string id = txtID.Text.Trim();
            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();
            bool gender = rbMale.Checked;
            DateTime birth = dtpNgaySinh.Value.Date;
            string address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim();
            string phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim();

            // Đọc ảnh thành mảng byte
            byte[] imageBytes = GetImageBytes(picEmployee);

            if (imageBytes == null)
            {
                MessageBox.Show("Không thể đọc ảnh. Vui lòng thử lại.", "Lỗi ảnh",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== 3) THÊM VÀO DB =====
            const string sqlCheck = "SELECT COUNT(1) FROM dbo.Employee WHERE EmployeeID=@EmployeeID";
            const string sqlInsert = @"
                INSERT INTO dbo.Employee (EmployeeID, FirstName, LastName, Gender, BirthDate, Address, Phone, Photo)
                VALUES (@EmployeeID, @FirstName, @LastName, @Gender, @BirthDate, @Address, @Phone, @Photo);";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn))
                    {
                        cmdCheck.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 10).Value = id;
                        if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Mã nhân viên đã tồn tại.", "Trùng mã",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(sqlInsert, conn))
                    {
                        cmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 10).Value = id;
                        cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 30).Value = first;
                        cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 30).Value = last;
                        cmd.Parameters.Add("@Gender", SqlDbType.Bit).Value = gender;
                        cmd.Parameters.Add("@BirthDate", SqlDbType.Date).Value = birth;
                        cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 100).Value = (object)address ?? DBNull.Value;
                        cmd.Parameters.Add("@Phone", SqlDbType.VarChar, 15).Value = (object)phone ?? DBNull.Value;
                        cmd.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = imageBytes;

                        int n = cmd.ExecuteNonQuery();
                        if (n > 0)
                        {
                            MessageBox.Show("Thêm nhân viên thành công!", "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm nhân viên: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog()
            {
                Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picEmployee.ImageLocation = ofd.FileName;
                    picEmployee.Tag = ofd.FileName;
                }
            }
        }

        // Hàm đọc file ảnh thành mảng byte
        private byte[] GetImageBytes(PictureBox pic)
        {
            try
            {
                if (pic == null || pic.Image == null || pic.Tag == null) return null;

                string srcPath = pic.Tag.ToString();
                if (!File.Exists(srcPath)) return null;

                return File.ReadAllBytes(srcPath);
            }
            catch
            {
                return null;
            }
        }
        private void LoadNhanVien()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaNV, HoNV, TenNV, SDT, DiaChi FROM NhanVien";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvView.DataSource = dt;
            }
        }

        private void frmQLNV_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchData(txtSearch.Text.Trim());
        }
        private void SearchData(string keyword)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query;

                    if (string.IsNullOrWhiteSpace(keyword))
                    {
                        query = "SELECT EmployeeID, FirstName, LastName, Gender, BirthDate, Address, Phone, Photo FROM Employee";
                    }
                    else
                    {
                        query = @"SELECT EmployeeID, FirstName, LastName, Gender, BirthDate, Address, Phone, Photo 
                          FROM Employee
                          WHERE EmployeeID LIKE @kw
                             OR FirstName LIKE @kw
                             OR LastName LIKE @kw
                             OR Address LIKE @kw
                             OR Phone LIKE @kw";
                    }

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvView.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string name = txtLastName.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM NhanVien WHERE TenNV LIKE @ten";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@ten", "%" + name + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvView.DataSource = dt;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        { // 1. Check if an employee is selected
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select an employee to edit!",
                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Validate input fields
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First name and last name cannot be empty!",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                UPDATE NhanVien
                SET HoNV = @ho,
                    TenNV = @ten,
                    SDT = @sdt,
                    DiaChi = @address
                WHERE MaNV = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ho", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ten", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@sdt", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", txtID.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Employee updated successfully!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh employee list
                LoadNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message,
                                "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if user clicked a valid row (not header)
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvView.Rows[e.RowIndex];

                // Fill textboxes with selected row data
                txtID.Text = row.Cells["MaNV"].Value?.ToString();
                txtLastName.Text = row.Cells["HoNV"].Value?.ToString();
                txtFirstName.Text = row.Cells["TenNV"].Value?.ToString();
                txtPhone.Text = row.Cells["SDT"].Value?.ToString();
                txtAddress.Text = row.Cells["DiaChi"].Value?.ToString();
            }


        }
    }
}
