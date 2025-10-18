# CV Data System

A backend API system built with ASP.NET Core to manage CV data, including personal information, education history, and work experience.

## ER Diagram

```
                    +------------+
                    | Education  |
                    +------------+
                    | Id (PK)    |
                    | School     |
                    | Degree     |
                    | StartDate  |
                    | EndDate    |
                    | PersonId(FK)|
                    +------------+
                          ^
                          |
+-----------+             |
|  Person   |             |
+-----------+             |
| Id (PK)   |o------------+
| Name      |             |
| Description|            |
| Email     |             |
| Phone     |             |
+-----------+             |
                          |
                          |
                          |    +-----------------+
                          |    | WorkExperience  |
                          |--> +-----------------+
                               | Id (PK)         |
                               | JobTitle        |
                               | Company         |
                               | Description     |
                               | StartDate       |
                               | EndDate         |
                               | PersonId (FK)   |
                               +-----------------+
```

## Features

- CRUD operations for personal information, education, and work experience
- Entity Framework Core with Code-First approach
- Integration with GitHub API to fetch repository information
- Input validation with appropriate HTTP status codes
- Asynchronous operations for database and API calls

## API Endpoints

### People Endpoints
- GET /api/people - Get all people
- GET /api/people/{id} - Get a person by ID
- POST /api/people - Create a new person
- PUT /api/people/{id} - Update a person
- DELETE /api/people/{id} - Delete a person

### Education Endpoints
- GET /api/educations - Get all educations
- GET /api/educations/{id} - Get an education by ID
- POST /api/educations - Create a new education
- PUT /api/educations/{id} - Update an education
- DELETE /api/educations/{id} - Delete an education

### Work Experience Endpoints
- GET /api/work-experiences - Get all work experiences
- GET /api/work-experiences/{id} - Get a work experience by ID
- POST /api/work-experiences - Create a new work experience
- PUT /api/work-experiences/{id} - Update a work experience
- DELETE /api/work-experiences/{id} - Delete a work experience

### GitHub API Integration
- GET /api/github/{username} - Get the list of repositories for a GitHub user

## Technologies Used

- ASP.NET Core 8
- Entity Framework Core
- SQL Server
- Minimal API
- Code-First database approach
- HttpClient for external API integration 