# CRUD SOLID C# Template

![.NET](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![AWS](https://img.shields.io/badge/AWS-%23FF9900.svg?style=for-the-badge&logo=amazon-aws&logoColor=white)

**This is an opinionated boilerplate for AWS Serverless based on my experience migrating legacy systems to Cloud.**

## 🎯 Architectural Goals
This repository demonstrates the application of **SOLID** principles and **Clean Architecture** in a Serverless context. 

- **Domain-Driven**: Business logic is isolated from external frameworks.
- **Dependency Inversion**: High-level modules do not depend on low-level infrastructure (AWS SDKs).
- **Testability**: The separation of concerns allows for easy unit testing using Mocks.

## 📂 Structure
- `MyProject.Domain`: Entities and Repository Interfaces.
- `MyProject.Application`: Use Cases and DTOs.
- `MyProject.Infrastructure`: AWS DynamoDB implementation and persistence logic.
- `MyProject.Lambda`: Entry point for AWS Lambda events.
