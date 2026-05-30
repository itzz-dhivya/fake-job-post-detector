# Fake Job Post Detector

## Overview

Fake Job Post Detector is a C# .NET console application that helps identify potentially fraudulent job postings. The system analyzes job details such as company email, salary offered, and website availability to generate a risk score and classify the job post as Low Risk, Medium Risk, or High Risk.

## Features

* Analyze job postings
* Risk score calculation
* Email domain validation
* Website availability check
* Fraud risk classification
* MySQL database integration
* Store analysis results in database

## Technologies Used

* C#
* .NET
* Object-Oriented Programming (OOP)
* MySQL
* ADO.NET
* Git & GitHub

## Project Structure

FakeJobPostDetector

* Models

  * JobPost.cs
* Services

  * RiskAnalyzer.cs
  * DatabaseService.cs
* Utilities

  * ReportGenerator.cs
* Program.cs

## Database

Database: FakeJobDB

Table: JobPosts

Stores:

* Company Name
* Email
* Salary
* Website Availability
* Risk Score
* Risk Level

## Sample Output

Risk Score : 70

Result : High Risk - Potential Scam

## Future Enhancements

* Company blacklist detection
* Multiple job analysis
* Search job history
* ASP.NET Core MVC web version
* Email domain verification

## Author

Dhivya P
