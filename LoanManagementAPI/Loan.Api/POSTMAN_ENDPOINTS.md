# Loan Management API - Postman Endpoints Guide

## Base URL
```
http://localhost:5196
```

## Authentication
**Note:** The API uses ASP.NET Core Identity API endpoints.

### Register User
```
POST /register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!",
  "firstName": "John",
  "lastName": "Doe",
  "role": "Customer"
}
```

### Login
```
POST /login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!"
}
```

**Response:** Returns token (save this as `{{token}}` variable in Postman)

---

## Admin Endpoints (`/api/admin`)
**All endpoints require:** `Authorization: Bearer {{token}}` and `Admin` role

### Customer Management
```
GET    /api/admin/customers                    - Get all customers
GET    /api/admin/customers/{id}               - Get customer by ID
PUT    /api/admin/customers/{id}               - Update customer
DELETE /api/admin/customers/{id}               - Delete customer
POST   /api/admin/customers/{id}/approve       - Approve customer
POST   /api/admin/customers/{id}/reject        - Reject customer
```

### Loan Officer Management
```
GET    /api/admin/officers                     - Get all officers
GET    /api/admin/officers/{id}                - Get officer by ID
POST   /api/admin/officers                     - Add officer
PUT    /api/admin/officers/{id}                - Update officer
DELETE /api/admin/officers/{id}                - Delete officer
POST   /api/admin/officers/{id}/approve        - Approve officer
POST   /api/admin/officers/{id}/reject         - Reject officer
```

### Loan Request Management
```
GET    /api/admin/loan-requests                - Get all loan requests
GET    /api/admin/loan-requests/{id}            - Get loan request by ID
PUT    /api/admin/loan-requests/{id}           - Update loan request
DELETE /api/admin/loan-requests/{id}           - Delete loan request
POST   /api/admin/loan-requests/{loanRequestId}/assign-officer/{officerId}  - Assign officer
```

### Background Verification
```
GET    /api/admin/verifications/background     - Get all background verifications
GET    /api/admin/verifications/background/{id} - Get by ID
POST   /api/admin/verifications/background     - Add verification
PUT    /api/admin/verifications/background/{id} - Update verification
DELETE /api/admin/verifications/background/{id} - Delete verification
```

### Loan Verification
```
GET    /api/admin/verifications/loan           - Get all loan verifications
GET    /api/admin/verifications/loan/{id}       - Get by ID
POST   /api/admin/verifications/loan           - Add verification
PUT    /api/admin/verifications/loan/{id}       - Update verification
DELETE /api/admin/verifications/loan/{id}      - Delete verification
```

### Feedback Question
```
GET    /api/admin/feedback/questions           - Get all questions
GET    /api/admin/feedback/questions/{id}       - Get by ID
POST   /api/admin/feedback/questions           - Add question
PUT    /api/admin/feedback/questions/{id}      - Update question
DELETE /api/admin/feedback/questions/{id}      - Delete question
GET    /api/admin/feedback/customer            - Get all customer feedbacks
DELETE /api/admin/feedback/customer/{id}      - Delete customer feedback
```

### Help Report
```
GET    /api/admin/help-reports                 - Get all help reports
GET    /api/admin/help-reports/{id}            - Get by ID
POST   /api/admin/help-reports                 - Add help report
PUT    /api/admin/help-reports/{id}            - Update help report
DELETE /api/admin/help-reports/{id}           - Delete help report
```

---

## Customer Endpoints (`/api/customer`)
**All endpoints require:** `Authorization: Bearer {{token}}` (except register and help reports)

### Profile Management
```
GET  /api/customer/profile                     - Get own profile
POST /api/customer/register                    - Register customer (No Auth)
PUT  /api/customer/profile                     - Update own profile
```

### Loan Request Management
```
GET  /api/customer/loan-requests               - Get own loan requests
GET  /api/customer/loan-requests/{id}          - Get own loan request by ID
POST /api/customer/loan-requests               - Create loan request
PUT  /api/customer/loan-requests/{id}         - Update own loan request
```

### Feedback
```
GET  /api/customer/feedback/questions         - Get active feedback questions
POST /api/customer/feedback                    - Submit feedback
GET  /api/customer/feedback                    - Get own feedbacks
PUT  /api/customer/feedback/{id}              - Update own feedback
```

### Help Reports
```
GET  /api/customer/help-reports                - Get all help reports (No Auth)
GET  /api/customer/help-reports/{id}          - Get help report by ID (No Auth)
```

---

## Loan Officer Endpoints (`/api/officer`)
**All endpoints require:** `Authorization: Bearer {{token}}` and `LoanOfficer` or `Admin` role

### Profile Management
```
GET  /api/officer/profile                      - Get own profile
PUT  /api/officer/profile                     - Update own profile
```

### Assigned Loan Requests
```
GET  /api/officer/loan-requests                - Get assigned loan requests
GET  /api/officer/loan-requests/{id}           - Get assigned loan request by ID
```

### Background Verifications
```
GET  /api/officer/verifications/background     - Get assigned background verifications
GET  /api/officer/verifications/background/{id} - Get by ID
PUT  /api/officer/verifications/background/{id} - Update verification
```

### Loan Verifications
```
GET  /api/officer/verifications/loan           - Get assigned loan verifications
GET  /api/officer/verifications/loan/{id}     - Get by ID
PUT  /api/officer/verifications/loan/{id}     - Update verification
```

---

## Postman Setup Instructions

1. **Import Collection:**
   - Open Postman
   - Click "Import" button
   - Select `LoanManagementAPI.postman_collection.json` file
   - Collection will be imported with all endpoints organized by role

2. **Set Environment Variables:**
   - The collection uses `{{baseUrl}}` variable (default: `http://localhost:5196`)
   - The collection uses `{{token}}` variable for authentication
   - After login, the token will be automatically saved (if test script is enabled)

3. **Authentication Flow:**
   - First, call the **Login** endpoint
   - Copy the token from the response
   - Set it as `{{token}}` variable in Postman collection variables
   - All subsequent requests will use this token automatically

4. **Testing Order:**
   - **Step 1:** Authentication → Login to get token
   - **Step 2:** Customer → Test customer operations
   - **Step 3:** Admin → Test admin operations (requires Admin role)
   - **Step 4:** Loan Officer → Test officer operations (requires LoanOfficer role)

---

## Request Body Examples

### Customer Registration
```json
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "phoneNumber": "1234567890",
  "address": "123 Main St",
  "city": "New York",
  "state": "NY",
  "zipCode": "10001",
  "status": "Pending",
  "userId": null
}
```

### Loan Request
```json
{
  "loanType": "Home",
  "loanAmount": 500000.00,
  "tenureMonths": 240,
  "interestRate": 6.5,
  "purpose": "To purchase a new home"
}
```

### Background Verification
```json
{
  "verificationType": "Credit Check",
  "details": "Credit score verification and background check",
  "status": "Pending",
  "loanRequestId": 1,
  "assignedOfficerId": null
}
```

### Loan Verification
```json
{
  "verificationDetails": "Document verification and income proof check",
  "status": "Pending",
  "remarks": null,
  "loanRequestId": 1,
  "assignedOfficerId": null
}
```

### Customer Feedback
```json
{
  "feedbackText": "Great service and quick processing!",
  "rating": 5,
  "questionId": 1
}
```

### Feedback Question
```json
{
  "questionText": "How satisfied are you with our service?",
  "questionType": "Rating",
  "isActive": true
}
```

### Help Report
```json
{
  "title": "How to Apply for a Loan",
  "content": "Step by step guide on how to apply for a loan...",
  "category": "Loan Application",
  "createdByUserId": null
}
```

---

## Notes

- **Authorization:** Most endpoints require `Authorization: Bearer {{token}}` header
- **Admin Only:** Admin endpoints require Admin role
- **Loan Officer:** Officer endpoints require LoanOfficer or Admin role
- **Content-Type:** POST/PUT requests require `Content-Type: application/json` header
- **Base URL:** Update `{{baseUrl}}` if your API runs on a different port
- **Token:** Save the token from login response and use it in `{{token}}` variable

---

## Status Values

### Customer/Loan Officer Status:
- `Pending`
- `Approved`
- `Rejected`

### Loan Request Status:
- `Pending`
- `Approved`
- `Rejected`
- `UnderVerification`

### Verification Status:
- `Pending`
- `Completed` / `Verified`
- `Failed` / `Rejected`

### Question Type:
- `Text`
- `Rating`
- `YesNo`

