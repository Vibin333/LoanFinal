# 📦 Postman Collections - Simplified Guide

## 🎯 Two Collections Available

### 1. **Essential Collection** (Recommended for Quick Testing)
**File:** `LoanManagementAPI_ESSENTIAL.postman_collection.json`
- **15 endpoints only** - Most commonly used
- Perfect for quick testing and demos
- Organized by role with clear descriptions
- **Use this if:** You want to test quickly without overwhelming options

### 2. **Complete Collection** (Full API Coverage)
**File:** `LoanManagementAPI.postman_collection.json`
- **60+ endpoints** - Complete API coverage
- All CRUD operations for every entity
- Detailed request examples
- **Use this if:** You need access to all endpoints

---

## 🚀 Quick Start (2 Minutes)

### Step 1: Import Essential Collection
1. Open Postman
2. Click **Import** → Select `LoanManagementAPI_ESSENTIAL.postman_collection.json`
3. Done! ✅

### Step 2: Test API
1. Run **"1. Check API Health"** - Verify API is running
2. Run **"3. Login"** - Auto-saves your token
3. Start testing! 🎉

---

## 📋 Essential Endpoints (15 Total)

### 🚀 Quick Start (3 endpoints)
- ✅ Check API Health
- ✅ Get API Info  
- ✅ Login (auto-saves token)

### 👤 Customer (5 endpoints)
- Register Customer
- Get My Profile
- Create Loan Request
- Get My Loan Requests
- Submit Feedback

### 👨‍💼 Admin (6 endpoints)
- Get All Customers
- Approve Customer
- Get All Loan Requests
- Assign Officer to Loan
- Get All Officers
- Get Stats

### 👔 Loan Officer (4 endpoints)
- Get My Profile
- Get Assigned Loan Requests
- Update Background Verification
- Update Loan Verification

---

## 💡 Pro Tips

### 1. **Use Essential Collection First**
Start with the Essential collection to learn the basics, then switch to Complete collection when needed.

### 2. **Auto-Save Token**
The Login request automatically saves your token. No manual copying needed!

### 3. **Quick Search**
Press `Ctrl+F` in Postman to search for any endpoint by name.

### 4. **Duplicate & Modify**
Right-click any request → Duplicate → Modify for similar requests.

### 5. **Save Responses**
Right-click response → Save Response to keep examples.

---

## 🔄 When to Use Which Collection?

| Scenario | Use This Collection |
|----------|-------------------|
| Quick testing | Essential (15 endpoints) |
| Learning the API | Essential (15 endpoints) |
| Demo/Presentation | Essential (15 endpoints) |
| Full development | Complete (60+ endpoints) |
| Need all CRUD ops | Complete (60+ endpoints) |
| Production testing | Complete (60+ endpoints) |

---

## 📊 Collection Comparison

| Feature | Essential | Complete |
|---------|-----------|----------|
| **Endpoints** | 15 | 60+ |
| **File Size** | Small | Large |
| **Setup Time** | 2 min | 5 min |
| **Best For** | Quick testing | Full coverage |
| **Organization** | Simple | Detailed |
| **Examples** | Basic | Comprehensive |

---

## 🎯 Common Workflows

### Customer Journey (5 steps)
```
1. Register Customer
2. Login
3. Get My Profile
4. Create Loan Request
5. Submit Feedback
```

### Admin Journey (4 steps)
```
1. Login (as Admin)
2. Get All Customers
3. Approve Customer
4. Assign Officer to Loan
```

### Officer Journey (3 steps)
```
1. Login (as Officer)
2. Get Assigned Loan Requests
3. Update Verification Status
```

---

## 🐛 Troubleshooting

### Token Not Working?
1. Run **Login** request first
2. Check collection variables (top right in Postman)
3. Verify token is saved

### 401 Unauthorized?
- Make sure you ran Login first
- Check Authorization header is set

### 403 Forbidden?
- Verify user has correct role (Admin/Customer/LoanOfficer)

---

## 📝 Request Templates

All requests in Essential collection have:
- ✅ Pre-filled example data
- ✅ Correct headers
- ✅ Clear descriptions
- ✅ Auto-token management

Just import and start testing! 🚀

---

**Recommendation:** Start with **Essential Collection** for quick testing, then use **Complete Collection** when you need full API coverage.

