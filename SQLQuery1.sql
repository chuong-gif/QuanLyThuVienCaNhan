-- Sử dụng CSDL vừa tạo
USE QuanLyThuVienCaNhan;
GO

-- ===================================================================
-- BẢNG 1: QUẢN LÝ TÀI KHOẢN (ACCOUNTS)
-- Mục đích: Lưu trữ thông tin đăng nhập và phân quyền người dùng.
-- ===================================================================
CREATE TABLE TaiKhoan (
    MaTaiKhoan INT PRIMARY KEY IDENTITY(1,1), -- Khóa chính tự tăng
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE, -- Tên đăng nhập, không trùng lặp
    MatKhau NVARCHAR(255) NOT NULL, -- Mật khẩu (sẽ được mã hóa - hashed)
    HoTen NVARCHAR(100) NOT NULL,
    Quyen NVARCHAR(20) NOT NULL CHECK (Quyen IN ('Admin', 'User')), -- Ràng buộc quyền chỉ có thể là Admin hoặc User
    NgayTao DATETIME DEFAULT GETDATE() -- Ngày tạo tài khoản, mặc định là ngày giờ hiện tại
);
GO

-- ===================================================================
-- BẢNG 2: QUẢN LÝ CHỦ ĐỀ (TOPICS)
-- Mục đích: Lưu trữ các chủ đề/thể loại sách.
-- ===================================================================
CREATE TABLE ChuDe (
    MaChuDe INT PRIMARY KEY IDENTITY(1,1), -- Khóa chính tự tăng
    TenChuDe NVARCHAR(100) NOT NULL UNIQUE -- Tên chủ đề, không trùng lặp
);
GO

-- ===================================================================
-- BẢNG 3: QUẢN LÝ TÁC GIẢ (AUTHORS)
-- Mục đích: Lưu trữ thông tin tác giả để tránh lặp lại dữ liệu.
-- ===================================================================
CREATE TABLE TacGia (
    MaTacGia INT PRIMARY KEY IDENTITY(1,1), -- Khóa chính tự tăng
    TenTacGia NVARCHAR(150) NOT NULL UNIQUE -- Tên tác giả, không trùng lặp
);
GO

-- ===================================================================
-- BẢNG 4: QUẢN LÝ SÁCH (BOOKS)
-- Mục đích: Bảng trung tâm, lưu trữ mọi thông tin chi tiết về một cuốn sách.
-- ===================================================================
CREATE TABLE Sach (
    MaSach INT PRIMARY KEY IDENTITY(1,1), -- Khóa chính tự tăng
    TenSach NVARCHAR(255) NOT NULL,
    MaTacGia INT NOT NULL, -- Khóa ngoại tham chiếu đến bảng TacGia
    MaChuDe INT NOT NULL, -- Khóa ngoại tham chiếu đến bảng ChuDe
    NamXuatBan INT,
    AnhBia VARBINARY(MAX), -- Lưu dữ liệu hình ảnh trực tiếp trong CSDL
    TrangThai NVARCHAR(50) NOT NULL CHECK (TrangThai IN (N'Có sẵn', N'Đã mượn')), -- Ràng buộc trạng thái
    NgayThem DATETIME DEFAULT GETDATE(), -- Ngày thêm sách vào thư viện

    -- Định nghĩa các ràng buộc khóa ngoại
    CONSTRAINT FK_Sach_TacGia FOREIGN KEY (MaTacGia) REFERENCES TacGia(MaTacGia),
    CONSTRAINT FK_Sach_ChuDe FOREIGN KEY (MaChuDe) REFERENCES ChuDe(MaChuDe)
);
GO

-- ===================================================================
-- BẢNG 5: QUẢN LÝ MƯỢN/TRẢ (BORROW_RECORDS)
-- Mục đích: Ghi lại lịch sử và tình trạng mượn trả của từng cuốn sách.
-- ===================================================================
CREATE TABLE MuonTra (
    MaMuonTra INT PRIMARY KEY IDENTITY(1,1), -- Khóa chính tự tăng
    MaSach INT NOT NULL, -- Khóa ngoại tham chiếu đến sách được mượn
    NguoiMuon NVARCHAR(100) NOT NULL, -- Tên người mượn
    NgayMuon DATE NOT NULL DEFAULT GETDATE(), -- Ngày mượn, mặc định là ngày hiện tại
    NgayHenTra DATE NOT NULL,
    NgayTraThucTe DATE NULL, -- Sẽ là NULL nếu sách chưa được trả
    TrangThaiMuon NVARCHAR(50) NOT NULL CHECK (TrangThaiMuon IN (N'Đang mượn', N'Đã trả', N'Trễ hạn', N'Mất sách')),
    GhiChu NVARCHAR(500) NULL, -- Ghi chú về tình trạng sách khi trả, hoặc lý do khác

    -- Định nghĩa ràng buộc khóa ngoại
    CONSTRAINT FK_MuonTra_Sach FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
);
GO

-- ===================================================================
-- THÊM DỮ LIỆU MẪU (SAMPLE DATA)
-- Thêm dữ liệu để có thể bắt đầu lập trình và kiểm thử ngay.
-- ===================================================================

-- 1. Thêm tài khoản mẫu (mật khẩu 'admin' và 'user' cần được hash trong ứng dụng C#)
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, Quyen) VALUES
('admin', 'hashed_password_for_admin', N'Quản Trị Viên', 'Admin'),
('user', 'hashed_password_for_user', N'Người Dùng Cơ Bản', 'User');

-- 2. Thêm các chủ đề sách
INSERT INTO ChuDe (TenChuDe) VALUES
('Science Fiction'),
('Fantasy'),
('History'),
('Programming');

-- 3. Thêm các tác giả
INSERT INTO TacGia (TenTacGia) VALUES
('Stephen Hawking'),
('J.R.R. Tolkien'),
('Robert C. Martin'),
('Frank Herbert'),
(N'Ngô Vãn Chương');

-- 4. Thêm các sách (Lưu ý: Ảnh bìa sẽ được thêm từ ứng dụng C#)
-- Lấy MaTacGia và MaChuDe để insert vào bảng Sach
DECLARE @author_hawking INT = (SELECT MaTacGia FROM TacGia WHERE TenTacGia = 'Stephen Hawking');
DECLARE @author_tolkien INT = (SELECT MaTacGia FROM TacGia WHERE TenTacGia = 'J.R.R. Tolkien');
DECLARE @author_martin INT = (SELECT MaTacGia FROM TacGia WHERE TenTacGia = 'Robert C. Martin');
DECLARE @author_herbert INT = (SELECT MaTacGia FROM TacGia WHERE TenTacGia = 'Frank Herbert');
DECLARE @author_chuong INT = (SELECT MaTacGia FROM TacGia WHERE TenTacGia = N'Ngô Vãn Chương');

DECLARE @topic_history INT = (SELECT MaChuDe FROM ChuDe WHERE TenChuDe = 'History');
DECLARE @topic_fantasy INT = (SELECT MaChuDe FROM ChuDe WHERE TenChuDe = 'Fantasy');
DECLARE @topic_programming INT = (SELECT MaChuDe FROM ChuDe WHERE TenChuDe = 'Programming');
DECLARE @topic_scifi INT = (SELECT MaChuDe FROM ChuDe WHERE TenChuDe = 'Science Fiction');

INSERT INTO Sach (TenSach, MaTacGia, MaChuDe, NamXuatBan, TrangThai) VALUES
(N'A Brief History of Time', @author_hawking, @topic_history, 1988, N'Đã mượn'),
(N'The Hobbit', @author_tolkien, @topic_fantasy, 1937, N'Có sẵn'),
(N'Clean Code', @author_martin, @topic_programming, 2008, N'Có sẵn'),
(N'Dune', @author_herbert, @topic_scifi, 1965, N'Có sẵn'),
(N'Chinh phục cuộc đời', @author_chuong, @topic_history, 2025, N'Có sẵn');

-- 5. Thêm một bản ghi mượn sách cho 'A Brief History of Time'
DECLARE @sach_muon_id INT = (SELECT MaSach FROM Sach WHERE TenSach = 'A Brief History of Time');

INSERT INTO MuonTra (MaSach, NguoiMuon, NgayHenTra, TrangThaiMuon) VALUES
(@sach_muon_id, 'Jane Doe', '2025-09-30', N'Đang mượn');
GO

PRINT 'Cơ sở dữ liệu QuanLyThuVienCaNhan đã được tạo và chèn dữ liệu mẫu thành công!';
-- Đặt lại mật khẩu cho tài khoản 'admin' là 'admin'
UPDATE TaiKhoan
SET MatKhau = 'admin'
WHERE TenDangNhap = 'admin';
GO

-- Đặt lại mật khẩu cho tài khoản 'user' là 'user'
UPDATE TaiKhoan
SET MatKhau = 'user'
WHERE TenDangNhap = 'user';
GO
