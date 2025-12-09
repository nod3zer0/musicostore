# Admin User Management Guide

## Admin Credentials

The application automatically seeds an admin user on first run:

- **Username**: `admin`
- **Email**: `admin@musicostore.com`
- **Password**: `REDACTED`

## Accessing Admin Panel

1. Log in with the admin credentials
2. You'll see an **"Admin Panel"** link in the navigation bar
3. Click on it to access the User Management page

## Resetting User Passwords

1. Navigate to the Admin Panel
2. You'll see a list of all users in the system
3. Click the **"Reset Password"** button next to the user whose password you want to reset
4. Enter the new password (must meet password requirements):
   - At least 6 characters long
   - Contains at least one digit
   - Contains at least one lowercase letter
5. Confirm the new password
6. Click **"Reset Password"** to save

## Password Requirements

- Minimum length: 6 characters
- Requires at least one digit (0-9)
- Requires at least one lowercase letter (a-z)
- Does NOT require uppercase letters
- Does NOT require special characters

## Features

- **Role-Based Access**: Only users with the "Admin" role can access the admin panel
- **Secure Password Reset**: Uses ASP.NET Core Identity's password management
- **Audit Logging**: Password reset actions are logged
- **User Overview**: View all users with their basic information and status

## Security Notes

- The admin panel is protected by the `[Authorize(Roles = "Admin")]` attribute
- Non-admin users will receive an "Access Denied" error if they try to access admin endpoints
- Password changes are validated against Identity's password policy
- All admin actions are logged for audit purposes
