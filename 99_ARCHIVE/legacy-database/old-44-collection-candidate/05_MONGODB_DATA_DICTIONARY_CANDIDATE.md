# MongoDB Data Dictionary — 44-collection candidate

**Status:** CANDIDATE / review only. Generated from `01_init_test_database.js`; not runtime-verified.

**Collections:** 44 business collections. **SQL mapping:** 56 tables / 432 source columns.

## `accounts`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `username` | string | Yes |  |
| `email` | string | Yes |  |
| `passwordHash` | string | Yes |  |
| `status` | string | Yes |  |
| `lastLoginAt` | date | null | No |  |
| `createdAt` | date | Yes |  |
| `updatedAt` | date | Yes |  |
| `_id` | objectId | Yes |  |


## `roles`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `code` | string | Yes |  |
| `name` | string | Yes |  |
| `description` | string | null | No |  |
| `_id` | objectId | Yes |  |


## `permissions`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `code` | string | Yes |  |
| `name` | string | Yes |  |
| `permissionGroup` | string | null | No |  |
| `description` | string | null | No |  |
| `_id` | objectId | Yes |  |


## `accountRoles`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `accountId` | objectId | Yes |  |
| `roleId` | objectId | Yes |  |
| `assignedAt` | date | Yes |  |
| `_id` | objectId | Yes |  |


## `rolePermissions`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `roleId` | objectId | Yes |  |
| `permissionId` | objectId | Yes |  |
| `_id` | objectId | Yes |  |


## `employees`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `accountId` | objectId | Yes |  |
| `employeeCode` | string | Yes |  |
| `fullName` | string | Yes |  |
| `dateOfBirth` | date | null | No |  |
| `gender` | string | null | No |  |
| `phone` | string | null | No |  |
| `address` | string | null | No |  |
| `hiredAt` | date | null | No |  |
| `status` | string | Yes |  |
| `note` | string | null | No |  |
| `_id` | objectId | Yes |  |


## `departments`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `code` | string | Yes |  |
| `name` | string | Yes |  |
| `description` | string | null | No |  |
| `responsibilityArea` | string | null | No |  |
| `status` | string | Yes |  |
| `createdAt` | date | Yes |  |
| `_id` | objectId | Yes |  |


## `employeeDepartments`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `employeeId` | objectId | Yes |  |
| `departmentId` | objectId | Yes |  |
| `departmentRole` | string | Yes |  |
| `startDate` | date | Yes |  |
| `endDate` | date | null | No |  |
| `status` | string | Yes |  |
| `_id` | objectId | Yes |  |


## `guideSpecialties`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `employeeId` | objectId | Yes |  |
| `specialtyName` | string | Yes |  |
| `level` | string | null | No |  |
| `note` | string | null | No |  |
| `_id` | objectId | Yes |  |


## `languages`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `code` | string | Yes |  |
| `name` | string | Yes |  |
| `status` | string | Yes |  |
| `_id` | objectId | Yes |  |


## `employeeLanguages`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `employeeId` | objectId | Yes |  |
| `languageId` | objectId | Yes |  |
| `proficiencyLevel` | string | null | No |  |
| `_id` | objectId | Yes |  |


## `customers`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `accountId` | objectId | Yes |  |
| `customerCode` | string | Yes |  |
| `fullName` | string | Yes |  |
| `dateOfBirth` | date | null | No |  |
| `gender` | string | null | No |  |
| `phone` | string | null | No |  |
| `address` | string | null | No |  |
| `nationality` | string | null | No |  |
| `createdAt` | date | Yes |  |
| `_id` | objectId | Yes |  |


## `countries`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `code` | string | Yes |  |
| `name` | string | Yes |  |
| `status` | string | Yes |  |
| `_id` | objectId | Yes |  |


## `provinces`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `countryId` | objectId | Yes |  |
| `code` | string | null | No |  |
| `name` | string | Yes |  |
| `status` | string | Yes |  |
| `_id` | objectId | Yes |  |


## `locations`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `provinceId` | objectId | Yes |  |
| `code` | string | null | No |  |
| `name` | string | Yes |  |
| `address` | string | null | No |  |
| `description` | string | null | No |  |
| `locationType` | string | null | No |  |
| `status` | string | Yes |  |
| `_id` | objectId | Yes |  |


## `tourTypes`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `code` | string | Yes |  |
| `name` | string | Yes |  |
| `description` | string | null | No |  |
| `status` | string | Yes |  |
| `createdAt` | date | Yes |  |
| `updatedAt` | date | Yes |  |
| `_id` | objectId | Yes |  |


## `tours`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `code` | string | Yes |  |
| `name` | string | Yes |  |
| `shortDescription` | string | null | No |  |
| `description` | string | null | No |  |
| `durationDays` | int | Yes |  |
| `durationNights` | int | Yes |  |
| `adultPrice` | decimal | Yes |  |
| `childPrice` | decimal | null | No |  |
| `infantPrice` | decimal | null | No |  |
| `minGroupSize` | int | Yes |  |
| `maxGroupSize` | int | null | No |  |
| `tourTypeId` | objectId | Yes |  |
| `status` | string (enum: NHAP, CHO_DUYET, DA_DUYET, CONG_KHAI, NGUNG_BAN, TU_CHOI) | Yes |  |
| `createdByEmployeeId` | objectId | Yes |  |
| `approvedByEmployeeId` | objectId | null | No |  |
| `createdAt` | date | Yes |  |
| `approvedAt` | date | null | No |  |
| `_id` | objectId | Yes |  |
| `destinations` | array<object> | No | Embedded fields: `locationId` (objectId), `order` (int), `note` (string | null), `_id` (objectId); required: _id, locationId, order |


## `departures`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `tourId` | objectId | Yes |  |
| `code` | string | Yes |  |
| `startDate` | date | Yes |  |
| `endDate` | date | Yes |  |
| `capacity` | int (minimum=1) | Yes |  |
| `bookedSeats` | int (minimum=0) | Yes |  |
| `adultPrice` | decimal | Yes |  |
| `childPrice` | decimal | null | No |  |
| `infantPrice` | decimal | null | No |  |
| `status` | string (enum: MOI_TAO, MO_DANG_KY, DA_DAY, DONG_DANG_KY, DA_KHOI_HANH, DANG_DI, DA_HOAN_THANH, DA_HUY) | Yes |  |
| `createdAt` | date | Yes |  |
| `_id` | objectId | Yes |  |
| `itinerary` | array<object> | No | Embedded fields: `day` (int), `title` (string), `content` (string | null), `locationId` (objectId | null), `startTime` (string | null (pattern=^(?:[01]\d|2[0-3]):[0-5]\d(?::[0-5]\d)?$)), `endTime` (string | null (pattern=^(?:[01]\d|2[0-3]):[0-5]\d(?::[0-5]\d)?$)), `order` (int), `_id` (objectId); required: _id, day, title, order |


## `guideAssignments`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `departureId` | objectId | Yes |  |
| `employeeId` | objectId | Yes |  |
| `role` | string | Yes |  |
| `assignedAt` | date | Yes |  |
| `status` | string | Yes |  |
| `note` | string | null | No |  |
| `_id` | objectId | Yes |  |


## `tourProgress`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `departureId` | objectId | Yes |  |
| `employeeId` | objectId | Yes |  |
| `itineraryItemId` | objectId | null | No |  |
| `content` | string | Yes |  |
| `updatedAt` | date | Yes |  |
| `_id` | objectId | Yes |  |
| `attachments` | array<object> | No | Embedded fields: `fileUrl` (string), `description` (string | null), `_id` (objectId); required: _id, fileUrl |


## `cancellationPolicies`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `name` | string | Yes |  |
| `description` | string | null | No |  |
| `status` | string | Yes |  |
| `effectiveFrom` | date | Yes |  |
| `endDate` | date | null | No |  |
| `_id` | objectId | Yes |  |
| `rules` | array<object> | No | Embedded fields: `fromDays` (int), `toDays` (int | null), `refundPercentage` (decimal (minimum=0; maximum=100)), `note` (string | null), `_id` (objectId); required: _id, fromDays, refundPercentage |


## `bookings`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `code` | string | Yes |  |
| `customerId` | objectId | Yes |  |
| `departureId` | objectId | Yes |  |
| `cancellationPolicyId` | objectId | null | No |  |
| `bookedAt` | date | Yes |  |
| `holdExpiresAt` | date | null | No |  |
| `adultCount` | int | Yes |  |
| `childCount` | int | Yes |  |
| `infantCount` | int | Yes |  |
| `totalPassengers` | int (minimum=1) | Yes |  |
| `adultPrice` | decimal | Yes |  |
| `childPrice` | decimal | null | No |  |
| `infantPrice` | decimal | null | No |  |
| `totalAmount` | decimal | Yes |  |
| `status` | string (enum: CHO_THANH_TOAN, DA_THANH_TOAN, DA_XAC_NHAN, HOAN_THANH, DA_HUY, HET_HAN) | Yes |  |
| `note` | string | null | No |  |
| `_id` | objectId | Yes |  |
| `passengers` | array<object> | No | Embedded fields: `fullName` (string), `dateOfBirth` (date | null), `gender` (string | null), `passengerType` (string), `identityNumber` (string | null), `nationality` (string | null), `phone` (string | null), `email` (string | null), `isContactPerson` (bool), `note` (string | null), `_id` (objectId); required: _id, fullName, passengerType, isContactPerson |


## `payments`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `bookingId` | objectId | Yes |  |
| `transactionCode` | string | Yes |  |
| `amount` | decimal | Yes |  |
| `paymentMethod` | string | Yes |  |
| `paymentType` | string | Yes |  |
| `status` | string (enum: CHO_THANH_TOAN, DANG_XU_LY, THANH_CONG, THAT_BAI) | Yes |  |
| `paidAt` | date | null | No |  |
| `providerPayload` | object | array | null | No |  |
| `note` | string | null | No |  |
| `_id` | objectId | Yes |  |


## `paymentReconciliations`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `paymentId` | objectId | Yes |  |
| `reconciledByEmployeeId` | objectId | Yes |  |
| `status` | string | Yes |  |
| `note` | string | null | No |  |
| `reconciledAt` | date | Yes |  |
| `_id` | objectId | Yes |  |


## `bookingCancellations`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `bookingId` | objectId | Yes |  |
| `cancelledById` | objectId | null | No |  |
| `cancelledByType` | string | Yes |  |
| `reason` | string | Yes |  |
| `cancelledAt` | date | Yes |  |
| `refundPercentage` | decimal | Yes |  |
| `expectedRefundAmount` | decimal | Yes |  |
| `status` | string | Yes |  |
| `_id` | objectId | Yes |  |


## `refunds`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `bookingId` | objectId | Yes |  |
| `bookingCancellationId` | objectId | null | No |  |
| `amount` | decimal | Yes |  |
| `reason` | string | null | No |  |
| `status` | string | Yes |  |
| `processedByEmployeeId` | objectId | null | No |  |
| `createdAt` | date | Yes |  |
| `refundedAt` | date | null | No |  |
| `refundTransactionCode` | string | null | No |  |
| `note` | string | null | No |  |
| `_id` | objectId | Yes |  |


## `customTourRequests`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `code` | string | Yes |  |
| `customerId` | objectId | Yes |  |
| `name` | string | Yes |  |
| `preferredStartDate` | date | null | No |  |
| `preferredEndDate` | date | null | No |  |
| `adultCount` | int | Yes |  |
| `childCount` | int | Yes |  |
| `infantCount` | int | Yes |  |
| `estimatedBudget` | decimal | null | No |  |
| `specialRequirements` | string | null | No |  |
| `status` | string | Yes |  |
| `createdAt` | date | Yes |  |
| `updatedAt` | date | Yes |  |
| `_id` | objectId | Yes |  |
| `requestedLocations` | array<object> | No | Embedded fields: `locationId` (objectId), `order` (int), `expectedDays` (int | null), `note` (string | null), `_id` (objectId); required: _id, locationId, order |


## `customTourAssignments`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `requestId` | objectId | Yes |  |
| `departmentId` | objectId | Yes |  |
| `assignedByEmployeeId` | objectId | Yes |  |
| `receivedByEmployeeId` | objectId | null | No |  |
| `status` | string | Yes |  |
| `assignedAt` | date | Yes |  |
| `respondedAt` | date | null | No |  |
| `note` | string | null | No |  |
| `_id` | objectId | Yes |  |


## `customTourQuotations`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `requestId` | objectId | Yes |  |
| `code` | string | Yes |  |
| `version` | int | Yes |  |
| `totalAmount` | decimal | Yes |  |
| `validUntil` | date | null | No |  |
| `status` | string | Yes |  |
| `preparedByEmployeeId` | objectId | Yes |  |
| `createdAt` | date | Yes |  |
| `note` | string | null | No |  |
| `_id` | objectId | Yes |  |
| `items` | array<object> | No | Embedded fields: `itemName` (string), `quantity` (decimal), `unitPrice` (decimal), `lineTotal` (decimal), `note` (string | null), `_id` (objectId); required: _id, itemName, quantity, unitPrice, lineTotal |


## `customTours`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `requestId` | objectId | Yes |  |
| `quotationId` | objectId | Yes |  |
| `tourId` | objectId | Yes |  |
| `createdByEmployeeId` | objectId | Yes |  |
| `createdAt` | date | Yes |  |
| `_id` | objectId | Yes |  |


## `departureBudgets`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `departureId` | objectId | Yes |  |
| `totalBudget` | decimal | Yes |  |
| `preparedByEmployeeId` | objectId | Yes |  |
| `preparedAt` | date | Yes |  |
| `note` | string | null | No |  |
| `_id` | objectId | Yes |  |
| `items` | array<object> | No | Embedded fields: `itemName` (string), `plannedAmount` (decimal), `note` (string | null), `_id` (objectId); required: _id, itemName, plannedAmount |


## `expenses`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `departureId` | objectId | Yes |  |
| `createdByEmployeeId` | objectId | Yes |  |
| `expenseName` | string | Yes |  |
| `amount` | decimal (minimum=0) | Yes |  |
| `expenseType` | string | Yes |  |
| `isAdditional` | bool | Yes |  |
| `spentAt` | date | Yes |  |
| `status` | string | Yes |  |
| `note` | string | null | No |  |
| `createdAt` | date | Yes |  |
| `_id` | objectId | Yes |  |
| `attachments` | array<object> | No | Embedded fields: `documentType` (string), `fileUrl` (string), `description` (string | null), `createdAt` (date), `_id` (objectId); required: _id, documentType, fileUrl, createdAt |
| `approvals` | array<object> | No | Embedded fields: `approvedByEmployeeId` (objectId), `action` (string), `note` (string | null), `occurredAt` (date), `_id` (objectId); required: _id, approvedByEmployeeId, action, occurredAt |


## `tourIncidents`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `departureId` | objectId | Yes |  |
| `reportedByEmployeeId` | objectId | Yes |  |
| `title` | string | Yes |  |
| `description` | string | Yes |  |
| `incidentType` | string | Yes |  |
| `severity` | string | Yes |  |
| `occurredAt` | date | Yes |  |
| `status` | string | Yes |  |
| `resolutionPlan` | string | null | No |  |
| `createdAt` | date | Yes |  |
| `_id` | objectId | Yes |  |
| `attachments` | array<object> | No | Embedded fields: `documentType` (string), `fileUrl` (string), `description` (string | null), `createdAt` (date), `_id` (objectId); required: _id, documentType, fileUrl, createdAt |


## `scheduleChangeRequests`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `departureId` | objectId | Yes |  |
| `incidentId` | objectId | null | No |  |
| `proposedByEmployeeId` | objectId | Yes |  |
| `oldContent` | string | null | No |  |
| `newContent` | string | Yes |  |
| `reason` | string | Yes |  |
| `status` | string | Yes |  |
| `proposedAt` | date | Yes |  |
| `processedAt` | date | null | No |  |
| `_id` | objectId | Yes |  |
| `responses` | array<object> | No | Embedded fields: `bookingId` (objectId), `status` (string), `respondedAt` (date | null), `note` (string | null), `_id` (objectId); required: _id, bookingId, status |


## `departureCancellations`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `departureId` | objectId | Yes |  |
| `incidentId` | objectId | null | No |  |
| `cancelledById` | objectId | Yes |  |
| `reason` | string | Yes |  |
| `cancelledAt` | date | Yes |  |
| `status` | string | Yes |  |
| `resolutionPlan` | string | Yes |  |
| `note` | string | null | No |  |
| `_id` | objectId | Yes |  |


## `bookingTransfers`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `bookingId` | objectId | Yes |  |
| `oldDepartureId` | objectId | Yes |  |
| `newDepartureId` | objectId | Yes |  |
| `reason` | string | Yes |  |
| `processedByEmployeeId` | objectId | Yes |  |
| `transferredAt` | date | Yes |  |
| `status` | string | Yes |  |
| `note` | string | null | No |  |
| `_id` | objectId | Yes |  |


## `tourReviews`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `bookingId` | objectId | Yes |  |
| `customerId` | objectId | Yes |  |
| `rating` | int (minimum=1; maximum=5) | Yes |  |
| `content` | string | null | No |  |
| `reviewedAt` | date | Yes |  |
| `status` | string | Yes |  |
| `_id` | objectId | Yes |  |


## `favoriteTours`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `customerId` | objectId | Yes |  |
| `tourId` | objectId | Yes |  |
| `createdAt` | date | Yes |  |
| `_id` | objectId | Yes |  |


## `notifications`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `recipientAccountId` | objectId | Yes |  |
| `title` | string | Yes |  |
| `content` | string | Yes |  |
| `notificationType` | string | Yes |  |
| `isRead` | bool | Yes |  |
| `fileUrl` | string | null | No |  |
| `createdAt` | date | Yes |  |
| `_id` | objectId | Yes |  |


## `systemLogs`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `accountId` | objectId | null | No |  |
| `action` | string | Yes |  |
| `entityName` | string | null | No |  |
| `recordId` | long | null | No |  |
| `oldData` | object | array | null | No |  |
| `newData` | object | array | null | No |  |
| `ipAddress` | string | null | No |  |
| `createdAt` | date | Yes |  |
| `_id` | objectId | Yes |  |


## `contactMessages`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `customerId` | objectId | null | No |  |
| `fullName` | string | Yes |  |
| `email` | string | null | No |  |
| `phone` | string | null | No |  |
| `subject` | string | Yes |  |
| `content` | string | Yes |  |
| `status` | string | Yes |  |
| `assignedToEmployeeId` | objectId | null | No |  |
| `createdAt` | date | Yes |  |
| `processedAt` | date | null | No |  |
| `_id` | objectId | Yes |  |


## `loginSessions`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `accountId` | objectId | Yes |  |
| `refreshTokenHash` | string | Yes |  |
| `createdAt` | date | Yes |  |
| `expiresAt` | date | Yes |  |
| `loggedOutAt` | date | null | No |  |
| `status` | string | Yes |  |
| `ipAddress` | string | null | No |  |
| `userAgent` | string | null | No |  |
| `_id` | objectId | Yes |  |


## `passwordResetTokens`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `accountId` | objectId | Yes |  |
| `tokenHash` | string | Yes |  |
| `createdAt` | date | Yes |  |
| `expiresAt` | date | Yes |  |
| `usedAt` | date | null | No |  |
| `status` | string | Yes |  |
| `_id` | objectId | Yes |  |


## `roleHistory`

| Field | BSON type / rule | Required | Notes |
|---|---|---:|---|
| `accountId` | objectId | Yes |  |
| `roleId` | objectId | Yes |  |
| `action` | string | Yes |  |
| `startedAt` | date | null | No |  |
| `endedAt` | date | null | No |  |
| `performedByEmployeeId` | objectId | null | No |  |
| `reason` | string | null | No |  |
| `createdAt` | date | Yes |  |
| `_id` | objectId | Yes |  |

