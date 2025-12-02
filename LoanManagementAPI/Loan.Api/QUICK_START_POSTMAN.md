# Quick Start - Postman Collection Guide

## 🚀 Quick Setup (2 Minutes)

### Step 1: Import Collection

1. Open Postman
2. Click **Import** → Select `LoanManagementAPI.postman_collection.json`
3. Done! ✅

### Step 2: Set Variables

The collection automatically uses:

- `{{baseUrl}}` = `http://localhost:5196` (already set)
- `{{token}}` = (auto-saved after login)

---

## 📋 Essential Endpoints (Most Used)

### 1. **Check API Status** (No Auth)

```
GET /api
GET /api/health
```

### 2. **Authentication** (Do This First!)

```
POST /register
POST /login  ← Saves token automatically
```

### 3. **Customer Workflow** (5 Steps)

```
1. POST /api/customer/register
2. GET  /api/customer/profile
3. POST /api/customer/loan-requests
4. GET  /api/customer/loan-requests
5. POST /api/customer/feedback
```

### 4. **Admin Workflow** (Common Tasks)

```
1. GET  /api/admin/customers
2. POST /api/admin/customers/{id}/approve
3. GET  /api/admin/loan-requests
4. POST /api/admin/loan-requests/{id}/assign-officer/{officerId}
5. GET  /api/admin/stats
```

### 5. **Loan Officer Workflow** (3 Steps)

```
1. GET /api/officer/loan-requests
2. PUT /api/officer/verifications/background/{id}
3. PUT /api/officer/verifications/loan/{id}
```

---

## 🎯 Quick Reference by Role

### Customer (8 endpoints)

- Profile: `GET/PUT /api/customer/profile`
- Loans: `GET/POST/PUT /api/customer/loan-requests`
- Feedback: `GET/POST/PUT /api/customer/feedback`
- Help: `GET /api/customer/help-reports`

### Admin (20 endpoints)

- Customers: `GET/PUT/DELETE /api/admin/customers` + approve/reject
- Officers: `GET/POST/PUT/DELETE /api/admin/officers` + approve/reject
- Loans: `GET/PUT/DELETE /api/admin/loan-requests` + assign
- Verifications: `GET/POST/PUT/DELETE /api/admin/verifications/*`
- Feedback: `GET/POST/PUT/DELETE /api/admin/feedback/*`
- Reports: `GET/POST/PUT/DELETE /api/admin/help-reports`
- Stats: `GET /api/stats`

### Loan Officer (8 endpoints)

- Profile: `GET/PUT /api/officer/profile`
- Loans: `GET /api/officer/loan-requests`
- Background: `GET/PUT /api/officer/verifications/background`
- Loan: `GET/PUT /api/officer/verifications/loan`

---

## 🔥 Most Common Requests

### 1. Register & Login

```http
POST /register
{
  "email": "customer@test.com",
  "password": "Password123!",
  "firstName": "John",
  "lastName": "Doe"
}

POST /login
{
  "email": "customer@test.com",
  "password": "Password123!"
}
```

### 2. Create Loan Request

```http
POST /api/customer/loan-requests
Authorization: Bearer {{token}}
{
  "loanType": "Home",
  "loanAmount": 500000,
  "tenureMonths": 240,
  "interestRate": 6.5,
  "purpose": "Buy a house"
}
```

### 3. Approve Customer (Admin)

```http
POST /api/admin/customers/1/approve
Authorization: Bearer {{token}}
```

### 4. Assign Officer (Admin)

```http
POST /api/admin/loan-requests/1/assign-officer/1
Authorization: Bearer {{token}}
```

### 5. Update Verification (Officer)

```http
PUT /api/officer/verifications/background/1
Authorization: Bearer {{token}}
{
  "status": "Completed",
  "details": "All checks passed"
}
```

---

## 📁 Collection Organization

The collection is organized into folders:

```
📦 Loan Management API
├── 🔵 Main API (3 endpoints)
│   ├── Get API Info
│   ├── Health Check
│   └── Get Stats
├── 🔐 Authentication (2 endpoints)
│   ├── Register
│   └── Login
├── 👤 Customer (13 endpoints)
│   ├── Profile (3)
│   ├── Loan Requests (4)
│   ├── Feedback (4)
│   └── Help Reports (2)
├── 👨‍💼 Admin (40+ endpoints)
│   ├── Customers (6)
│   ├── Officers (7)
│   ├── Loan Requests (5)
│   ├── Verifications (10)
│   ├── Feedback (7)
│   └── Help Reports (5)
└── 👔 Loan Officer (8 endpoints)
    ├── Profile (2)
    ├── Loan Requests (2)
    ├── Background (3)
    └── Loan Verifications (3)
```

---

## 💡 Pro Tips

1. **Use Collections**: Group related requests in folders
2. **Save Responses**: Right-click → Save Response
3. **Use Variables**: `{{baseUrl}}` and `{{token}}` are auto-managed
4. **Test Scripts**: Login request auto-saves token
5. **Quick Search**: Press `Ctrl+F` to search endpoints
6. **Duplicate & Modify**: Right-click → Duplicate for similar requests

---

## 🐛 Troubleshooting

### Token Not Working?

1. Run **Login** request first
2. Check if token is saved in collection variables
3. Verify token hasn't expired

### 401 Unauthorized?

- Make sure you're logged in
- Check if token is in Authorization header
- Verify user has correct role

### 403 Forbidden?

- Check user role (Admin/Customer/LoanOfficer)
- Some endpoints require specific roles

### 404 Not Found?

- Verify `{{baseUrl}}` is correct
- Check if API is running on port 5196
- Ensure endpoint path is correct

---

## 📊 Testing Workflow

### Complete Customer Journey

```
1. Register → POST /register
2. Login → POST /login (saves token)
3. Get Profile → GET /api/customer/profile
4. Create Loan → POST /api/customer/loan-requests
5. Check Status → GET /api/customer/loan-requests
6. Submit Feedback → POST /api/customer/feedback
```

### Complete Admin Journey

```
1. Login as Admin → POST /login
2. View Customers → GET /api/admin/customers
3. Approve Customer → POST /api/admin/customers/1/approve
4. View Loans → GET /api/admin/loan-requests
5. Assign Officer → POST /api/admin/loan-requests/1/assign-officer/1
6. View Stats → GET /api/stats
```

### Complete Officer Journey

```
1. Login as Officer → POST /login
2. View Assigned Loans → GET /api/officer/loan-requests
3. Update Background → PUT /api/officer/verifications/background/1
4. Update Loan Verification → PUT /api/officer/verifications/loan/1
```

---

## 📝 Request Templates

### Customer Registration

```json
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com",
  "phoneNumber": "1234567890",
  "address": "123 Main St",
  "city": "New York",
  "state": "NY",
  "zipCode": "10001"
}
```

### Loan Request

```json
{
  "loanType": "Home",
  "loanAmount": 500000,
  "tenureMonths": 240,
  "interestRate": 6.5,
  "purpose": "Purchase new home"
}
```

### Feedback

```json
{
  "feedbackText": "Great service!",
  "rating": 5,
  "questionId": 1
}
```

---

**Total Endpoints: 60+** | **Essential: 15** | **Most Used: 8**
