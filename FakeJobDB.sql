CREATE DATABASE FakeJobDB;

USE FakeJobDB;

CREATE TABLE JobPosts
(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    CompanyName VARCHAR(100),
    Email VARCHAR(100),
    Salary DOUBLE,
    HasWebsite BOOLEAN,
    RiskScore INT,
    RiskLevel VARCHAR(50)
);