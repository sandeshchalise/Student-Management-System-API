This is a simple Student Management System Web API built with ASP.NET Core 9, Entity Framework Core (InMemory for demo), and a clean separation of Controllers -> Services -> Data.

The API exposes endpoints:
- `GET /api/students`
- `GET /api/students/{id}`
- `POST /api/students`
- `PUT /api/students/{id}`
- `DELETE /api/students/{id}`
- Similar endpoints for `/api/courses`
- `POST /api/enrollments?studentId={id}&courseId={id}`
- `GET /api/enrollments/student/{studentId}`

Swagger UI is available in Development at `/swagger`.
