# AWSLabsSmartParking Terminal API — Developer Reference

## Base URL
```
https://rws17kwpke.execute-api.ap-southeast-1.amazonaws.com/prod
```

## Authentication
All requests require the `x-api-key` header.

```
x-api-key: cVNCI0WTGg7cgOMorzuyK9OMH7XW90tEyiNqQus0
```

---

## Endpoints

### 1. POST /api/parking/validate-card

Validate if a card is active and eligible for use.

**Request:**
```json
{
  "cardId": "3123123123"
}
```

**Response (200 OK):**
```json
{
  "valid": true,
  "cardId": "3123123123",
  "cardType": "Registered",
  "status": "Active",
  "hasActiveSession": false
}
```

**Error (400):**
```json
{
  "success": false,
  "error": "INVALID_CARD",
  "message": "Card is not valid or inactive."
}
```

---

### 2. POST /api/parking/entry

Record a vehicle entry and create a parking session.

**Request:**
```json
{
  "cardId": "3123123123",
  "sessionId": "0000001",
  "entryDate": "06/17/2026",
  "entryTime": "08:30:00"
}
```

| Field | Format | Description |
|-------|--------|-------------|
| cardId | String (max 20) | Physical card ID |
| sessionId | String (7 digits) | Sequence number from terminal |
| entryDate | MM/DD/YYYY | Date from terminal |
| entryTime | HH:mm:ss | Time from terminal |

**Response (200 OK):**
```json
{
  "success": true,
  "sessionId": "P202606170000001",
  "cardId": "3123123123",
  "entryDateTime": "2026-06-17T08:30:00",
  "message": "Entry recorded successfully."
}
```

**Error (400 — Invalid Card):**
```json
{
  "success": false,
  "error": "INVALID_CARD",
  "message": "Card is not valid or inactive."
}
```

**Error (409 — Duplicate Session):**
```json
{
  "success": false,
  "error": "DUPLICATE_SESSION",
  "message": "Card already has an active parking session."
}
```

---

### 3. POST /api/parking/exit

Process vehicle exit, calculate fee, and authorize/deny exit.

**Request:**
```json
{
  "cardId": "3123123123",
  "sessionId": "0000001",
  "exitDate": "06/17/2026",
  "exitTime": "10:30:00",
  "modeOfPayment": "CASH"
}
```

| Field | Format | Description |
|-------|--------|-------------|
| cardId | String (max 20) | Physical card ID |
| sessionId | String (7 digits) | Same sequence number used at entry |
| exitDate | MM/DD/YYYY | Date from terminal |
| exitTime | HH:mm:ss | Time from terminal |
| modeOfPayment | "CASH" or "PREPAID" | Payment method |

**Response (200 OK — Exit Authorized):**
```json
{
  "success": true,
  "exitAuthorized": true,
  "sessionId": "P202606170000001",
  "cardId": "3123123123",
  "entryDateTime": "2026-06-17T08:30:00",
  "exitDateTime": "2026-06-17T10:30:00",
  "durationMinutes": 120,
  "feeAmount": 100.00,
  "paymentStatus": "Paid",
  "modeOfPayment": "CASH",
  "message": "Exit authorized. Thank you!"
}
```

**Error (402 — Payment Required, PREPAID mode only):**
```json
{
  "success": false,
  "exitAuthorized": false,
  "error": "PAYMENT_REQUIRED",
  "sessionId": "P202606170000001",
  "feeAmount": 100.00,
  "durationMinutes": 120,
  "message": "Payment required before exit. Fee: ₱100.00"
}
```

**Error (400 — Grace Period Expired, PREPAID mode only):**
```json
{
  "success": false,
  "exitAuthorized": false,
  "error": "GRACE_PERIOD_EXPIRED",
  "message": "Grace period expired. Please re-pay at the terminal or via mobile app."
}
```

---

### 4. GET /api/parking/session/{sessionId}

Get details of a parking session.

**URL Example:**
```
GET /api/parking/session/P202606170000001
```

**Response (200 OK):**
```json
{
  "sessionId": "P202606170000001",
  "cardId": "3123123123",
  "entryDateTime": "2026-06-17T08:30:00",
  "exitDateTime": null,
  "durationMinutes": null,
  "feeAmount": null,
  "status": "Active",
  "paymentStatus": "Pending"
}
```

**Error (404 — Not Found):**
```json
{
  "success": false,
  "error": "SESSION_NOT_FOUND",
  "message": "Parking session not found."
}
```

---

### 5. POST /api/parking/balance

Retrieve current balance for a registered parking card.

**Request:**
```json
{
  "cardId": "3123123123"
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "cardId": "3123123123",
  "cardType": "Registered",
  "balance": 500.00,
  "message": "Balance inquiry successful."
}
```

**Error (400 — Invalid Card):**
```json
{
  "success": false,
  "error": "INVALID_CARD",
  "message": "Card is not valid or inactive."
}
```

**Error (400 — Guest Card):**
```json
{
  "success": false,
  "error": "NOT_ELIGIBLE",
  "message": "Guest cards are not eligible for balance inquiry."
}
```

---

### 6. POST /api/parking/load

Load balance onto a registered parking card.

**Request:**
```json
{
  "cardId": "3123123123",
  "amount": 500.00,
  "modeOfPayment": "CASH"
}
```

| Field | Format | Description |
|-------|--------|-------------|
| cardId | String (max 20) | Physical card ID |
| amount | Decimal | Load amount (minimum ₱100) |
| modeOfPayment | "CASH" | Payment method for loading |

**Response (200 OK):**
```json
{
  "success": true,
  "cardId": "3123123123",
  "transactionId": "TXN20260617F7BD60",
  "loadAmount": 500.00,
  "previousBalance": 0.00,
  "newBalance": 500.00,
  "modeOfPayment": "CASH",
  "timestamp": "2026-06-17T02:42:35",
  "message": "Load successful. New balance: ₱500.00"
}
```

**Error (400 — Invalid Card):**
```json
{
  "success": false,
  "error": "INVALID_CARD",
  "message": "Card is not valid or inactive."
}
```

**Error (400 — Guest Card):**
```json
{
  "success": false,
  "error": "NOT_ELIGIBLE",
  "message": "Guest cards are not eligible for loading."
}
```

**Error (400 — Below Minimum):**
```json
{
  "success": false,
  "error": "INVALID_AMOUNT",
  "message": "Minimum load amount is ₱100."
}
```

---

### 7. POST /api/parking/transactions

Get transaction history for a card (parking fees + load transactions).

**Request:**
```json
{
  "cardId": "3123123123",
  "page": 1,
  "pageSize": 10
}
```

| Field | Format | Description |
|-------|--------|-------------|
| cardId | String (max 20) | Physical card ID |
| page | Integer (min 1) | Page number |
| pageSize | Integer (1-50) | Records per page |

**Response (200 OK):**
```json
{
  "success": true,
  "cardId": "3123123123",
  "totalRecords": 2,
  "page": 1,
  "pageSize": 10,
  "transactions": [
    {
      "transactionId": "f7bd60cf-b1c2-42bf-b93a-b16239d9f17e",
      "type": "LOAD",
      "sessionId": null,
      "amount": 500.00,
      "modeOfPayment": "LOAD",
      "status": "Paid",
      "entryDateTime": null,
      "exitDateTime": null,
      "durationMinutes": null,
      "timestamp": "2026-06-17T02:42:35"
    },
    {
      "transactionId": "28cbfdbc-254f-4f9b-ac59-c25e1abec938",
      "type": "PARKING",
      "sessionId": "P202606170000001",
      "amount": 100.00,
      "modeOfPayment": "CASH",
      "status": "Paid",
      "entryDateTime": "2026-06-17T08:30:00",
      "exitDateTime": "2026-06-17T10:30:00",
      "durationMinutes": 120,
      "timestamp": "2026-06-17T02:42:01"
    }
  ]
}
```

---

## Fee Calculation Rules

| Rule | Value |
|------|-------|
| Free parking | First 30 minutes |
| Hourly rate | ₱50 per hour (rounded up) |
| Daily maximum | ₱300 |
| Lost card penalty | ₱500 |
| Grace period (PREPAID) | 15 minutes after payment |

**Examples:**
| Entry | Exit | Duration | Fee |
|-------|------|----------|-----|
| 08:30 | 08:50 | 20 min | ₱0 (free) |
| 08:30 | 09:03 | 33 min | ₱50 (3 min billable → 1 hr) |
| 08:30 | 10:30 | 120 min | ₱100 (90 min billable → 2 hrs) |
| 08:00 | 18:00 | 600 min | ₱300 (capped at daily max) |

## Session ID Format

```
P + YYYYMMDD + 7-digit sequence
Example: P202606170000001
```

The terminal sends `sessionId` as 7 digits (e.g., `0000001`). The API prepends `P` + date to form the full 16-character session ID.

## Test Cards

| CardId | Type | Status |
|--------|------|--------|
| 3123123101 - 3123123107 | Registered | Active |
| 3123123108 - 3123123110 | Guest | Active |
| 3123123123 | Registered | Active (dev test card) |

---

## Error Codes Summary

| Code | HTTP Status | Description |
|------|-------------|-------------|
| INVALID_CARD | 400 | Card not found or inactive |
| DUPLICATE_SESSION | 409 | Card already has active session |
| NOT_ELIGIBLE | 400 | Guest card can't use balance features |
| INVALID_AMOUNT | 400 | Load amount below ₱100 minimum |
| PAYMENT_REQUIRED | 402 | PREPAID exit without payment |
| GRACE_PERIOD_EXPIRED | 400 | PREPAID exit after grace period |
| SESSION_NOT_FOUND | 404 | Session ID doesn't exist |
| NO_ACTIVE_SESSION | 404 | No active session for card at exit |
| VALIDATION_ERROR | 400 | Request field validation failed |
