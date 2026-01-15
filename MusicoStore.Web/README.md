# MusicoStore.Web - ASP.NET Core MVC with Identity

This is a simple ASP.NET Core MVC web application that implements user authentication using ASP.NET Core Identity.

## Features

- **User Registration**: New users can create accounts with username, email, and password
- **User Login**: Registered users can log in with their credentials
- **User Logout**: Authenticated users can log out
- **Password Validation**: Enforces password requirements (minimum 6 characters, requires digit and lowercase letter)
- **Persistent Login**: "Remember me" option for extended sessions
- **Identity Integration**: Uses the existing `User` model from DataAccessLayer that inherits from `IdentityUser<int>`

## Project Structure

```
MusicoStore.Web/
├── Controllers/
│   └── AccountController.cs      # Handles registration, login, logout
├── ViewModels/
│   ├── RegisterViewModel.cs      # Registration form model
│   └── LoginViewModel.cs         # Login form model
├── Views/
│   ├── Account/
│   │   ├── Register.cshtml      # Registration page
│   │   └── Login.cshtml         # Login page
│   └── Shared/
│       └── _Layout.cshtml       # Main layout with login/logout links
└── Program.cs                   # Identity and DbContext configuration
```

## How to Run

1. **Navigate to the project directory:**
   ```bash
   cd MusicoStore.Web
   ```

2. **Run the application:**
   ```bash
   dotnet run
   ```

3. **Open your browser and navigate to:**
   ```
   http://localhost:5000
   ```

## Database

- The application uses **SQLite** as the database provider
- Database file: `musicostore-web.db` (created automatically on first run)
- The application automatically applies migrations on startup
- Uses the existing `MusicoStoreDBContext` from the DataAccessLayer project

## Identity Configuration

The Identity system is configured with the following settings:

**Password Requirements:**
- Minimum length: 6 characters
- Requires at least one digit
- Requires at least one lowercase letter
- Does NOT require uppercase letters
- Does NOT require special characters

**User Settings:**
- Email must be unique
- Email confirmation is disabled
- Account confirmation is disabled

**Cookie Settings:**
- Cookie expires after 7 days
- Sliding expiration enabled
- Login path: `/Account/Login`
- Logout path: `/Account/Logout`

## Usage

### Register a New User

1. Click "Register" in the navigation bar
2. Fill in the registration form:
   - Username (required, 3-50 characters)
   - Email (required, valid email format)
   - First Name (optional)
   - Last Name (optional)
   - Password (required, minimum 6 characters)
   - Confirm Password (must match password)
3. Click "Register"
4. You will be automatically logged in and redirected to the home page

### Login

1. Click "Login" in the navigation bar
2. Enter your username and password
3. Optionally check "Remember me" for persistent login
4. Click "Login"
5. You will be redirected to the home page

### Logout

1. Click "Logout" button in the navigation bar when logged in
2. You will be logged out and redirected to the home page

## Navigation Bar

The navigation bar dynamically shows different options based on authentication status:

- **When not logged in:** Shows "Register" and "Login" links
- **When logged in:** Shows "Hello, [Username]!" and a "Logout" button

## Integration with Existing Project

This MVC project integrates with the existing MusicoStore solution:

- **Uses the same `User` model** from DataAccessLayer (which inherits from `IdentityUser<int>`)
- **Uses the same `MusicoStoreDBContext`** from DataAccessLayer
- **References DAL.SQLite.Migrations** for database migrations
- **Shares the same database schema** as the WebAPI project

## Notes

- This is a basic implementation focused on authentication functionality
- The application does not include authorization/role-based access control
- Email confirmation and two-factor authentication are not implemented
- This project can run independently or alongside the WebAPI project (on different ports)


## How to deploy
- Add Tag to the branch on GitLab
- Docker Image will be created and pushed to Azure Container Registery
- Then on VM do the following:
```
cp .env.example .env
```
change enviroment variables
```
docker compose up -d
```

That's it.