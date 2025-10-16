USE ClientHRMDB;
GO

INSERT INTO Users (Username, PasswordHash, Role) VALUES ('admin', 'hashedpassword', 'HRAdmin');
GO