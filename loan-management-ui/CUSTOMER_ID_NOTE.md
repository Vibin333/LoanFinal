# Customer ID Note

## Important Implementation Note

The Customer components require a `customerId` to fetch loan requests and submit applications. Currently, the components use:

1. **LocalStorage**: Checks for `customerId` stored in localStorage
2. **Default Value**: Falls back to `1` for testing purposes

## To Properly Implement:

### Option 1: Store customerId during Login
After successful login, retrieve the customer's profile and store the `customerId`:

```typescript
// In login component or auth service
// After successful login, call an API to get customer by userId
// Then store: localStorage.setItem('customerId', customer.customerId.toString());
```

### Option 2: Create a User Profile Endpoint
Create an API endpoint that returns the current logged-in user's profile including:
- For Customer: Returns the `customerId`
- For Loan Officer: Returns the `officerId`
- For Admin: Returns admin information

### Option 3: Include in JWT Token
Include the `customerId` or `officerId` in the JWT token claims, then extract it after login.

## Current Implementation

The components will work for testing with:
- Manual localStorage entry: `localStorage.setItem('customerId', '1');`
- Or default value of `1` for testing

## Files Affected
- `loan-management-ui/src/app/components/customer/apply-loan/apply-loan.ts`
- `loan-management-ui/src/app/components/customer/view-loan-requests/view-loan-requests.ts`
- `loan-management-ui/src/app/components/customer/customer-help-section/customer-help-section.ts`
- `loan-management-ui/src/app/components/customer/customer-feedback/customer-feedback.ts`

