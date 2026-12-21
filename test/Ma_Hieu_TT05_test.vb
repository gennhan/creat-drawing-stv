' Kiểm thử phần LÕI của Ma_Hieu_TT05.iLogicVb (không cần Inventor). Chạy: test\chay_kiem_thu.ps1
' Script ghép mục CẤU HÌNH + LÕI của rule với file này thành 1 Module rồi biên dịch bằng vbc.exe.
Private m_Dat As Integer = 0
Private m_Truot As Integer = 0

Sub KiemTra(dk As Boolean, moTa As String)
    If dk Then
        m_Dat += 1
    Else
        m_Truot += 1
        Console.WriteLine("  TRƯỢT: " & moTa)
    End If
End Sub

Function So(s As String) As String()
    Return s.Split("."c)
End Function

Sub Main()
    Console.OutputEncoding = System.Text.Encoding.UTF8

    ' --- 1. Ví dụ mã hiệu khoản 4 Điều 17 (TT05 trang 16-17)
    Dim vd As String()() = {
        New String() {"10.SPL-30 BV", "", "", "", "", "BV"},
        New String() {"10.SPL-30 ĐK", "", "", "", "", "ĐK"},
        New String() {"10.SPL-30 HS", "", "", "", "", "HS"},
        New String() {"10.SPL-30.01 BV", "01", "", "", "", "BV"},
        New String() {"10.SPL-30.02 BV", "02", "", "", "", "BV"},
        New String() {"10.SPL-30.01.18.00", "01.18.00", "", "", "", ""},
        New String() {"10.SPL-30.01.18 BV", "01.18", "", "", "", "BV"},
        New String() {"10.SPL-30.01.18.35-2", "01.18.35", "2", "", "", ""},
        New String() {"10.SPL-30.01.18.35 BV", "01.18.35", "", "", "", "BV"},
        New String() {"10.SPL-30.01.SCL BV", "01", "", "", "SCL", "BV"},
        New String() {"10.SPL-30.02.HH-2 BV", "02", "", "HH-2", "", "BV"},
        New String() {"10.SPL-30.DC-3 BV", "", "", "DC-3", "", "BV"}}
    For Each v As String() In vd
        Dim m As MaHieu = PhanTichMa(v(0))
        KiemTra(m.HopLe, v(0) & ": phân tích được")
        KiemTra(m.AA = "10" AndAlso m.KH = "SPL-30", v(0) & ": AA, ký hiệu")
        KiemTra(String.Join(".", m.So) = v(1), v(0) & ": số hiệu = " & v(1) & " (được " & String.Join(".", m.So) & ")")
        KiemTra(m.T = v(2), v(0) & ": phương án")
        KiemTra(If(m.CC = "", "", m.CC & "-" & m.I) = v(3), v(0) & ": sản phẩm bộ")
        KiemTra(m.SSS = v(4), v(0) & ": mức sửa chữa")
        KiemTra(m.PP = v(5), v(0) & ": ký hiệu tài liệu")
    Next
    KiemTra(PhanTichMa("10.SPL-30.01.18.35").Loi.Count = 0, "mã mô hình không có lỗi")
    KiemTra(PhanTichMa("10.SPL-30 BV").Loi.Count > 0, "mã có PP bị cảnh báo khi dùng làm Part Number")
    KiemTra(PhanTichMa("10.SPL-30.01.018.35").Loi.Count > 0, "lẫn 2 và 3 chữ số bị cảnh báo")
    For Each sai As String In New String() {"", "SPL-30.01", "1.SPL-30.01", "10.SPL 30.01", "10.SPL-30.1.18", "10.SPL-30.01.18.35 bv", "25.XX.01.00.00.00 - Than hop"}
        KiemTra(Not PhanTichMa(sai).HopLe, "sai cấu trúc: """ & sai & """")
    Next

    ' --- 2. Ký hiệu sản phẩm (Điều 16): các ví dụ trong TT và của dự án phải đạt
    For Each kh As String In New String() {"SPL-30", "SCT-73C", "XCB", "ĐC-100", "ĐC-100M", "OND2M-M", "ĐC-100-PST", "KNNĐ-SVĐ", "TB-MP-HLCTĐK", "ABCDEFGHI-12M"}
        Dim loi As List(Of String) = KiemTraKyHieu(kh)
        KiemTra(loi.Count = 0, kh & " đạt (" & String.Join("; ", loi) & ")")
    Next
    For Each kh As String In New String() {"SPL.30", "spl-30", "SPL 30", "ABCDEFGHIJKLM", "ABCDEFGHIJ-12M", "-SPL", "SPL--30", "30-SPL", "Đ7,62×51", "SPL_30"}
        KiemTra(KiemTraKyHieu(kh).Count > 0, kh & " bị báo")
    Next
    KiemTra(DoDaiKyHieu("OND2M-M") = 5, "OND2M-M: phần cải tiến -M không tính")
    KiemTra(GoiYKyHieu("Đạn cối 100mm") = "ĐC-100", "gợi ý Đạn cối 100mm -> ĐC-100 (được " & GoiYKyHieu("Đạn cối 100mm") & ")")
    KiemTra(GoiYKyHieu("Súng phóng lựu liên thanh 30mm") = "SPLLT-30", "gợi ý SPLLT-30")
    KiemTra(GoiYKyHieu("Xe chiến đấu bộ binh").Length <= 12, "gợi ý không quá 12 ký tự")

    ' --- 3. Vai trò theo mã (2 nhóm tổ hợp như Mau_du_an)
    Dim t As Integer
    KiemTra(VaiTroTheoMa(So("00.00.00.00"), 2, t) = VT_SAN_PHAM, "00.00.00.00 sản phẩm")
    KiemTra(VaiTroTheoMa(So("01.00.00.00"), 2, t) = VT_TO_HOP AndAlso t = 1, "01.00.00.00 tổ hợp tầng 1")
    KiemTra(VaiTroTheoMa(So("01.02.00.00"), 2, t) = VT_TO_HOP AndAlso t = 2, "01.02.00.00 tổ hợp tầng 2")
    KiemTra(VaiTroTheoMa(So("01.02.01.00"), 2, t) = VT_DON_VI_LAP, "01.02.01.00 đơn vị lắp")
    KiemTra(VaiTroTheoMa(So("01.02.01.01"), 2, t) = VT_CHI_TIET, "01.02.01.01 chi tiết")
    KiemTra(VaiTroTheoMa(So("01.00.00.07"), 2, t) = VT_CHI_TIET, "01.00.00.07 chi tiết thẳng trong tổ hợp")
    KiemTra(VaiTroTheoMa(So("01.00.03.00"), 2, t) = VT_DON_VI_LAP, "01.00.03.00 đơn vị lắp thẳng trong tổ hợp tầng 1")
    KiemTra(VaiTroTheoMa(So("00.01.00.00"), 2, t) = VT_KHONG_RO, "00.01.00.00 nhóm khác 0 sau nhóm 00")
    KiemTra(VaiTroTheoMa(So("01.18.35"), 1, t) = VT_CHI_TIET, "TT: 01.18.35 chi tiết (1 nhóm tổ hợp)")
    KiemTra(VaiTroTheoMa(So("01.18.00"), 1, t) = VT_DON_VI_LAP, "TT: 01.18.00 đơn vị lắp")
    KiemTra(VaiTroTheoMa(So("01.18.35"), 2, t) = VT_KHONG_RO, "sai số nhóm")

    ' --- 4. Cấp số: lớn nhất + 1 trong đúng nhóm, không đánh lại
    Dim dung As New Dictionary(Of String, HashSet(Of Integer))
    For Each s As String In New String() {"01.18.00", "01.18.35", "01.18.02", "01.05.00", "02.00.00", "00.00.04"}
        DangKy(dung, So(s))
    Next
    KiemTra(SoMoi(dung, So("01.18.00"), 2, 2) = 36, "chi tiết mới trong ĐVL 01.18 -> 36")
    KiemTra(SoMoi(dung, So("01.00.00"), 1, 2) = 19, "ĐVL mới trong tổ hợp 01 -> 19")
    KiemTra(SoMoi(dung, So("00.00.00"), 0, 2) = 3, "tổ hợp mới -> 03")
    KiemTra(SoMoi(dung, So("00.00.00"), 2, 2) = 5, "chi tiết mới thẳng trong sản phẩm -> 05")
    KiemTra(SoMoi(dung, So("02.00.00"), 2, 2) = 1, "chi tiết đầu tiên trong tổ hợp 02 -> 01")
    KiemTra(String.Join(".", SoCuaCon(So("01.18.00"), 2, 36, 2)) = "01.18.36", "ghép 01.18.36")
    KiemTra(String.Join(".", SoCuaCon(So("01.00.00"), 1, 19, 2)) = "01.19.00", "ghép 01.19.00")
    KiemTra(String.Join(".", SoCuaCon(So("00.00.00.00"), 0, 1, 3)) = "001.000.000.000", "3 chữ số")
    Dim day As New Dictionary(Of String, HashSet(Of Integer))
    DangKy(day, So("01.99"))
    KiemTra(SoMoi(day, So("01.00"), 1, 2) = -1, "hết số 2 chữ số -> -1")
    KiemTra(SoMoi(day, So("01.00"), 1, 3) = 100, "3 chữ số -> 100")

    ' --- 5. Khe đặt con và kiểm tra vị trí
    KiemTra(KheCuaCon(VT_SAN_PHAM, 0, VT_TO_HOP, 2) = 0, "tổ hợp trong sản phẩm: nhóm 0")
    KiemTra(KheCuaCon(VT_TO_HOP, 1, VT_TO_HOP, 2) = 1, "tổ hợp trong tổ hợp tầng 1: nhóm 1")
    KiemTra(KheCuaCon(VT_TO_HOP, 2, VT_TO_HOP, 2) = -1, "không có tầng tổ hợp 3")
    KiemTra(KheCuaCon(VT_TO_HOP, 1, VT_DON_VI_LAP, 2) = 2, "ĐVL thẳng trong tổ hợp tầng 1")
    KiemTra(KheCuaCon(VT_DON_VI_LAP, 0, VT_DON_VI_LAP, 2) = -1, "ĐVL trong ĐVL")
    KiemTra(KheCuaCon(VT_DON_VI_LAP, 0, VT_CHI_TIET, 2) = 3, "chi tiết trong ĐVL")
    KiemTra(KiemTraViTri(So("01.18.00"), VT_DON_VI_LAP, 0, So("01.18.35"), VT_CHI_TIET, 0, 1) = "", "01.18.35 khớp ĐVL 01.18")
    KiemTra(KiemTraViTri(So("01.18.00"), VT_DON_VI_LAP, 0, So("02.18.35"), VT_CHI_TIET, 0, 1) <> "", "02.18.35 lệch ĐVL 01.18")
    KiemTra(KiemTraViTri(So("01.00.00.00"), VT_TO_HOP, 1, So("01.02.00.00"), VT_TO_HOP, 2, 2) = "", "tổ hợp 01.02 khớp trong 01")
    KiemTra(KiemTraViTri(So("00.00.00.00"), VT_SAN_PHAM, 0, So("01.02.00.00"), VT_TO_HOP, 2, 2) <> "", "tổ hợp tầng 2 nằm thẳng trong sản phẩm bị báo")
    KiemTra(KiemTraViTri(So("01.00.00.00"), VT_TO_HOP, 1, So("01.00.00.07"), VT_CHI_TIET, 0, 2) = "", "chi tiết 01.00.00.07 khớp tổ hợp 01")
    KiemTra(GhepMa("25", "TB-MP-HLCTĐK", So("01.02.01.00")) = "25.TB-MP-HLCTĐK.01.02.01.00", "ghép mã đầy đủ")
    KiemTra(VaiTroTheoChu("Đơn vị lắp") = VT_DON_VI_LAP AndAlso VaiTroTheoChu("tổ hợp") = VT_TO_HOP AndAlso VaiTroTheoChu("Chi tiết") = VT_CHI_TIET AndAlso VaiTroTheoChu("") = VT_KHONG_RO, "đọc iProperty vai trò")
    KiemTra(DoiDuoi("10.X.01.02.01.00", ".00", ".01") = "10.X.01.02.01.01", "tấm mạch .01")

    ' --- 6. Tiền tố do đối tác cấp (phương án 1), đổi tiền tố giữ số hiệu
    Dim aaT As String = "", khT As String = ""
    KiemTra(TachTienTo("25.TB-MP-HLCTDK", aaT, khT) AndAlso aaT = "25" AndAlso khT = "TB-MP-HLCTDK", "tiền tố đối tác 25.TB-MP-HLCTDK")
    KiemTra(TachTienTo("  25.tb-mp-hlctđk ", aaT, khT) AndAlso khT = "TB-MP-HLCTĐK", "chữ thường, khoảng trắng -> in hoa (được " & khT & ")")
    KiemTra(TachTienTo("15.TB-MP-HLCTĐK.01.02.00.00 BV", aaT, khT) AndAlso aaT = "15" AndAlso khT = "TB-MP-HLCTĐK", "dán cả mã đầy đủ: chỉ lấy tiền tố")
    For Each sai As String In New String() {"", "TB-MP-HLCTDK", "2.X", "25TB", "25.", "25..X"}
        KiemTra(Not TachTienTo(sai, aaT, khT), "tiền tố sai: """ & sai & """")
    Next
    KiemTra(CanhBaoTienTo("25", "TB-MP-HLCTDK").Count = 1, "mã ngành 25 ngoài Phụ lục III: 1 cảnh báo")
    KiemTra(CanhBaoTienTo("15", "TB-MP-HLCTĐK").Count = 0, "15.TB-MP-HLCTĐK không cảnh báo")
    KiemTra(CanhBaoTienTo("10", "spl 30").Count >= 2, "ký hiệu sai Điều 16 bị cảnh báo")
    KiemTra(ThayTienTo(PhanTichMa("15.TB-MP-HLCTĐK.01.02.01.03"), "25", "TB-MP-HLCTDK") = "25.TB-MP-HLCTDK.01.02.01.03", "đổi tiền tố giữ số hiệu")
    KiemTra(ThayTienTo(PhanTichMa("15.X.01.02.03.04-2"), "25", "Y") = "25.Y.01.02.03.04-2", "đổi tiền tố giữ phương án -2")
    KiemTra(ThayTienTo(PhanTichMa("25.Y.01.00.00.00"), "25", "Y") = "25.Y.01.00.00.00", "cùng tiền tố: không đổi")
    KiemTra(ThayTienTo(PhanTichMa("Tấm đế"), "25", "Y") = "Tấm đế", "PN không phải mã: giữ nguyên")
    KiemTra(LaPNMacDinh("Tam de", "Tam de.ipt") AndAlso LaPNMacDinh("TAM DE", "Tam de.ipt"), "PN = tên file là PN mặc định")
    KiemTra(Not LaPNMacDinh("Tam de", "Tam de 2.ipt") AndAlso Not LaPNMacDinh("", "a.ipt"), "PN khác tên file / trống không phải PN mặc định")

    ' --- 7. CSV của sổ đăng ký
    Dim o As List(Of String) = TachCSV("a;""b;c"";""d""""e"";", ";"c)
    KiemTra(o.Count = 4 AndAlso o(0) = "a" AndAlso o(1) = "b;c" AndAlso o(2) = "d""e" AndAlso o(3) = "", "tách CSV có ngoặc kép (được " & String.Join("|", o) & ")")
    KiemTra(GhepCSV(New String() {"a", "b;c", "d""e"}, ";"c) = "a;""b;c"";""d""""e""", "ghép CSV")
    KiemTra(String.Join("|", TachCSV(GhepCSV(New String() {"x,y", "Tên gọi", ""}, ","c), ","c)) = "x,y|Tên gọi|", "ghép rồi tách lại")

    Dim soDK As New List(Of DongSo)
    CapNhatSo(soDK, "25.Y.01.00.00.00", "", "Cum 1.iam", "Thân", "Tổ hợp", "17/12/2026")
    CapNhatSo(soDK, "25.Y.01.00.00.01", "Tấm đế", "Tam de.ipt", "Tấm đế", "Chi tiết", "17/12/2026")
    KiemTra(soDK.Count = 2 AndAlso soDK(1).MaCu = "Tấm đế" AndAlso soDK(1).TrangThai = TT_DANG_DUNG, "thêm mã mới, ghi PN cũ")
    ' đổi tiền tố: dòng cũ đổi thành mã mới, mã cũ sang cột Mã cũ (không thêm dòng)
    CapNhatSo(soDK, "26.Z.01.00.00.00", "25.Y.01.00.00.00", "Cum 1.iam", "Thân", "Tổ hợp", "18/12/2026")
    KiemTra(soDK.Count = 2 AndAlso soDK(0).Ma = "26.Z.01.00.00.00" AndAlso soDK(0).MaCu = "25.Y.01.00.00.00" AndAlso soDK(0).NgayCap = "17/12/2026", "đổi mã: sửa dòng cũ, giữ ngày cấp")
    CapNhatSo(soDK, "26.Z.01.00.00.00", "25.Y.01.00.00.00", "Cum 1.iam", "Thân", "Tổ hợp", "19/12/2026")
    KiemTra(soDK(0).MaCu = "25.Y.01.00.00.00", "mã cũ không ghi lặp")
    KiemTra(String.Join("|", TachMaCu("a, b,,c")) = "a|b|c", "tách cột mã cũ")
    Dim dang As New HashSet(Of String) From {"26.Z.01.00.00.00"}
    DanhDauKhongCon(soDK, dang)
    KiemTra(soDK(0).TrangThai = TT_DANG_DUNG AndAlso soDK(1).TrangThai = TT_KHONG_CON, "mã không còn trong mô hình được đánh dấu, không xóa")
    CapNhatSo(soDK, "25.Y.01.00.00.01", "25.Y.01.00.00.01", "Tam de.ipt", "Tấm đế", "Chi tiết", "20/12/2026")
    KiemTra(soDK(1).TrangThai = TT_DANG_DUNG AndAlso soDK(1).MaCu = "Tấm đế", "dùng lại: Đang dùng, PN cũ trùng mã không ghi thêm")

    For Each sep As Char In New Char() {";"c, ","c, ControlChars.Tab}
        Dim dong As List(Of String) = GhiSo(soDK, sep)
        KiemTra(dong.Count = 3 AndAlso dong(1).StartsWith("25.Y.01.00.00.01"), "ghi sổ xếp theo mã (" & AscW(sep) & ")")
        Dim doc As Char = "|"c
        Dim lai As List(Of DongSo) = DocSo(dong.ToArray(), doc)
        KiemTra(doc = sep AndAlso lai.Count = 2 AndAlso lai(1).Ma = "26.Z.01.00.00.00" AndAlso lai(1).MaCu = "25.Y.01.00.00.00" AndAlso lai(0).TenGoi = "Tấm đế", _
                "đọc lại sổ, nhận dấu phân cách " & AscW(sep))
    Next
    Dim sep2 As Char = ","c
    Dim tay As List(Of DongSo) = DocSo(New String() {"sep=;", "Trạng thái;Mã;File", "Đang dùng;25.Y.02.00.00.00;a.iam", "", ";;"}, sep2)
    KiemTra(sep2 = ";"c AndAlso tay.Count = 1 AndAlso tay(0).Ma = "25.Y.02.00.00.00" AndAlso tay(0).File = "a.iam" AndAlso tay(0).TrangThai = "Đang dùng", "sổ sửa tay: cột theo tiêu đề, bỏ dòng sep= và dòng trống")
    Dim matDau As List(Of DongSo) = DocSo(New String() {"Ma,File", "25.Y.03.00.00.00,b.iam"}, sep2)
    KiemTra(matDau.Count = 1 AndAlso matDau(0).Ma = "25.Y.03.00.00.00" AndAlso matDau(0).File = "b.iam", "tiêu đề mất dấu: đọc theo thứ tự cột")
    KiemTra(DocSo(New String() {}, sep2).Count = 0, "sổ rỗng")

    Console.WriteLine("Đạt " & m_Dat & ", trượt " & m_Truot)
    If m_Truot > 0 Then Environment.Exit(1)
End Sub
