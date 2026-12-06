USE FestivalManagerDB;
GO

-- 1. Lookup tables: roles, genres and categories
INSERT INTO PersonRoles (Name, Description) VALUES
(N'Performer', N'Artists and DJs'),
(N'Crew',      N'Stage, sound, lighting, security and volunteers'),
(N'Vendor',    N'Food and merchandise stalls');

INSERT INTO Genres (Name) VALUES
(N'Pop'), (N'Rock'), (N'EDM'), (N'Hip-Hop'), (N'Jazz');

INSERT INTO Categories (Name) VALUES
(N'Food'), (N'Drinks'), (N'Merchandise'), (N'Snacks'), (N'Accessories'), (N'Desserts');

-- 2. Common data of the 10 participants (Id is generated: 1 to 10)
INSERT INTO People (FullName, Telephone, Email, RoleId) VALUES
(N'Nguyễn Minh Anh',     '0901234567',    'minhanh.nguyen@festival.vn', 1),  -- Id 1: Performer
(N'Trần Đức Khoa',       '0912345678',    'duckhoa.tran@festival.vn',   1),  -- Id 2: Performer
(N'Emily Carter',        '+447700900123', 'emily.carter@festival.vn',   1),  -- Id 3: Performer
(N'Kenji Tanaka',        '+819012345678', 'kenji.tanaka@festival.vn',   1),  -- Id 4: Performer
(N'Lê Văn Hùng',         '0987654321',    'vanhung.le@festival.vn',     2),  -- Id 5: Crew
(N'Phạm Thu Hà',         '0934567890',    'thuha.pham@festival.vn',     2),  -- Id 6: Crew
(N'Lucas Moreau',        '+33612345678',  'lucas.moreau@festival.vn',   2),  -- Id 7: Crew
(N'Hoàng Thị Mai Lan',   '0976543210',    'mailan.hoang@festival.vn',   3),  -- Id 8: Vendor
(N'Oliver Schmidt',      '+4915123456789','oliver.schmidt@festival.vn', 3),  -- Id 9: Vendor
(N'Sophie Laurent',      '+33698765432',  'sophie.laurent@festival.vn', 3);  -- Id 10: Vendor

-- 3. Role-specific data
INSERT INTO Performers (PersonId, Fee) VALUES
(1, 15000000), (2, 8000000), (3, 25000000), (4, 18000000);

INSERT INTO Crews (PersonId, HourlyRate, EmploymentType, WeeklyHours) VALUES
(5, 80000,  'FullTime', 40),
(6, 50000,  'PartTime', 16),
(7, 120000, 'FullTime', 32);

INSERT INTO Vendors (PersonId) VALUES (8), (9), (10);

-- 4. Link tables: each performer has 2 genres, each vendor has 3 categories
INSERT INTO PerformerGenres (PersonId, GenreId) VALUES
(1, 1), (1, 5),     -- Minh Anh: Pop, Jazz
(2, 3), (2, 4),     -- Duc Khoa: EDM, Hip-Hop
(3, 1), (3, 2),     -- Emily Carter: Pop, Rock
(4, 2), (4, 5);     -- Kenji Tanaka: Rock, Jazz

INSERT INTO VendorCategories (PersonId, CategoryId) VALUES
(8, 1), (8, 2), (8, 6),    -- Mai Lan: Food, Drinks, Desserts
(9, 3), (9, 5), (9, 2),    -- Oliver Schmidt: Merchandise, Accessories, Drinks
(10, 4), (10, 6), (10, 2); -- Sophie Laurent: Snacks, Desserts, Drinks
GO
