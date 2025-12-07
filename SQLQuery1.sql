Create Table  Users(
Id INT IDENTITY(1,1) PRIMARY KEY,
Username NVARCHAR(100) NOT NULL,
Password varchar(64)    
);
 Drop Table users;

 Insert Users(Username,Password) 
 Values('Ali','123456');