Public Class objCapNhatHoSoDoanVien
    Public m_sMaNV As String
    Public m_sNgayVaoCD As String
    Public m_sSoQD As String
    Public m_sNoiVaoDoan As String
    Public m_sChucVuCD As String
    Public m_sTheDoan As String
    Public m_sNgayBoNhiem As String
    Public m_sNgayVaoDang As String
    Public m_sNoiVaoDang As String
    Public m_sChucVuDang As String
    Public m_sTheDang As String
    Public m_sChinhTri As String
    Public m_sChuyenDen As String
    Public m_sChuyenDi As String
    Public m_sGhiChu As String
    Public m_iChonBang As Integer
    Public m_sTuNgay As String
    Public m_sDenngay As String
    Public m_bflag As Boolean

    Public Property MANV() As String
        Get
            Return Me.m_sMaNV
        End Get
        Set(ByVal value As String)
            Me.m_sMaNV = value
        End Set
    End Property
    Public Property NGAYVAOCD() As String
        Get
            Return Me.m_sNgayVaoCD
        End Get
        Set(ByVal value As String)
            Me.m_sNgayVaoCD = value
        End Set
    End Property
    Public Property SOQD() As String
        Get
            Return Me.m_sSoQD
        End Get
        Set(ByVal value As String)
            Me.m_sSoQD = value
        End Set
    End Property
    Public Property NOIVAODOAN() As String
        Get
            Return Me.m_sNoiVaoDoan
        End Get
        Set(ByVal value As String)
            Me.m_sNoiVaoDoan = value
        End Set
    End Property
    Public Property CHUCVUCD() As String
        Get
            Return Me.m_sChucVuCD
        End Get
        Set(ByVal value As String)
            Me.m_sChucVuCD = value
        End Set
    End Property
    Public Property THEDOAN() As String
        Get
            Return Me.m_sTheDoan
        End Get
        Set(ByVal value As String)
            Me.m_sTheDoan = value
        End Set
    End Property
    Public Property NGAYBONHIEM() As String
        Get
            Return Me.m_sNgayBoNhiem
        End Get
        Set(ByVal value As String)
            Me.m_sNgayBoNhiem = value
        End Set
    End Property
    Public Property NGAYVAODANG() As String
        Get
            Return Me.m_sNgayVaoDang
        End Get
        Set(ByVal value As String)
            Me.m_sNgayVaoDang = value
        End Set
    End Property
    Public Property NOIVAODANG() As String
        Get
            Return Me.m_sNoiVaoDang
        End Get
        Set(ByVal value As String)
            Me.m_sNoiVaoDang = value
        End Set
    End Property
    Public Property CHUCVUDANG() As String
        Get
            Return Me.m_sChucVuDang
        End Get
        Set(ByVal value As String)
            Me.m_sChucVuDang = value
        End Set
    End Property
    Public Property THEDANG() As String
        Get
            Return Me.m_sTheDang
        End Get
        Set(ByVal value As String)
            Me.m_sTheDang = value
        End Set
    End Property
    Public Property CHINHTRI() As String
        Get
            Return Me.m_sChinhTri
        End Get
        Set(ByVal value As String)
            Me.m_sChinhTri = value
        End Set
    End Property
    Public Property CHUYENDEN() As String
        Get
            Return Me.m_sChuyenDen
        End Get
        Set(ByVal value As String)
            Me.m_sChuyenDen = value
        End Set
    End Property
    Public Property CHUYENDI() As String
        Get
            Return Me.m_sChuyenDi
        End Get
        Set(ByVal value As String)
            Me.m_sChuyenDi = value
        End Set
    End Property
    Public Property GHICHU() As String
        Get
            Return Me.m_sGhiChu
        End Get
        Set(ByVal value As String)
            Me.m_sGhiChu = value
        End Set
    End Property
    Public Property CHONBANG() As Integer
        Get
            Return Me.m_iChonBang
        End Get
        Set(ByVal value As Integer)
            Me.m_iChonBang = value
        End Set
    End Property

    Public Property TUNGAY() As String
        Get
            Return Me.m_sTuNgay
        End Get
        Set(ByVal value As String)
            Me.m_sTuNgay = value
        End Set
    End Property

    Public Property DENNGAY() As String
        Get
            Return Me.m_sDenngay
        End Get
        Set(ByVal value As String)
            Me.m_sDenngay = value
        End Set
    End Property

    Public Property FLAG() As String
        Get
            Return Me.m_bflag
        End Get
        Set(ByVal value As String)
            Me.m_bflag = value
        End Set
    End Property
    Public Overridable Function SetNull() As Boolean
        Dim flag As Boolean
        Me.MANV = ""
        Me.NGAYVAOCD = ""
        Me.SOQD = ""
        Me.NOIVAODOAN = ""
        Me.CHUCVUCD = ""
        Me.THEDOAN = ""
        Me.NGAYBONHIEM = ""
        Me.NGAYVAODANG = ""
        Me.NOIVAODANG = ""
        Me.CHUCVUDANG = ""
        Me.THEDANG = ""
        Me.CHINHTRI = ""
        Me.CHUYENDEN = ""
        Me.CHUYENDI = ""
        Me.GHICHU = ""
        Me.CHONBANG = 0
        Me.TUNGAY = ""
        Me.DENNGAY = ""
        Me.FLAG = 0
        Return flag
    End Function
    Public Overridable Function SetValue(ByVal manv As String, ByVal ngayvaocd As String, ByVal soqd As String, ByVal noivaocd As String, ByVal chucvucd As String, ByVal thedoan As String, ByVal ngaybonhiem As String, ByVal ngayvaodang As String, ByVal noivaodang As String, ByVal chucvudang As String, ByVal thedang As String, ByVal chinhtri As String, ByVal chuyenden As String, ByVal chuyendi As String, ByVal ghichu As String, ByVal chonbang As Integer, ByVal tungay As String, ByVal denngay As String, ByVal flag As Boolean) As Boolean
        Me.MANV = manv
        Me.NGAYVAOCD = ngayvaocd
        Me.SOQD = soqd
        Me.NOIVAODOAN = noivaocd
        Me.CHUCVUCD = chucvucd
        Me.THEDOAN = thedoan
        Me.NGAYBONHIEM = ngaybonhiem
        Me.NGAYVAODANG = ngayvaodang
        Me.NOIVAODANG = noivaodang
        Me.CHUCVUDANG = chucvudang
        Me.THEDANG = thedang
        Me.CHINHTRI = chinhtri
        Me.CHUYENDEN = chuyenden
        Me.CHUYENDI = chuyendi
        Me.GHICHU = ghichu
        Me.CHONBANG = chonbang
        Me.TUNGAY = tungay
        Me.DENNGAY = denngay
        Me.FLAG = flag
        Return False
    End Function

End Class
