USE LibraryManagementDB;
GO

INSERT INTO Books (Title, Author, Category, IsAvailable) VALUES
(N'Clean Code', N'Robert C. Martin', N'CNTT', 1),
(N'Design Patterns', N'Erich Gamma', N'CNTT', 1),
(N'Head First Java', N'Kathy Sierra', N'CNTT', 1),
(N'Sapiens', N'Yuval Noah Harari', N'Lịch Sử', 1),
(N'Đắc Nhân Tâm', N'Dale Carnegie', N'Kỹ Năng Sống', 1),
(N'Nhà Giả Kim', N'Paulo Coelho', N'Văn Học', 1),
(N'Tôi Thấy Hoa Vàng Trên Cỏ Xanh', N'Nguyễn Nhật Ánh', N'Văn Học', 1),
(N'Tư Duy Nhanh Và Chậm', N'Daniel Kahneman', N'Tâm Lý Học', 1),
(N'Cha Giàu Cha Nghèo', N'Robert Kiyosaki', N'Kinh Tế', 1),
(N'Từ Tốt Đến Vĩ Đại', N'Jim Collins', N'Kinh Tế', 1),
(N'Bản Đồ Tư Duy', N'Tony Buzan', N'Kỹ Năng Sống', 1),
(N'Lược Sử Thời Gian', N'Stephen Hawking', N'Khoa Học', 1),
(N'Bắt Trẻ Đồng Xanh', N'J.D. Salinger', N'Văn Học', 1),
(N'Người Đua Diều', N'Khaled Hosseini', N'Văn Học', 1),
(N'Tuổi Trẻ Đáng Giá Bao Nhiêu', N'Rosie Nguyễn', N'Kỹ Năng Sống', 1),
(N'Chiến Tranh Và Hòa Bình', N'Leo Tolstoy', N'Lịch Sử', 1),
(N'Tội Ác Và Hình Phạt', N'Fyodor Dostoevsky', N'Văn Học', 1),
(N'Nghệ Thuật Tinh Tế', N'Mark Manson', N'Tâm Lý Học', 1),
(N'Lập Trình Python Cơ Bản', N'Guido van Rossum', N'CNTT', 1),
(N'Hiểu Về Trái Tim', N'Minh Niệm', N'Tâm Lý Học', 1);

INSERT INTO Members (Name, StudentCode) VALUES
(N'Trần Văn C', N'SV003'),
(N'Lê Thị D', N'SV004'),
(N'Phạm Văn E', N'SV005'),
(N'Hoàng Thị F', N'SV006'),
(N'Vũ Văn G', N'SV007'),
(N'Đặng Thị H', N'SV008'),
(N'Bùi Văn I', N'SV009'),
(N'Đỗ Thị K', N'SV010'),
(N'Hồ Văn L', N'SV011'),
(N'Ngô Thị M', N'SV012'),
(N'Dương Văn N', N'SV013'),
(N'Lý Thị O', N'SV014'),
(N'Đào Văn P', N'SV015'),
(N'Đoàn Thị Q', N'SV016'),
(N'Vương Văn R', N'SV017'),
(N'Trịnh Thị S', N'SV018'),
(N'Đinh Văn T', N'SV019'),
(N'Lâm Thị U', N'SV020'),
(N'Phùng Văn V', N'SV021'),
(N'Mai Thị X', N'SV022');
GO
