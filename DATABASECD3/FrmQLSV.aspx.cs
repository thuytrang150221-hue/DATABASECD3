using DATABASECD3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DATABASECD3
{
    public partial class FrmQLSV : System.Web.UI.Page
    {
        QLSVienEntities db = new QLSVienEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                DDKhoa.DataSource = db.Khoa.ToList();
                DDKhoa.DataTextField = "TenKhoa";
                DDKhoa.DataValueField = "MaKhoa";
                DDKhoa.DataBind();

                TaiDanhSachLop(DDKhoa.SelectedValue);
                TaiDanhSachSV();
            }
        }

        private void TaiDanhSachLop(string makhoa)
        { 
            DDLop.DataSource = db.Lop.Where(x => x.MaKhoa == makhoa).ToList();
            DDLop.DataTextField = "TenLop";
            DDLop.DataValueField = "MaLop";
            DDLop.DataBind();
        }

        private void TaiDanhSachSV()
        {
            var danhsach = (from sv in db.SinhVien
                            select new
                            {
                                sv.MaSV,
                                sv.HoTen,
                                sv.NgaySinh,
                                khoa = sv.Lop.Khoa.TenKhoa,
                                tenlop = sv.Lop.TenLop,
                                sv.Email,
                                sv.DiaChi
                            }).ToList();
            gvSinhVien.DataSource = danhsach;
            gvSinhVien.DataBind();
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            var masv = db.SinhVien.Find(txtMaSV.Text.Trim());

            if (masv != null)
            {
                lblThongBao.Text = "ma sv da ton tai";
                return;
            }

            SinhVien sv = new SinhVien();
            sv.MaSV = txtMaSV.Text.Trim();
            sv.HoTen = txtHoTen.Text.Trim();
            sv.NgaySinh = DateTime.Parse(txtNgaySinh.Text.Trim());
            sv.DiaChi = txtDiaChi.Text.Trim();
            sv.MaLop = DDLop.SelectedValue;
            sv.Email = txtEmail.Text.Trim();

            db.SinhVien.Add(sv);
            db.SaveChanges();

            TaiDanhSachSV();
            lblThongBao.Text = "Them thanh cong";
        }

        protected void DDKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiDanhSachLop(DDKhoa.SelectedValue);
        }


        protected void gvSinhVien_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] =
                    Page.ClientScript.GetPostBackClientHyperlink(
                        gvSinhVien,
                        "Select$" + e.Row.RowIndex
                    );

                e.Row.Style["cursor"] = "pointer";
            }
        }


        protected override void Render(HtmlTextWriter writer)
        {
            foreach (GridViewRow row in gvSinhVien.Rows)
            {
                Page.ClientScript.RegisterForEventValidation(
                    gvSinhVien.UniqueID,
                    "Select$" + row.RowIndex
                );
            }

            base.Render(writer);
        }

        protected void gvSinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            string masv = gvSinhVien.SelectedDataKey.Value.ToString();
            var sv = db.SinhVien.Find(masv);

            if (sv != null)
            {   
                txtMaSV.Text = sv.MaSV;
                txtMaSV.Enabled = false;
                txtHoTen.Text = sv.HoTen;
                txtNgaySinh.Text = sv.NgaySinh.ToString("yyyy-MM-dd");
                txtEmail.Text = sv.Email;
                txtDiaChi.Text = sv.DiaChi;

                DDKhoa.SelectedValue = sv.Lop.MaKhoa;
                TaiDanhSachLop(sv.Lop.MaKhoa);
                DDLop.SelectedValue = sv.MaLop;
            }
        }

        protected void btnSua_Click(object sender, EventArgs e)
        {
            var sv = db.SinhVien.Find(txtMaSV.Text.Trim());

            if (sv != null)
            {
                sv.HoTen = txtHoTen.Text.Trim();
                sv.NgaySinh = DateTime.Parse(txtNgaySinh.Text.Trim());
                sv.DiaChi = txtDiaChi.Text.Trim();
                sv.MaLop = DDLop.SelectedValue;
                sv.Email = txtEmail.Text.Trim();

                db.SaveChanges();

                TaiDanhSachSV();
                lblThongBao.Text = "Sua thanh cong";
            }
            else
            {
                lblThongBao.Text = "Khong thay sinh vien de sua";
            }
        }

        protected void btnXoa_Click(object sender, EventArgs e)
        {
            var sv = db.SinhVien.Find(txtMaSV.Text.Trim());
            if (sv != null)
            {
                db.SinhVien.Remove(sv);
                db.SaveChanges();
                lblThongBao.Text = "Xoa thanh cong";
            }
            else
            {
                lblThongBao.Text = "Khong tim thay sinh vien de xoa";
            }
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaSV.Text = " ";
            txtHoTen.Text = " ";
            txtEmail.Text = " ";
            txtDiaChi.Text = " ";
            txtNgaySinh.Text = " ";
            lblThongBao.Text = " ";

            DDKhoa.SelectedIndex = 0;
            TaiDanhSachLop(DDKhoa.SelectedValue);
        }
    }
}