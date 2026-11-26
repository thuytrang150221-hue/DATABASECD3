<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FrmQLSV.aspx.cs" Inherits="DATABASECD3.FrmQLSV" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class ="container">
            <header>
                <h1>QUAN LY SINH VIEN</h1>
            </header>
            <section>
                <div>
                    Thong tin ho so sinh vien
                </div>
                <div>
                    Ma sinh vien:
                    <asp:TextBox ID="txtMaSV" runat="server" placeholder="VD:0024419419"></asp:TextBox>
                </div>
                <div>
                    Ho ten sinh vien:
                    <asp:TextBox ID="txtHoTen" runat="server" placeholder="VD:Nguyen Van A"></asp:TextBox>
                </div>
                <div>
                    Ngay sinh:
                    <asp:TextBox ID="txtNgaySinh" runat="server" placeholder="VD:01/01/2000"></asp:TextBox>
                </div>
                <div>
                    Email:
                   <asp:TextBox ID="txtEmail" runat="server" placeholder="VD:nguyenvana@gmail.com"></asp:TextBox>
                </div>
                <div>
                    Khoa:
                    <asp:DropDownList ID="DDKhoa" runat="server" AutoPostBack="True" Width="240px" OnSelectedIndexChanged="DDKhoa_SelectedIndexChanged"></asp:DropDownList>
                </div>
                <div>
                    Lop:
                    <asp:DropDownList ID="DDLop" runat="server" Width="240px"></asp:DropDownList>
                </div>
                <div>
                    Dia chi:
                    <asp:TextBox ID="txtDiaChi" runat="server" placeholder="VD:Ha Noi"></asp:TextBox>
                </div>
                <div>
                    <asp:Label ID="lblThongBao" runat="server" Text=""></asp:Label>
                </div>

                <div class ="d-flex justify-content-between align-items-center mt-4">
                    <div>
                        <asp:Button ID="btnThem" runat="server" Text="Thêm" OnClick="btnThem_Click" />
                        <asp:Button ID="btnSua" runat="server" Text="Sua" OnClick="btnSua_Click" />
                        <asp:Button ID="btnXoa" runat="server" Text="Xoa" OnClick="btnXoa_Click" />
                        <asp:Button ID="btnLamMoi" runat="server" Text="Làm Mới" OnClick="btnLamMoi_Click" />
                    </div>
                </div>
            </section>
            <br />
            <div>
                <asp:GridView ID="gvSinhVien" runat="server" DataKeyNames="MaSV" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowDataBound="gvSinhVien_RowDataBound" OnSelectedIndexChanged="gvSinhVien_SelectedIndexChanged">
                    <AlternatingRowStyle BackColor="White" />
                    <Columns>
                        <asp:BoundField DataField="MaSV" HeaderText="Mã sinh viên" />
                        <asp:BoundField DataField="HoTen" HeaderText="Họ tên" />
                        <asp:BoundField DataField="NgaySinh" HeaderText="Ngày sinh" />
                        <asp:BoundField DataField="khoa" HeaderText="Khoa" />
                        <asp:BoundField DataField="tenlop" HeaderText="Tên lớp" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="DiaChi" HeaderText="Địa chỉ" />
                    </Columns>
                    <FooterStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Center" />
                    <RowStyle BackColor="#FFFBD6" ForeColor="#333333" />
                    <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="Navy" />
                    <SortedAscendingCellStyle BackColor="#FDF5AC" />
                    <SortedAscendingHeaderStyle BackColor="#4D0000" />
                    <SortedDescendingCellStyle BackColor="#FCF6C0" />
                    <SortedDescendingHeaderStyle BackColor="#820000" />
                </asp:GridView>
            </div>
                        
        </div>
    </form>
</body>
</html> 
