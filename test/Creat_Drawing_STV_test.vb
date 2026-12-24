' Kiểm thử phần LÕI của Creat_Drawing_STV.iLogicVb (không cần Inventor): tên gọi thanh khung Frame Generator.
' Chạy: test\chay_kiem_thu.ps1. Số liệu Content Center lấy từ các khung thật (Standard, Size Designation, Family...).
' Kiểu của Inventor dùng trong mục CẤU HÌNH
Enum DrawingViewStyleEnum
    kHiddenLineRemovedDrawingViewStyle
End Enum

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

Sub Ten(mong As String, tc As String, kt As String, ho As String, moTa As String, vl As String, dai As Double, Optional goTay As String = "", Optional pn As String = "")
    Dim t As String = TenThanhKhung(tc, kt, ho, moTa, vl, dai, goTay, pn)
    KiemTra(t = mong, "mong """ & mong & """, được """ & t & """")
End Sub

Function Trang(ds As List(Of Integer())) As String
    Dim t As New List(Of String)
    For Each o As Integer() In ds
        t.Add(o(0) & "-" & o(1))
    Next
    Return String.Join(" ", t)
End Function

Sub Main()
    Console.OutputEncoding = System.Text.Encoding.UTF8
    Dim thep As String = "Steel, Mild"

    ' --- 1. Mẫu của bảng kê "Khung mặt bàn"
    Ten("Thép hộp 60 x 30 x 2 JIS G 3466; L=1600", "JIS G 3466", "60 x 30 x 2", "JIS G 3466", "Carbon steel square pipes for general structural purposes", thep, 1600)
    Ten("Thép hộp 60 x 30 x 2 JIS G 3466; L=360", "JIS", "60x30x2", "JIS G 3466 (Rectangular)", "", "", 360)

    ' --- 2. Các họ thép trong Content Center
    Ten("Thép hộp 40 x 40 x 2 ISO 10799-2; L=770", "ISO 10799-2", "40x40x2", "ISO 10799-2 (Square)", "Structural steels - Cold-formed, welded, structural hollow sections", thep, 770)
    Ten("Thép ống Ø48,3 x 4 ISO 10799-2; L=2600", "ISO 10799-2", "48.3x4.0", "ISO 10799-2 (Circular Hollow Section - Cold Formed)", "Sructural steels, Cold-formed, welded, structural hollow sections", thep, 2600)
    Ten("Thép góc L40 x 40 x 3 ISO 657-1; L=570", "ISO 657-1", "L40x40x3", "ISO 657-1", "Hot-rolled steel sections - Part 1: Equal-leg angles", thep, 570)
    Ten("Thép góc L75 x 75 x 6 JIS G 3192; L=1200", "JIS G 3192", "75 x 75 x 6", "JIS G 3192 (Equal angles)", "Angle Steel", thep, 1200)
    Ten("Thép U120 x 12 ISO 657-11; L=1055", "ISO", "CH 120 x 12", "ISO 657/11-1980(E)", "Hot rolled steel sloping flange channel sections", thep, 1055)
    Ten("Thép I200 x 27 ISO 657-15; L=3600", "ISO", "SB 200x27", "ISO 657/15", "Hot-rolled steel sections-part 15: sloping flange  beam sections (metric series)", thep, 3600)
    Ten("Thép vuông đặc 20 x 20 ISO 1035-2; L=1350", "ISO", "20x 20", "ISO 1035/2 - 1980", "Hot-rolled steel bars - Part 2: square bars", thep, 1350)
    Ten("Thép ống Ø13,5 x 2,3 DIN 2448; L=64,1", "DIN2448", "13.5 x 2.3", "DIN 2448", "Pipe", thep, 64.05)
    Ten("Thép ống Ø100 x 10 ISO 2938; L=1800", "ISO 2938", "100 x80 x10", "ISO 2938", "Hollow steel bars for machining", "Steel", 1800)
    Ten("Thép dẹt 1/4 x 7/8 ANSI; L=600", "ANSI", "1/4x7/8", "ANSI AISC (Rectangular)", "Flat Bar Steel", thep, 600)
    Ten("Thép hộp 40 x 40 x 3 ISO 657-14; L=930", "ISO", "40x40x3", "ISO 657/14 - 2000 (Square)", "Hot-rolled steel sections - part 14: hot-finished structrual hollow sections", "Thép CT38 TCVN 1765-75", 930)
    Ten("Thép ống Ø140 x 4 GOST 8734-75; L=400", "GOST 8734-75", "140x4", "GOST 8734-75", "Seamless steel tubes cold deformed", thep, 400)

    ' --- 3. Vật liệu, chiều dài lẻ, tên gõ tay, thư viện riêng
    Ten("Thép hộp inox 304 30 x 30 x 2 ISO 4019; L=521,2", "ISO", "30x30x2", "ISO 4019 (Square)", "structural hollow sections", "SUS 304 JIS G4305:2012", 521.213)
    Ten("Ống nhựa PVC Ø140 x 4; L=400", "GOST 8734-75", "140x4", "GOST 8734-75", "Seamless steel tubes cold deformed", "PVC-Piping", 400)
    Ten("Nhôm hộp 40 x 40 x 2 ISO 10799-2; L=500", "ISO 10799-2", "40x40x2", "ISO 10799-2 (Square)", "structural hollow sections", "Aluminum 6061", 500)
    Ten("Hộp 40x40x3 mạ kẽm; L=930", "ISO", "40x40x3", "ISO 657/14", "", thep, 930, "Hộp 40x40x3 mạ kẽm; L=930")
    Ten("Thép hộp 80 x 40 x 4 ISO 10799-2; L=420", "ISO 10799-2", "80x40x4", "ISO 10799-2 (Rectangular)", "", thep, 420, "ISO 10799-2 80x40x4")
    Ten("INOX 10x10; L=200", "", "", "INOX 10x10", "INOX 10x10-01", "SUS 304 JIS G3459:2012", 200, "", "INOX 10x10-01")
    Ten("INOX304 12.7x12.7; L=815", "", "INOX304 12.7x12.7-01", "H 15x15", "", "SUS 304", 815, "", "INOX304 12.7x12.7-01")
    Ten("Thép hộp 40 x 20 x 2 ISO 10799-2; L=790", "ISO 10799-2", "40x20x2", "ISO 10799-2 (Rectangular)", "THÉP HỘP 40X20X2 - 790", thep, 790)
    Ten("Thép hộp 40 x 40 x 2 ISO 10799-2", "ISO 10799-2", "40x40x2", "ISO 10799-2 (Square)", "hollow", thep, 0)
    KiemTra(DocDai("770.000 mm") = 770 AndAlso DocDai("1010,000 mm") = 1010 AndAlso DocDai("77 cm") = 770 AndAlso DocDai("10 in") = 254 AndAlso DocDai("abc") = 0, "đọc iProperty G_L")

    ' --- 4. PN mặc định của cụm khung
    For Each s As String() In New String()() {New String() {"", "Frame 1.iam"}, New String() {"Frame 1774835699971", "x.iam"}, New String() {"Frame0001_MIR3", "x.iam"}, New String() {"Khung lo", "Khung lo.iam"}}
        KiemTra(LaPNKhungMacDinh(s(0), s(1)), "PN khung mặc định: """ & s(0) & """")
    Next
    KiemTra(Not LaPNKhungMacDinh("18.XCT-KTSCQDT.06.01.01.00", "Frame 1774835699971.iam"), "khung đã có PN riêng")

    ' --- 5. Chia trang bảng kê theo số dòng, chiều cao; tiêu đề nhóm không đứng cuối tờ
    Dim td(60) As Boolean
    KiemTra(Trang(ChiaTrang(Nothing, 29, td, 29, 23.2)) = "1-29", "29 dòng: 1 tờ")
    KiemTra(Trang(ChiaTrang(Nothing, 30, td, 29, 23.2)) = "1-29 30-30", "30 dòng: 2 tờ")
    Dim cao(25) As Double
    For i As Integer = 1 To 25
        cao(i) = If(i Mod 3 = 0, 1.6, 0.8)
    Next
    KiemTra(Trang(ChiaTrang(cao, 25, td, 29, 23.25)) = "1-22 23-25" , "25 dòng, 8 dòng cao gấp đôi: tràn sang tờ 2 (được " & Trang(ChiaTrang(cao, 25, td, 29, 23.25)) & ")")
    td(29) = True
    KiemTra(Trang(ChiaTrang(Nothing, 40, td, 29, 23.2)) = "1-27 28-40", "tiêu đề ở dòng cuối tờ: dời cả dòng trống")
    td(29) = False
    td(30) = True
    KiemTra(Trang(ChiaTrang(Nothing, 40, td, 29, 23.2)) = "1-28 29-40", "dòng trống cuối tờ trước tiêu đề: dời sang tờ sau")
    KiemTra(Trang(ChiaTrang(Nothing, 0, td, 29, 23.2)) = "1-0", "bảng rỗng vẫn 1 tờ")
    KiemTra(TenToHopLe("19.X.05.00.00.00 BK - Cụm bể MTA4A/B: ""A"" <1>") = "19.X.05.00.00.00 BK - Cụm bể MTA4A-B- -A- -1-", "ký tự cấm trong tên tờ")
    KiemTra(TenToHopLe("Tấm chắn 3710x400x2,0 gấp mép") = "Tấm chắn 3710x400x2.0 gấp mép" AndAlso TenToHopLe("Cụm máng cáp, giá treo; L=600") = "Cụm máng cáp - giá treo - L - 600", "dấu phẩy, chấm phẩy, bằng trong tên tờ")

    Console.WriteLine("Đạt " & m_Dat & ", trượt " & m_Truot)
    If m_Truot > 0 Then Environment.Exit(1)
End Sub
