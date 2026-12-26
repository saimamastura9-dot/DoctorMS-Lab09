## Database
```mermaid
erDiagram
  Users ||--o| Doctors : is
  Specialties ||--o{ Doctors : has
  Doctors ||--o{ Appointments : gets
  Users ||--o{ Appointments : books
```
## Navigation
```mermaid
flowchart LR
  Login --> Admin
  Login --> Doctor
  Login --> Patient
```
