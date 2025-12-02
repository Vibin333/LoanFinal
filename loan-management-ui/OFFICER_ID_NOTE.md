# Loan Officer ID Note

## Important Implementation Note

The Loan Officer components require an `officerId` to fetch assigned requests and verifications. Currently, the components use:

1. **LocalStorage**: Checks for `officerId` stored in localStorage
2. **Default Value**: Falls back to `1` for testing purposes

## To Properly Implement:

### Option 1: Store officerId during Login
After successful login, retrieve the loan officer's profile and store the `officerId`:

```typescript
// In login component or auth service
// After successful login, call an API to get loan officer by userId
// Then store: localStorage.setItem('officerId', officer.officerId.toString());
```

### Option 2: Create a User Profile Endpoint
Create an API endpoint that returns the current logged-in user's profile including:
- For Loan Officer: Returns the `officerId`
- For Customer: Returns the `customerId`
- For Admin: Returns admin information

### Option 3: Include in JWT Token
Include the `officerId` or `customerId` in the JWT token claims, then extract it after login.

## Current Implementation

The components will work for testing with:
- Manual localStorage entry: `localStorage.setItem('officerId', '1');`
- Or default value of `1` for testing

## Files Affected
- `loan-management-ui/src/app/components/loanofficer/assigned-loan-requests/assigned-loan-requests.ts`
- `loan-management-ui/src/app/components/loanofficer/loan-verification-update/loan-verification-update.ts`

