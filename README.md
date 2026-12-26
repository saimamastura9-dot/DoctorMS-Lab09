# DoctorMS – Lab 09
## Setup
1. Open DoctorMS.csproj in Visual Studio with .NET Framework 4.8 developer pack.
2. Run database/schema.sql once on (localdb)\MSSQLLocalDB.
3. Build and run the project.
4. Seed logins: admin / 1234, rahim / 1234, karim / 1234.
## Features
- Parameterized login, SHA-256 password hashing, account status.
- Registration with ErrorProvider, duplicate email and username checks.
- Abstract User subclasses, Session, polymorphic dashboards.
- Admin search, role filter, approve/suspend confirmation.
- Parameterized SQL input test.
Note: The security demonstration only runs parameterized queries; compare the unsafe example in the lab manual separately in a disposable environment.
