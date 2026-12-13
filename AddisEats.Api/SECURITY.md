# AddisEats API — Security Review

## 1. Overview

This document describes the security measures implemented in the AddisEats API as part of Day 63.

## 2. Authentication and Authorization

- JWT bearer authentication protects API endpoints.
- A fallback authorization policy requires authentication by default.
- Role-based authorization restricts order creation to customers.
- Resource-based authorization ensures customers can only access their own orders.
- Customer IDs are extracted from authenticated JWT claims.

## 3. Transport Security

- HTTPS redirection is enabled.
- HSTS is enabled outside the development environment.
- CORS restricts browser access to configured frontend origins.
- Security response headers are added through custom middleware.

## 4. Input Validation

- Request DTOs use validation attributes.
- Order requests require at least one item.
- Orders are limited to 50 items.
- Server-controlled properties such as CustomerId, Status, and order totals are not accepted as trusted client input.
- Pagination limits prevent excessively large data requests.

## 5. Injection Protection

The current application uses in-memory collections rather than a relational database.

When database integration is introduced, parameterized queries and Entity Framework Core LINQ queries should be used to prevent SQL injection.

## 6. Rate Limiting

Rate limiting is configured to reduce excessive requests.

| Policy | Limit |
|---|---|
| General | 100 requests per minute |
| Login | 5 requests per minute |

The login endpoint uses the stricter Login policy.

## 7. Secret Management

- JWT signing keys are stored using .NET User Secrets during development.
- Signing keys must not be committed to source control.
- Production secrets should be stored using a secure production secret-management solution.

## 8. Request Size Limits

Kestrel is configured with a maximum request body size of 2 MB.

## 9. Security Testing

The following scenarios were tested:

- Unauthenticated requests are rejected.
- Customers cannot access other customers' orders.
- Non-customer users cannot create customer orders.
- Invalid or missing resources return appropriate HTTP status codes.
- Excessive login requests receive HTTP 429.
- Extra request properties cannot override server-controlled values.
- Oversized order collections are rejected.

## 10. Future Improvements

- Integrate a production database with secure query handling.
- Implement refresh-token storage and revocation using persistent storage.
- Add stronger monitoring and security auditing.
- Configure production secrets outside application configuration.
- Introduce more granular authorization policies for restaurant and administrator operations.
- Consider account lockout and additional login-abuse protections.