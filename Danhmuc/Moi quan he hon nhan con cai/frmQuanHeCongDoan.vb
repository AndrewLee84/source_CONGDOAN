Imports Infragistics.Win
Imports Infragistics.Win.Misc
Imports Infragistics.Win.UltraWinEditors
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinTabControl
Imports Infragistics.Win.UltraWinToolbars
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Imports NJFLib.Controls
Imports SteepValley.Windows.Forms
Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Diagnostics
Imports System.Drawing
Imports System.Resources
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports TD.SandBar
Imports System.DBNull
Imports System.Drawing.Bitmap
Imports System.Configuration
Imports HRM_CONGDOAN.MAIN
Imports System.Data.SqlClient


Public Class frmQuanHeCongDoan
    ''Người tạo: Gấm
    ''Ngày tạo: 28/11/2018
    Public obj As New objQuanHeCongDoan
    Public TableThongTinNV As DataTable
    Public TableThongTinQH As DataTable
    Public TableNVcoLV As DataTable
    Public TableQuanHe As DataTable
    Public TableSTT As DataTable
    Dim ngaythangnam, ngaythang, ngay, thang, nam, tungay As String
    Dim oldRow As Integer = 0
    Dim bposition As Integer = 0
    Dim bloadluoi As Boolean = True


    Private Sub frmQuanHeCongDoan_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        loadcboQH()
        'loadcboLop()
        Me.txtSoTheQH.Enabled = False
        ' Me.cbLop.Enabled = False
        ' Me.txtNoiHoc.Enabled = False
        ' Me.txtGhiChu.Enabled = False
        Me.btXoa.Enabled = False
        Me.btCapNhat.Enabled = False
        Me.btThem.Enabled = False
        btnExcel.Enabled = False
        Me.btRefresh.Enabled = False

    End Sub
    Private Sub txtMANV_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMANV.ValueChanged
        If Len(Me.txtMANV.Text) >= 6 Then
            'obj.MANV = Me.txtMANV.Text
            loadthongtinNV()
        End If
    End Sub
    Private Sub chkNamSinhQH_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkNamSinhQH.CheckedChanged
        If Me.chkNamSinhQH.Checked Then
            dtpNgaySinhQH.CustomFormat = "yyyy"
        Else
            dtpNgaySinhQH.CustomFormat = "dd-MM-yyyy"
        End If
    End Sub

    Private Sub chkColamviec_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkColamviec.CheckedChanged
        If Me.chkColamviec.Checked Then
            Me.txtSoTheQH.Enabled = True
        Else
            Me.txtSoTheQH.Enabled = False
            Me.txtSoTheQH.Clear()
        End If
    End Sub

    Private Sub txtSoTheQH_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSoTheQH.ValueChanged
        If Len(Me.txtSoTheQH.Text) >= 6 Then
            Me.b = New clsBQuanHeCongDoan
            Dim SqlParam As SqlParameter() = {New SqlParameter("@MANV", SqlDbType.NVarChar, 50)}
            SqlParam(0).Value = Me.txtSoTheQH.Text
            TableNVcoLV = Me.b.getTable_CoThamSo("SP_THONGTINNHANVIEN", SqlParam)
            If Me.TableNVcoLV.Rows.Count > 0 Then
                obj.SOTHEQH = Me.txtSoTheQH.Text
                Me.txtHoTenQH.Text = TableNVcoLV.Rows(0).Item("NV_Ten").ToString
                Me.chkNamSinhQH.Checked = TableNVcoLV.Rows(0).Item("NV_NAMSINH").ToString
                Me.dtpNgaySinhQH.Value = TableNVcoLV.Rows(0).Item("NV_Ngaysinh").ToString

            End If
        End If
    End Sub
    Private Sub btThem_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btThem.Activate
        Them()
    End Sub
    Private Sub btCapNhat_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btCapNhat.Activate
        capnhat()
    End Sub
    Private Sub btXoa_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btXoa.Activate
        xoa()
    End Sub
    Private Sub btnExcel_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExcel.Activate
        Me.SaveFileDialog1.Filter() = "Excell Files(*.xls)|*.xls|All Files(*.*)|*.*"
        If Me.SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Me.UltraGridExcelExporter1.Export(Me.dgrBC, Me.SaveFileDialog1.FileName)
            MessageBox.Show("Xuất excel thành công", "Export excel", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
    Private Sub dgrBC_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles dgrBC.AfterSelectChange
        Me.ChonDong()
        HieuChinh()
    End Sub
    Friend WithEvents b As clsBQuanHeCongDoan
    Private Sub dgrBC_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgrBC.DoubleClick
        cleargiatri()
    End Sub
    Private Sub btRefresh_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btRefresh.Activate
        cleargiatri()
        loadDataGrid()
    End Sub
    Private Sub cbMoiQH_AfterCloseUp(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbMoiQH.AfterCloseUp
        If Me.txtMANV.Text <> "" Then
            If TableThongTinQH.Rows.Count > 0 Then
                Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
                If Me.cbMoiQH.Text <> activeRow.Cells.Item("TEN_QH").Value.ToString Then
                    cleargiatri()
                Else
                    HieuChinh()
                End If
            End If
        End If
       
    End Sub
    Public Sub loadthongtinNV()
        Me.b = New clsBQuanHeCongDoan
        Dim ngaysinhNV, ngayvaoNV, ngayvaoDoan, ngaykihd As String
        Dim dNgaysinhNV, dNgayvaoNV, dNgayvaoDoan, dngaykihd As Date
        Dim SqlParam As SqlParameter() = {New SqlParameter("@MANV", SqlDbType.NVarChar, 50)}
        'obj.MANV = Me.txtMANV.Text
        SqlParam(0).Value = Me.txtMANV.Text
        TableThongTinNV = Me.b.getTable_CoThamSo("SP_THONGTINDOANVIEN", SqlParam)
        If TableThongTinNV.Rows.Count > 0 Then
            Me.btThem.Enabled = True
            Me.btRefresh.Enabled = True
            'obj.MANV = Me.txtMANV.Text
            ' lOAD THÔNG TIN LÊN LƯỚI
            Me.txtTENNV.Text = TableThongTinNV.Rows(0).Item("NV_Ten").ToString
            Me.txtDV.Text = TableThongTinNV.Rows(0).Item("DV_MA").ToString
            Me.txtDiachi.Text = TableThongTinNV.Rows(0).Item("NV_DiaChi").ToString
            Me.txtCVIEC.Text = TableThongTinNV.Rows(0).Item("CV_TEN").ToString
            Me.txtChucVu.Text = TableThongTinNV.Rows(0).Item("CVU_Ten").ToString
            Me.txtchuyenmon.Text = TableThongTinNV.Rows(0).Item("CM_Ten").ToString
            'dinh dang ngay sinh
            ngaysinhNV = TableThongTinNV.Rows(0).Item("NV_Ngaysinh").ToString
            dNgaysinhNV = Date.Parse(ngaysinhNV)
            Me.dtpNgaySinhNV.Text = dNgaysinhNV
            If IsDBNull(TableThongTinNV.Rows(0).Item("NV_NAMSINH")) Then
                dtpNgaySinhNV.CustomFormat = "dd/MM/yyyy"

            ElseIf Convert.ToBoolean(TableThongTinNV.Rows(0).Item("NV_NAMSINH").ToString()) = True Then

                dtpNgaySinhNV.CustomFormat = "yyyy"
            Else
                dtpNgaySinhNV.CustomFormat = "dd/MM/yyyy"
            End If
            'dinh dang ngay vao
            ngayvaoNV = TableThongTinNV.Rows(0).Item("NV_Ngayvao").ToString
            dNgayvaoNV = Date.Parse(ngayvaoNV)
            Me.dtpNgayVaoNV.Text = dNgayvaoNV
            dtpNgayVaoNV.CustomFormat = "dd/MM/yyyy"
            'dinh dang ngay vao doan
            ngayvaoDoan = TableThongTinNV.Rows(0).Item("CD_NGAYVAODOAN").ToString
            dNgayvaoDoan = Date.Parse(ngayvaoDoan)
            Me.dtpNgayVaoCD.Text = dNgayvaoDoan
            dtpNgayVaoCD.CustomFormat = "dd/MM/yyyy"
            'dinh dang ngay kí hđ
            If IsDBNull(TableThongTinNV.Rows(0).Item("NV_NGAYKHD")) Then ' NẾU chưa có ngày kí hđ
                Me.dtpNgaykyHD.Value = Nothing
            Else
                ngaykihd = TableThongTinNV.Rows(0).Item("CD_NGAYVAODOAN").ToString
                dngaykihd = Date.Parse(ngaykihd)
                Me.dtpNgaykyHD.Text = dngaykihd
                dtpNgaykyHD.CustomFormat = "dd/MM/yyyy"
            End If
            loadDataGrid()
            'LoadGridview()
        Else
            MessageBox.Show("Nhân viên này chưa tham gia công đoàn !", "Th" & ChrW(244) & "ng b" & ChrW(225) & "o", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.btThem.Enabled = False
            dgrBC.DataSource = Nothing
            cleargiatri()
            'lear giá trị cũ
            Me.txtTENNV.Clear()
            Me.txtDV.Clear()
            Me.txtDiachi.Clear()
            Me.txtCVIEC.Clear()
            Me.txtChucVu.Clear()
            Me.txtchuyenmon.Clear()
            dtpNgaySinhNV.Text = ""
            Me.dtpNgayVaoNV.Text = ""
            Me.dtpNgayVaoCD.Text = ""
            Me.dtpNgaykyHD.Text = ""
            Me.btnExcel.Enabled = False
            Me.btCapNhat.Enabled = False
            Me.btXoa.Enabled = False
        End If
    End Sub
    Private Function DoiDinhDangNgay(ByVal sNgay As String) As String
        Dim chuoingay As String = ""
        Dim kieu_phancachngay As String = "-"
        If sNgay <> "" Then
            ngaythangnam = sNgay
            ngaythang = ngaythangnam.Substring(0, ngaythangnam.LastIndexOf("-"))
            ngay = ngaythang.Substring(0, ngaythang.LastIndexOf("-"))
            thang = ngaythang.Substring(ngaythang.LastIndexOf("-") + 1)
            nam = ngaythangnam.Substring(ngaythangnam.LastIndexOf("-") + 1)
            chuoingay = nam + "-" + thang + "-" + ngay
        End If
        Return chuoingay
    End Function
    Private Sub loadcboQH()
        Me.b = New clsBQuanHeCongDoan
        TableQuanHe = Me.b.getTable_KhongThamSo("SP_QUANHE")
        cbMoiQH.DataSource = TableQuanHe
        cbMoiQH.ValueMember = "MA_QH"
        cbMoiQH.DisplayMember = "TEN_QH"
    End Sub
    'Private Sub loadcboLop()

    '    Dim i As Integer
    '    For i = 1 To 12
    '        Me.cbLop.Items.Add(i)
    '    Next

    'End Sub
    Private Sub cleargiatri()
        'Me.cbMoiQH.Clear()
        Me.txtHoTenQH.Clear()
        Me.dtpNgaySinhQH.Value = Now.Date
        Me.chkNamSinhQH.Checked = False
        Me.chkColamviec.Checked = False
        Me.txtSoTheQH.Clear()
        'Me.cbLop.Clear()
        'Me.txtNoiHoc.Clear()
        'Me.txtGhiChu.Clear()
    End Sub
    Private Sub Them()
        If (StringType.StrCmp(Me.cbMoiQH.Text, "", False) = 0) Then
            MessageBox.Show(" Chưa nhập mã quan hệ", "Th" & ChrW(244) & "ng b" & ChrW(225) & "o", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If (StringType.StrCmp(Me.txtHoTenQH.Text, "", False) = 0) Then
            MessageBox.Show(" Chưa nhập họ tên quan hệ", "Th" & ChrW(244) & "ng b" & ChrW(225) & "o", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If (StringType.StrCmp(Me.dtpNgaySinhQH.Text, "", False) = 0) Then
            MessageBox.Show(" Chưa chọn ngày sinh quan hệ", "Th" & ChrW(244) & "ng b" & ChrW(225) & "o", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        obj.MANV = Me.txtMANV.Text
        obj.MAQH = Me.cbMoiQH.Value.ToString
        '' Tăng stt
        'Dim SqlParam As SqlParameter() = {New SqlParameter("@MANV", SqlDbType.NVarChar, 50), _
        '                                  New SqlParameter("@MAQH", SqlDbType.NVarChar, 50)}
        'SqlParam(0).Value = obj.MANV
        'SqlParam(1).Value = obj.MAQH
        'TableSTT = Me.b.getTable_CoThamSo("SP_STTMAQH", SqlParam)
        'obj.STT = TableSTT.Rows(0).Item("STT").ToString
        obj.TENQH = Me.txtHoTenQH.Text
        ' giá trị ngày sinh
        obj.CHONNAMSINH = Me.chkNamSinhQH.Checked
        If Me.chkNamSinhQH.Checked Then
            obj.NGAYSINHQH = Me.dtpNgaySinhQH.Text + "/" + "01" + "/" + "01"
        Else
            obj.NGAYSINHQH = dtpNgaySinhQH.Value.Year.ToString() + "/" + dtpNgaySinhQH.Value.Month.ToString() + "/" + dtpNgaySinhQH.Value.Day.ToString()
        End If
        obj.COLAMVIEC = Me.chkColamviec.Checked
        If obj.COLAMVIEC = True Then
            obj.SOTHEQH = Me.txtSoTheQH.Text
        Else
            obj.SOTHEQH = ""
        End If
        'obj.LOP = Me.cbLop.Text
        'obj.NOIHOC = Me.txtNoiHoc.Text
        'obj.GHICHU = Me.txtGhiChu.Text

        ' thêm 
        Dim DataAfterInsert As New DataTable
        Dim listpari As New ArrayList(7)
        listpari.Add(New SqlParameter("@MANV", obj.MANV))
        listpari.Add(New SqlParameter("@MAQH", obj.MAQH))
        listpari.Add(New SqlParameter("@QH_TENQH", obj.TENQH))
        listpari.Add(New SqlParameter("@QH_NGAYSINH", obj.NGAYSINHQH))
        listpari.Add(New SqlParameter("@QH_NAMSINH", obj.CHONNAMSINH))
        listpari.Add(New SqlParameter("@QH_SOTHE", obj.SOTHEQH))
        listpari.Add(New SqlParameter("@QH_COLAMVIEC", obj.COLAMVIEC))
        'listpari.Add(New SqlParameter("@QH_HOCLOP", obj.LOP))
        'listpari.Add(New SqlParameter("@QH_NOIHOC", obj.NOIHOC))
        'listpari.Add(New SqlParameter("@QH_GHICHU", obj.GHICHU))
        DataAfterInsert = Me.b.GoiThuTucLoadDS("SP_CD_QUANHEDOANVIEN_I", listpari)
        If DataAfterInsert.Rows.Count > 0 Then
            MessageBox.Show("Thao tác thêm thành công !")
            TableThongTinQH.Rows.Add(obj.TENQH, cbMoiQH.Text, DataAfterInsert.Rows(0).Item(0).ToString, Me.dtpNgaySinhQH.Text, obj.CHONNAMSINH, obj.COLAMVIEC, obj.SOTHEQH)
            Me.dgrBC.DataSource = TableThongTinQH
            'cleargiatri()
            bposition = TableThongTinQH.Rows.Count - 1 'gán cho active dòng cuối cùng sau khi thêm
            RefressActive()
            trangthainut()
            dinhanglailuoi()
        Else
            MessageBox.Show("Thao tác thêm lỗi !")
            Exit Sub
        End If
        listpari.Clear()
    End Sub
    Private Sub dinhanglailuoi()
        Me.dgrBC.DisplayLayout.PerformAutoResizeCards(True)
        Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
    End Sub
    Private Sub RefressActive()
        If bloadluoi = True Then
            If Me.dgrBC.Rows.Count > 0 Then
                Me.dgrBC.Rows(0).Activated = True
                Me.dgrBC.ActiveRow.Selected = True
            End If
        Else
            If Me.txtMANV.Text = obj.MANV Then
                Me.dgrBC.Rows(bposition).Activated = True
                Me.dgrBC.ActiveRow.Selected = True
            ElseIf Me.dgrBC.Rows.Count > 0 Then
                Me.dgrBC.Rows(0).Activated = True
                Me.dgrBC.ActiveRow.Selected = True
            End If
        End If
    End Sub
    Private Sub loadDataGrid()
        Dim SqlParam As SqlParameter() = {New SqlParameter("@MANV", SqlDbType.NVarChar, 50)}
        'obj.MANV = Me.txtMANV.Text
        SqlParam(0).Value = Me.txtMANV.Text
        TableThongTinQH = Me.b.getTable_CoThamSo("SP_THONGTIN_QHDOANVIEN", SqlParam)
        bposition = 0 'Gán lại mặc định 0 khi có thay đổi mã nv
        If Me.TableThongTinQH.Rows.Count > 0 Then
            bloadluoi = True
            Me.dgrBC.DataSource = TableThongTinQH
            RefressActive()
            trangthainut()
            LoadGridview()
        Else
            TableThongTinQH.Clear()
            Me.dgrBC.DataSource = TableThongTinQH
            LoadGridview()
            cleargiatri()
            trangthainut()
        End If
        bloadluoi = False
    End Sub
    Private Sub ChonDong()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If Not activeRow Is Nothing Then
            If activeRow.Index <> -1 Then
                Me.dgrBC.Rows(activeRow.Index).Activated = True
                Me.dgrBC.Rows(activeRow.Index).Selected = True
                bposition = activeRow.Index
                Me.btCapNhat.Enabled = True
                Me.btXoa.Enabled = True
            End If
        End If
    End Sub
    Public Sub HieuChinh()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If ((Not activeRow Is Nothing) AndAlso (activeRow.Index <> -1)) Then
            Me.cbMoiQH.Text = activeRow.Cells.Item("TEN_QH").Value.ToString
            Me.txtHoTenQH.Text = activeRow.Cells.Item("QH_TENQH").Value.ToString
            Me.chkColamviec.Checked = Boolean.Parse(activeRow.Cells.Item("QH_COLAMVIEC").Value)
            Me.txtSoTheQH.Text = activeRow.Cells.Item("QH_SOTHE").Value.ToString
            Me.chkNamSinhQH.Checked = Boolean.Parse(activeRow.Cells.Item("QH_NAMSINH").Value)
            If Me.chkNamSinhQH.Checked = True Then
                Me.dtpNgaySinhQH.Text = activeRow.Cells.Item("QH_NGAYSINH").Value.ToString + "/" + "01" + "/" + "01"
            Else
                If activeRow.Cells.Item("QH_NGAYSINH").Value.ToString = "" Then
                    Me.dtpNgaySinhQH.Value = Nothing
                Else
                    Me.dtpNgaySinhQH.Text = activeRow.Cells.Item("QH_NGAYSINH").Value
                End If


            End If
            'Me.dtpNgaySinhQH.Text = activeRow.Cells.Item("QH_NGAYSINH").Value
            'Me.cbLop.Text = activeRow.Cells.Item("QH_HOCLOP").Value.ToString
            'Me.txtNoiHoc.Text = activeRow.Cells.Item("QH_NOIHOC").Value.ToString
            'Me.txtGhiChu.Text = activeRow.Cells.Item("QH_GHICHU").Value.ToString
            'trangthainut()
        End If
    End Sub
    Private Sub LoadGridview()
        Try
            dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
            'dgrBC.DisplayLayout.AutoFitStyle = AutoFitStyle.ResizeAllColumns
            Me.dgrBC.DisplayLayout.PerformAutoResizeCards(True)
            ' Me.dgrBC.DisplayLayout.AutoFitStyle = AutoFitStyle.ResizeAllColumns
            Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
            dgrBC.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
            Me.dgrBC.DisplayLayout.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.Single
            Me.dgrBC.DisplayLayout.Bands(0).Override.AllowColMoving = AllowColMoving.NotAllowed
            'Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)
            'band.ColHeaderLines = 2
            With dgrBC.DisplayLayout.Bands(0)
                .Columns("QH_TENQH").Header.Caption = "Họ tên"
                .Columns("TEN_QH").Header.Caption = "Quan hệ"
                .Columns("QH_STT").Header.Caption = "STT"
                .Columns("QH_NGAYSINH").Header.Caption = "Ngày sinh"
                .Columns("QH_NAMSINH").Header.Caption = "Chỉ có năm sinh"
                .Columns("QH_COLAMVIEC").Header.Caption = "Có làm việc"
                .Columns("QH_SOTHE").Header.Caption = "Số thẻ"
                '.Columns("QH_HOCLOP").Header.Caption = "Lớp"
                '.Columns("QH_NOIHOC").Header.Caption = "Nơi học"
                '.Columns("QH_GHICHU").Header.Caption = "Ghi chú"
                .Columns("QH_STT").Hidden = True
                .Columns("QH_MAQH").Hidden = True
                .Columns(0).MinWidth = 200
            End With
        Catch ex As Exception
            MessageBox.Show("Nhân viên này chưa có thông tin quan hệ !") 'ex.ToString
        End Try
    End Sub
   
    'Private Sub cbMoiQH_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbMoiQH.ValueChanged
    '    If Me.cbMoiQH.Value = "CON" Then
    '        Me.cbLop.Enabled = True
    '        Me.txtNoiHoc.Enabled = True
    '        Me.txtGhiChu.Enabled = True

    '    Else
    '        Me.cbLop.Enabled = False
    '        Me.txtNoiHoc.Enabled = False
    '        Me.txtGhiChu.Enabled = False

    '        obj.LOP = ""
    '        obj.NOIHOC = ""
    '    End If
    '    'cleargiatri()
    'End Sub
    
    Private Sub xoa()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        obj.MANV = Me.txtMANV.Text
        obj.MAQH = activeRow.Cells.Item("QH_MAQH").Value.ToString 'Me.cbMoiQH.Value.ToString
        obj.STT = activeRow.Cells.Item("QH_STT").Value.ToString
        Dim listpard As New ArrayList(3)
        listpard.Add(New SqlParameter("@NV_MA", obj.MANV))
        listpard.Add(New SqlParameter("@MAQH", obj.MAQH))
        listpard.Add(New SqlParameter("@STT", obj.STT))
        If (MessageBox.Show(("Bạn có muốn xóa mối quan hệ tên: " & Me.txtHoTenQH.Text & " của nhân viên có số thẻ " & obj.MANV & " ?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
            If Me.b.GoiThuTuc("SP_CD_QUANHECONGDOAN_D", listpard) Then
                MessageBox.Show("Thao tác xoá thành công !")
                'cleargiatri()
                'loadDataGrid()
                listpard.Clear()
                TableThongTinQH.Rows.RemoveAt(bposition)
                If TableThongTinQH.Rows.Count > 0 Then
                    Me.dgrBC.DataSource = TableThongTinQH
                    bposition = 0 'gán cho active lùi lại 1 dòng
                    RefressActive()
                    'trangthainut()
                    dinhanglailuoi()
                Else
                    cleargiatri()
                    trangthainut()
                    'Me.dgrBC.DataSource = TableCONDVHOCGIOI
                End If
            Else
                MessageBox.Show("Dữ liệu đang được sử dụng ở phần nghiệp vụ khác!")
                '  Me.msgerr
            End If
        End If
    End Sub
    Private Sub trangthainut()
        If Me.TableThongTinQH.Rows.Count > 0 Then
            Me.btCapNhat.Enabled = True
            Me.btXoa.Enabled = True
            Me.btnExcel.Enabled = True
        Else
            Me.btCapNhat.Enabled = False
            Me.btXoa.Enabled = False
            Me.btnExcel.Enabled = False
        End If
    End Sub
    Private Sub capnhat()
        Dim sql As String
        sql = " SET "
        Dim dodai As Integer
        dodai = Len(sql)
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If Me.cbMoiQH.Text <> activeRow.Cells.Item("TEN_QH").Value.ToString Then
            MessageBox.Show("Không được chỉnh sửa tên mối quan hệ của " & activeRow.Cells.Item("QH_TENQH").Value.ToString & " !") ' & Chr(10) & Chr(13) & "Click 2 lần liên tiếp lưới để thêm mối quan hệ mới  "
            Exit Sub
        End If
        If Me.txtHoTenQH.Text <> activeRow.Cells.Item("QH_TENQH").Value.ToString Then
            sql = sql & " QH_TENQH = N'" & Me.txtHoTenQH.Text & "' ,"
        End If
        If Me.chkNamSinhQH.Checked <> Boolean.Parse(activeRow.Cells.Item("QH_NAMSINH").Value) Then
            If Me.chkNamSinhQH.Checked Then
                sql = sql & " QH_NAMSINH = 1 ,"
                sql = sql & " QH_NGAYSINH = '" & dtpNgaySinhQH.Value.Year.ToString() + "/01/01' ,"
            Else
                sql = sql & " QH_NAMSINH = 0 ,"
                sql = sql & " QH_NGAYSINH = '" & dtpNgaySinhQH.Value.Year.ToString() + "/" + dtpNgaySinhQH.Value.Month.ToString() + "/" + dtpNgaySinhQH.Value.Day.ToString() & "' ,"
            End If
        Else
            If Me.dtpNgaySinhQH.Value.ToString <> activeRow.Cells.Item("QH_NGAYSINH").Value.ToString Then
                'obj.NGAYSINHQH = dtpNgaySinhQH.Value.Year.ToString() + "/" + dtpNgaySinhQH.Value.Month.ToString() + "/" + dtpNgaySinhQH.Value.Day.ToString()
                sql = sql & " QH_NGAYSINH = '" & dtpNgaySinhQH.Value.Year.ToString() + "/" + dtpNgaySinhQH.Value.Month.ToString() + "/" + dtpNgaySinhQH.Value.Day.ToString() & "' ,"
            End If
        End If
        If Me.chkColamviec.Checked <> Boolean.Parse(activeRow.Cells.Item("QH_COLAMVIEC").Value) Then
            If Me.chkColamviec.Checked Then
                sql = sql & " QH_COLAMVIEC = 1 ,"
                sql = sql & " QH_SOTHE = '" & Me.txtSoTheQH.Text & "' ,"
            Else
                sql = sql & " QH_COLAMVIEC = 0 ,"
                sql = sql & " QH_SOTHE = '' ,"
            End If
        Else
            If Me.txtSoTheQH.Text <> activeRow.Cells.Item("QH_SOTHE").Value.ToString Then

                sql = sql & " QH_SOTHE = '" & Me.txtSoTheQH.Text & "' ,"
            End If
        End If

        'If Me.cbLop.Text <> activeRow.Cells.Item("QH_HOCLOP").Value.ToString Then

        '    sql = sql & " QH_HOCLOP = '" & Me.cbLop.Text & "' ,"
        'End If
        'If Me.txtNoiHoc.Text <> activeRow.Cells.Item("QH_NOIHOC").Value.ToString Then

        '    sql = sql & " QH_NOIHOC = N'" & Me.txtNoiHoc.Text & "' ,"
        'End If
        'If Me.txtGhiChu.Text <> activeRow.Cells.Item("QH_GHICHU").Value.ToString Then

        '    sql = sql & " QH_GHICHU = N'" & Me.txtGhiChu.Text & "' ,"
        'End If
        If Len(sql) > dodai Then ' nếu có cột thay đổi
            obj.MANV = Me.txtMANV.Text
            obj.MAQH = activeRow.Cells.Item("QH_MAQH").Value.ToString
            obj.STT = Integer.Parse(activeRow.Cells.Item("QH_STT").Value)
            sql = sql.Substring(0, sql.Length - 1)
            Dim listparu As New ArrayList(4)
            listparu.Add(New SqlParameter("@MANV", obj.MANV))
            listparu.Add(New SqlParameter("@MAQH", obj.MAQH))
            listparu.Add(New SqlParameter("@STT", obj.STT))
            listparu.Add(New SqlParameter("@SQL", sql))
            If (MessageBox.Show(("Bạn có muốn cập nhật thông tin quan hệ : " & Me.cbMoiQH.Text & " của nhân viên có số thẻ " & obj.MANV & " ?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                If Me.b.GoiThuTuc("SP_CD_QUANHEDOANVIEN_U", listparu) Then
                    MessageBox.Show("Thao tác cập nhật thành công !")
                    TableThongTinQH.Rows.RemoveAt(bposition)
                    Dim R As DataRow = TableThongTinQH.NewRow
                    R.Item(0) = Me.txtHoTenQH.Text
                    R.Item(1) = cbMoiQH.Text
                    R.Item(2) = obj.STT.ToString
                    R.Item(3) = Me.dtpNgaySinhQH.Text.ToString
                    R.Item(4) = Boolean.Parse(Me.chkNamSinhQH.Checked.ToString)
                    R.Item(5) = Boolean.Parse(Me.chkColamviec.Checked.ToString)
                    R.Item(6) = Me.txtSoTheQH.Text
                    TableThongTinQH.Rows.InsertAt(R, bposition)
                    Me.dgrBC.DataSource = TableThongTinQH
                    ' LoadData()
                    RefressActive()
                    dinhanglailuoi()
                    ' cleargiatri()
                    listparu.Clear()
                End If
            End If
        Else
            MessageBox.Show("Chưa có thông tin thay đổi !")

        End If
    End Sub

End Class