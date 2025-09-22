using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        BindingList <Student> students = new BindingList<Student>();

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = students;
            cboFarcuty.SelectedIndex = 0;
        }

        private void btnAddFix_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(txtID.Text) ||
                    string.IsNullOrWhiteSpace(txtFullName.Text) ||
                    string.IsNullOrWhiteSpace(txtDTB.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int id = int.Parse(txtID.Text);
                string fullName = txtFullName.Text;
                string gt = rbtnNam.Checked ? "Nam" : "Nữ";
                float dtb = float.Parse(txtDTB.Text);
                string farcuty = cboFarcuty.SelectedItem.ToString();
                var exitingStudent = students.FirstOrDefault(s => s.ID == id);
                if (exitingStudent != null)
                {
                    // Sửa thông tin sinh viên
                    exitingStudent.FullName = fullName;
                    exitingStudent.GT = gt;
                    exitingStudent.DTB = dtb;
                    exitingStudent.Farcuty = farcuty;
                    dataGridView1.Refresh();
                    MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Thêm sinh viên mới
                    Student newStudent = new Student
                    {
                        ID = id,
                        FullName = fullName,
                        GT = gt,
                        DTB = dtb,
                        Farcuty = farcuty
                    };
                    students.Add(newStudent);
                }
                CapNhatThongKe();
                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nhập dữ liệu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var sv = dataGridView1.CurrentRow.DataBoundItem as Student;
                if (sv != null)
                {
                    var confirm = MessageBox.Show(
                                "Bạn có chắc muốn xóa sinh viên này?",
                                "Xác nhận",
                                MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

                    if (confirm == DialogResult.Yes)
                    {
                        students.Remove(sv);
                        MessageBox.Show("Xóa sinh viên thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CapNhatThongKe();
                    }
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy MSSV cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
                CapNhatThongKe();
        }
        private void CapNhatThongKe()
        {
            int nam = students.Count(s => s.GT == "Nam");
            int nu = students.Count(s => s.GT == "Nữ");

            lblNam.Text = nam.ToString();
            lblNu.Text = nu.ToString();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.DataBoundItem is Student sv)
            {
                txtID.Text = sv.ID.ToString();
                txtFullName.Text = sv.FullName;
                txtDTB.Text = sv.DTB.ToString();
                if (sv.GT == "Nam")
                    rbtnNam.Checked = true;
                else
                    rbtnNu.Checked = true;
                cboFarcuty.SelectedItem = sv.Farcuty;
            }
        }
    }
}
