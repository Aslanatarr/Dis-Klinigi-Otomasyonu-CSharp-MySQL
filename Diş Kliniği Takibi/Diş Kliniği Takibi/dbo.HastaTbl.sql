CREATE TABLE [dbo].[HastaTbl]
(
	[HId] INT NOT NULL PRIMARY KEY IDENTITY(1000, 1), 
    [HAd] VARCHAR(50) NOT NULL, 
    [HTelefon] VARCHAR(50) NOT NULL, 
    [HAdres] VARCHAR(50) NOT NULL, 
    [HDTarih] DATE NOT NULL, 
    [HCinsiyet] VARCHAR(50) NOT NULL, 
    [HAlerji] VARCHAR(50) NOT NULL
)
