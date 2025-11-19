USE [dbKStore]
GO

-- =============================================
-- Script tạo bảng Voucher và các bảng liên quan
-- Tạo bởi: KStore System
-- Ngày: 2024
-- =============================================

-- Kiểm tra và tạo bảng Voucher
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Voucher]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Voucher](
        [idVoucher] [int] IDENTITY(1,1) NOT NULL,
        [codeVoucher] [varchar](50) NOT NULL,
        [nameVoucher] [nvarchar](200) NOT NULL,
        [description] [nvarchar](500) NULL,
        [discountType] [varchar](20) NOT NULL, -- 'Percentage' hoặc 'FixedAmount'
        [discountValue] [decimal](18, 2) NOT NULL,
        [maxDiscountAmount] [decimal](18, 2) NULL, -- Giới hạn số tiền giảm tối đa (cho phần trăm)
        [minOrderAmount] [decimal](18, 2) NULL, -- Giá trị đơn hàng tối thiểu
        [startDate] [datetime] NOT NULL,
        [endDate] [datetime] NOT NULL,
        [usageLimit] [int] NULL, -- Số lần sử dụng tối đa (NULL = không giới hạn)
        [usedCount] [int] NOT NULL DEFAULT 0, -- Số lần đã sử dụng
        [isActive] [bit] NOT NULL DEFAULT 1,
        [applyToAllProducts] [bit] NOT NULL DEFAULT 0, -- Áp dụng cho tất cả sản phẩm
        [createdDate] [datetime] NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_Voucher] PRIMARY KEY CLUSTERED ([idVoucher] ASC),
        CONSTRAINT [UK_Voucher_Code] UNIQUE ([codeVoucher])
    )
    PRINT 'Bảng Voucher đã được tạo thành công.'
END
ELSE
BEGIN
    PRINT 'Bảng Voucher đã tồn tại.'
END
GO

-- Kiểm tra và tạo bảng Product_Voucher (liên kết Voucher với Product)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Product_Voucher]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Product_Voucher](
        [idProduct] [int] NOT NULL,
        [idVoucher] [int] NOT NULL,
        CONSTRAINT [PK_Product_Voucher] PRIMARY KEY CLUSTERED ([idProduct] ASC, [idVoucher] ASC)
    )
    PRINT 'Bảng Product_Voucher đã được tạo thành công.'
END
ELSE
BEGIN
    PRINT 'Bảng Product_Voucher đã tồn tại.'
END
GO

-- Kiểm tra và tạo bảng VoucherUsage (lưu lịch sử sử dụng voucher)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherUsage]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[VoucherUsage](
        [idVoucherUsage] [int] IDENTITY(1,1) NOT NULL,
        [idVoucher] [int] NOT NULL,
        [idOrder] [int] NOT NULL,
        [idCustomer] [int] NOT NULL,
        [discountAmount] [decimal](18, 2) NOT NULL,
        [usedDate] [datetime] NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_VoucherUsage] PRIMARY KEY CLUSTERED ([idVoucherUsage] ASC)
    )
    PRINT 'Bảng VoucherUsage đã được tạo thành công.'
END
ELSE
BEGIN
    PRINT 'Bảng VoucherUsage đã tồn tại.'
END
GO

-- Thêm Foreign Keys cho Product_Voucher
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Product_Voucher_Product')
BEGIN
    ALTER TABLE [dbo].[Product_Voucher] WITH CHECK ADD CONSTRAINT [FK_Product_Voucher_Product] 
    FOREIGN KEY([idProduct]) REFERENCES [dbo].[Product] ([idProduct])
    ON DELETE CASCADE
    PRINT 'Foreign Key FK_Product_Voucher_Product đã được tạo.'
END
ELSE
BEGIN
    PRINT 'Foreign Key FK_Product_Voucher_Product đã tồn tại.'
END
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Product_Voucher_Voucher')
BEGIN
    ALTER TABLE [dbo].[Product_Voucher] WITH CHECK ADD CONSTRAINT [FK_Product_Voucher_Voucher] 
    FOREIGN KEY([idVoucher]) REFERENCES [dbo].[Voucher] ([idVoucher])
    ON DELETE CASCADE
    PRINT 'Foreign Key FK_Product_Voucher_Voucher đã được tạo.'
END
ELSE
BEGIN
    PRINT 'Foreign Key FK_Product_Voucher_Voucher đã tồn tại.'
END
GO

-- Thêm Foreign Keys cho VoucherUsage
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_VoucherUsage_Voucher')
BEGIN
    ALTER TABLE [dbo].[VoucherUsage] WITH CHECK ADD CONSTRAINT [FK_VoucherUsage_Voucher] 
    FOREIGN KEY([idVoucher]) REFERENCES [dbo].[Voucher] ([idVoucher])
    PRINT 'Foreign Key FK_VoucherUsage_Voucher đã được tạo.'
END
ELSE
BEGIN
    PRINT 'Foreign Key FK_VoucherUsage_Voucher đã tồn tại.'
END
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_VoucherUsage_Order')
BEGIN
    ALTER TABLE [dbo].[VoucherUsage] WITH CHECK ADD CONSTRAINT [FK_VoucherUsage_Order] 
    FOREIGN KEY([idOrder]) REFERENCES [dbo].[Order] ([idOrder])
    PRINT 'Foreign Key FK_VoucherUsage_Order đã được tạo.'
END
ELSE
BEGIN
    PRINT 'Foreign Key FK_VoucherUsage_Order đã tồn tại.'
END
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_VoucherUsage_Customer')
BEGIN
    ALTER TABLE [dbo].[VoucherUsage] WITH CHECK ADD CONSTRAINT [FK_VoucherUsage_Customer] 
    FOREIGN KEY([idCustomer]) REFERENCES [dbo].[Customer] ([idCustomer])
    PRINT 'Foreign Key FK_VoucherUsage_Customer đã được tạo.'
END
ELSE
BEGIN
    PRINT 'Foreign Key FK_VoucherUsage_Customer đã tồn tại.'
END
GO

-- Thêm cột idVoucher và discountAmount vào bảng Order (nếu chưa có)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Order]') AND name = 'idVoucher')
BEGIN
    ALTER TABLE [dbo].[Order]
    ADD [idVoucher] [int] NULL
    PRINT 'Cột idVoucher đã được thêm vào bảng Order.'
END
ELSE
BEGIN
    PRINT 'Cột idVoucher đã tồn tại trong bảng Order.'
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Order]') AND name = 'discountAmount')
BEGIN
    ALTER TABLE [dbo].[Order]
    ADD [discountAmount] [decimal](18, 2) NULL DEFAULT 0
    PRINT 'Cột discountAmount đã được thêm vào bảng Order.'
END
ELSE
BEGIN
    PRINT 'Cột discountAmount đã tồn tại trong bảng Order.'
END
GO

-- Thêm Foreign Key từ Order đến Voucher (nếu chưa có)
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Order_Voucher')
BEGIN
    ALTER TABLE [dbo].[Order] WITH CHECK ADD CONSTRAINT [FK_Order_Voucher] 
    FOREIGN KEY([idVoucher]) REFERENCES [dbo].[Voucher] ([idVoucher])
    PRINT 'Foreign Key FK_Order_Voucher đã được tạo.'
END
ELSE
BEGIN
    PRINT 'Foreign Key FK_Order_Voucher đã tồn tại.'
END
GO

-- Insert dữ liệu mẫu (chỉ insert nếu chưa có)
IF NOT EXISTS (SELECT * FROM [dbo].[Voucher] WHERE [codeVoucher] = 'WELCOME10')
BEGIN
    INSERT INTO [dbo].[Voucher] 
    ([codeVoucher], [nameVoucher], [description], [discountType], [discountValue], [maxDiscountAmount], [minOrderAmount], [startDate], [endDate], [usageLimit], [isActive], [applyToAllProducts])
    VALUES 
    ('WELCOME10', N'Giảm 10% cho khách hàng mới', N'Giảm 10% cho đơn hàng đầu tiên', 'Percentage', 10, 100000, 200000, GETDATE(), DATEADD(MONTH, 3, GETDATE()), 100, 1, 1)
    PRINT 'Đã thêm voucher mẫu: WELCOME10'
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Voucher] WHERE [codeVoucher] = 'SUMMER50K')
BEGIN
    INSERT INTO [dbo].[Voucher] 
    ([codeVoucher], [nameVoucher], [description], [discountType], [discountValue], [maxDiscountAmount], [minOrderAmount], [startDate], [endDate], [usageLimit], [isActive], [applyToAllProducts])
    VALUES 
    ('SUMMER50K', N'Giảm 50K mùa hè', N'Giảm 50,000đ cho đơn hàng từ 500,000đ', 'FixedAmount', 50000, NULL, 500000, GETDATE(), DATEADD(MONTH, 2, GETDATE()), NULL, 1, 1)
    PRINT 'Đã thêm voucher mẫu: SUMMER50K'
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Voucher] WHERE [codeVoucher] = 'FREESHIP')
BEGIN
    INSERT INTO [dbo].[Voucher] 
    ([codeVoucher], [nameVoucher], [description], [discountType], [discountValue], [maxDiscountAmount], [minOrderAmount], [startDate], [endDate], [usageLimit], [isActive], [applyToAllProducts])
    VALUES 
    ('FREESHIP', N'Miễn phí vận chuyển', N'Giảm 30,000đ phí ship', 'FixedAmount', 30000, NULL, 300000, GETDATE(), DATEADD(MONTH, 1, GETDATE()), 50, 1, 1)
    PRINT 'Đã thêm voucher mẫu: FREESHIP'
END
GO

PRINT '============================================='
PRINT 'Hoàn thành tạo bảng Voucher và các bảng liên quan!'
PRINT '============================================='
