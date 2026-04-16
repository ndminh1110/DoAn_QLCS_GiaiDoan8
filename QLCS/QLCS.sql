use QLCS

-- Xóa dữ liệu các bảng cũ (Nếu có)
delete from TaiKhoan
delete from TacGia
delete from CaSi
delete from Single
delete from Album
delete from Show
delete from AlbumSingle
delete from ShowCaSi

select * from TaiKhoan
select * from TacGia
select * from CaSi
select * from Single
select * from Album
select * from AlbumSingle
select * from Show
select * from ShowCaSi

INSERT INTO TaiKhoan (TaiKhoanId, TenDangNhap, MatKhau, VaiTro, TrangThai) VALUES
('TK0001', 'admin', '123', N'Admin', 1),
('TK0002', 'user', '123', N'User', 1),
('TK0003', 'users', '123', N'User', 0)


INSERT INTO TacGia (TacGiaId, TenTG, SDT, GTinh, NgSinh, DChi) VALUES
('TG0001', N'Trịnh Công Sơn', '0901234567', N'Nam', '1939-02-28', N'Huế, Việt Nam'),
('TG0002', N'Phan Huỳnh Điểu', '0912345678', N'Nam', '1924-11-11', N'Đà Nẵng, Việt Nam'),
('TG0003', N'Tiên Cookie', '0987654321', N'Nữ', '1994-07-26', N'Hà Nội, Việt Nam'),
('TG0004', N'Khắc Hưng', '0933445566', N'Nam', '1992-12-12', N'Yên Bái, Việt Nam'),
('TG0005', N'Hứa Kim Tuyền', '0944556677', N'Nam', '1995-01-08', N'Hồ Chí Minh, Việt Nam'),
('TG0006', N'tlinh', '0999999999', N'Nữ', '2000-10-07', N'Hà Nội, Việt Nam'),
('TG0007', N'Grey D', '0199999999', N'Nam', '2000-12-11', N'Quãng Ngãi, Việt Nam'),
('TG0008', N'HIEUTHUHAI', '0299999999', N'Nam', '1999-09-28', N'Hồ Chí Minh, Việt Nam'),
('TG0009', N'Phùng Khánh Linh', '0599999999', N'Nữ', '2000-05-07', N'Bắc Giang, Việt Nam')




INSERT INTO CaSi (CaSiId, TenCS, GTinh, NgSinh, SDT, DChi, CatXe) VALUES
('CS0001', N'tlinh', N'Nữ', '2000-10-07', '0999999999', N'Hà Nội, Việt Nam', 500000000),
('CS0002', N'Grey D', N'Nam', '2000-12-11', '0199999999', N'Quãng Ngãi, Việt Nam', 100000000),
('CS0003', N'HIEUTHUHAI', N'Nam', '1999-09-28', '0299999999', N'Hồ Chí Minh, Việt Nam', 600000000),
('CS0004', N'Negav', N'Nam', '2000-04-12', '0399999999', N'Hồ Chí Minh, Việt Nam', 300000000),
('CS0005', N'MCK', N'Nam', '1999-03-02', '0499999999', N'Hà Nội, Việt Nam', 350000000),
('CS0006', N'Phùng Khánh Linh', N'Nữ', '2000-05-07', '0599999999', N'Bắc Giang, Việt Nam', 150000000),
('CS0007', N'Wrxdie', N'Nam', '2000-02-10', '0699999999', N'Hà Nội, Việt Nam', 200000000),
('CS0008', N'Marzuz', N'Nữ', '2000-02-14', '0799999999', N'Hà Nội, Việt Nam', 50000000),
('CS0009', N'Obito', N'Nam', '2000-09-20', '0899999999', N'Hồ Chí Minh, Việt Nam', 100000000),
('CS0010', N'Vstra', N'Nữ', '2001-07-02', '0919999999', N'Hà Nội, Việt Nam', 100000000),
('CS0011', N'LowG', N'Nam', '1997-07-23', '0929999999', N'Hà Nội, Việt Nam', 400000000),
('CS0012', N'WrenEvan', N'Nam', '2001-11-19', '0939999999', N'Hà Nội, Việt Nam', 250000000),
('CS0013', N'Soobin Hoàng Sơn', N'Nam', '1992-09-11', '0949999999', N'Hà Nội, Việt Nam', 1000000000),
('CS0014', N'Amee', N'Nữ', '2000-03-20', '0959999999', N'Hà Nội, Việt Nam', 250000000),
('CS0015', N'Mono', N'Nam', '2000-01-21', '0969999999', N'Thái Bình, Việt Nam', 250000000),
('CS0016', N'Quân Ap', N'Nam', '1997-01-24', '0979999999', N'Hà Nội, Việt Nam', 300000000),
('CS0017', N'Pháo', N'Nữ', '2003-03-28', '0989999999', N'Tuyên Quang, Việt Nam', 250000000),
('CS0018', N'Pháp Kiều', N'Nam', '2001-11-20', '0991999999', N'Vĩnh Long, Việt Nam', 250000000),
('CS0019', N'WOKEUP', N'Nam', '2001-08-20', '0992999999', N'Đà Nẵng, Việt Nam', 50000000),
('CS0020', N'2Pillz', N'Nam', '1999-11-20', '0993999999', N'Hải Phòng, Việt Nam', 50000000),
('CS0021', N'Bray', N'Nam', '1993-10-11', '0993999999', N'Hồ Chí Minh, Việt Nam', 500000000),
('CS0022', N'Thành Luke', N'Nam', '1998-08-11', '0994999999', N'Hồ Chí Minh, Việt Nam', 30000000)




INSERT INTO Single (BaiHatId, TenBH, CaSiId, TacGiaId, NgPhatHanh, CaSiHoTroId) VALUES
--ÁI
('BH0001', N'tình yêu có nghĩa là gì?', 'CS0001', 'TG0006', '2023-08-16', NULL),
('BH0002', N'người đẹp ngủ',            'CS0001', 'TG0006', '2023-08-16', NULL),
('BH0003', N'người điên',				'CS0001', 'TG0006', '2023-08-16', NULL),
('BH0004', N'kho báu đánh rơi',			'CS0001', 'TG0006', '2023-08-16', 'CS0002'), -- GREY D
('BH0005', N'ái',						'CS0001', 'TG0006', '2023-08-16', NULL),
('BH0006', N'làm lành chữa tình',		'CS0001', 'TG0006', '2023-08-16', NULL),
('BH0007', N'thế giới thần tiên',		'CS0001', 'TG0006', '2023-08-16', NULL),
('BH0008', N'những đốm sáng',			'CS0001', 'TG0006', '2023-08-16', NULL),
('BH0009', N'nữ siêu anh hùng',			'CS0001', 'TG0006', '2023-08-16', NULL),
('BH0010', N'ghệ sĩ dấu của em đi',		'CS0001', 'TG0006', '2023-08-16', 'CS0019'), -- WOKEUP
('BH0011', N'nếu lúc đó',				'CS0001', 'TG0006', '2023-08-16', 'CS0020'), -- 2pillz
('BH0012', N'kết thúc = mở đầu',		'CS0001', 'TG0006', '2023-08-16', NULL),

-- AI CUNG PHAI BAT DAu TU DAU DO
('BH0013', N'Ai Cũng Phải Bắt Đầu Từ Đâu Đó', 'CS0003', 'TG0008', '2023-10-16', NULL),
('BH0014', N'Giờ Thì Ai Cười',                'CS0003', 'TG0008', '2023-10-16', NULL),
('BH0015', N'Không Phải Gu',                  'CS0003', 'TG0008', '2023-10-16', 'CS0021'), -- Bray
('BH0016', N'Siêu Sao',                       'CS0003', 'TG0008', '2023-10-16', NULL),
('BH0017', N'Đi Họp Lớp',                     'CS0003', 'TG0008', '2023-10-16', NULL),
('BH0018', N'Không Thể Say',                  'CS0003', 'TG0008', '2023-10-16', NULL),
('BH0019', N'Exit Sign',                      'CS0003', 'TG0008', '2023-10-16', 'CS0008'), -- marzuz
('BH0020', N'Visa Interlude',                 'CS0003', 'TG0008', '2023-10-16', NULL),
('BH0021', N'Sắp Nổi Tiếng',                  'CS0003', 'TG0008', '2023-10-16', NULL),
('BH0022', N'KPI',                            'CS0003', 'TG0008', '2023-10-16', NULL),
('BH0023', N'Everything Will Be Okay',        'CS0003', 'TG0008', '2023-10-16', NULL),
('BH0024', N'Cho Em An Toàn',                 'CS0003', 'TG0008', '2023-10-16', NULL),
('BH0025', N'NOLOVENOLIFE',                   'CS0003', 'TG0008', '2023-10-16', NULL),

--GIUA MOT VAN NGUOI
('BH0026', N'Grief Is The Price You Pay For Love', 'CS0006', 'TG0009', '2025-10-18', NULL),
('BH0027', N'Hiện Thực Phũ Phàng',                 'CS0006', 'TG0009', '2025-10-18', NULL),
('BH0028', N'Công Cụ',                             'CS0006', 'TG0009', '2025-10-18', NULL),
('BH0029', N'Anh Là Thằng Tồi',                    'CS0006', 'TG0009', '2025-10-18', NULL),
('BH0030', N'Linh Cảm',                            'CS0006', 'TG0009', '2025-10-18', NULL),
('BH0031', N'Ám Ảnh Về Anh',                       'CS0006', 'TG0009', '2025-10-18', NULL),
('BH0032', N'Ước Anh Tan Nát Con Tim',             'CS0006', 'TG0009', '2025-10-18', NULL),
('BH0033', N'Điều Em Không Muốn',                  'CS0006', 'TG0009', '2025-10-18', NULL),
('BH0034', N'Hãy Nói Anh Sai Rồi',                 'CS0006', 'TG0009', '2025-10-18', NULL),
('BH0035', N'Khóc Block',                          'CS0006', 'TG0009', '2025-10-18', NULL),
('BH0036', N'Tâm Sự Với Đêm Một Mình',             'CS0006', 'TG0009', '2025-10-18', NULL),
('BH0037', N'Em Đau',                              'CS0006', 'TG0009', '2025-10-18', 'CS0022');

--INSERT INTO Album (AlbumId, TenAlbum, CSId, NgPhatHanh, CaSiId) VALUES
INSERT [dbo].[Album] ([AlbumId], [TenAlbum], [CSId], [NgPhatHanh], [CaSiId]) VALUES (N'Album0001', N'Ái', N'CS0001', CAST(N'2023-08-16T21:00:58.5540000' AS DateTime2), NULL)
INSERT [dbo].[Album] ([AlbumId], [TenAlbum], [CSId], [NgPhatHanh], [CaSiId]) VALUES (N'Album0002', N'Ai cũng phải bắt đầu từ đâu đó', N'CS0003', CAST(N'2023-10-16T21:05:42.4500000' AS DateTime2), NULL)
GO

--INSERT INTO AlbumSingle (AlbumId, BaiHatId) VALUES
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0001', N'BH0001')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0001', N'BH0002')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0001', N'BH0003')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0001', N'BH0004')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0001', N'BH0005')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0001', N'BH0006')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0001', N'BH0007')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0001', N'BH0008')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0001', N'BH0009')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0001', N'BH0010')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0001', N'BH0011')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0001', N'BH0012')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0013')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0014')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0015')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0016')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0017')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0018')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0019')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0020')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0021')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0022')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0023')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0024')
INSERT [dbo].[AlbumSingle] ([AlbumId], [BaiHatId]) VALUES (N'Album0002', N'BH0025')
GO

--INSERT INTO Show (ShowId, TenShow, NgDien, GiaVe, SoLuong) VALUES
INSERT [dbo].[Show] ([ShowId], [TenShow], [NgDien], [GiaVe], [SoLuong]) VALUES (N'Show0001', N'Genfest 2023', CAST(N'2026-03-30T21:08:43.2825140' AS DateTime2), 300000, 2000)
INSERT [dbo].[Show] ([ShowId], [TenShow], [NgDien], [GiaVe], [SoLuong]) VALUES (N'Show0002', N'1900 le darjon', CAST(N'2026-03-30T21:09:23.3736243' AS DateTime2), 600000, 3000)
GO

--INSERT INTO ShowCaSi (ShowId, CaSiId, CatXe) VALUES
INSERT [dbo].[ShowCaSi] ([ShowId], [CaSiId]) VALUES (N'Show0001', N'CS0001')
INSERT [dbo].[ShowCaSi] ([ShowId], [CaSiId]) VALUES (N'Show0002', N'CS0001')
INSERT [dbo].[ShowCaSi] ([ShowId], [CaSiId]) VALUES (N'Show0001', N'CS0002')
INSERT [dbo].[ShowCaSi] ([ShowId], [CaSiId]) VALUES (N'Show0001', N'CS0003')
INSERT [dbo].[ShowCaSi] ([ShowId], [CaSiId]) VALUES (N'Show0001', N'CS0005')
INSERT [dbo].[ShowCaSi] ([ShowId], [CaSiId]) VALUES (N'Show0002', N'CS0006')
INSERT [dbo].[ShowCaSi] ([ShowId], [CaSiId]) VALUES (N'Show0002', N'CS0008')
INSERT [dbo].[ShowCaSi] ([ShowId], [CaSiId]) VALUES (N'Show0002', N'CS0019')
INSERT [dbo].[ShowCaSi] ([ShowId], [CaSiId]) VALUES (N'Show0002', N'CS0022')
GO