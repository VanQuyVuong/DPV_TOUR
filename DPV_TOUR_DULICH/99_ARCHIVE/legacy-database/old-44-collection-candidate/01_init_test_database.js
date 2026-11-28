// DPV Tour Du Lich - 44-collection REVIEW CANDIDATE (isolated TEST DB)
// Review patch v0.2: response.bookingId + nullable maxGroupSize validator
// Generated from DPV.Analysis/DPV.CSDL.sql (56 SQL tables) and project flow/state specification.
// Target database: DPV_TourDuLich_Mongo_SCHEMA_TEST
// Safe to rerun: no dropDatabase(), drop(), deleteMany(), or destructive data rewrite.
// Run with mongosh "mongodb://127.0.0.1:27017" --file 01_init_database.js

const DB_NAME = "DPV_TourDuLich_Mongo_SCHEMA_TEST";
const targetDb = db.getSiblingDB(DB_NAME);
const versionParts = db.version().split(".").map(x => parseInt(x, 10));
if (versionParts[0] < 4 || (versionParts[0] === 4 && versionParts[1] < 2)) throw new Error("MongoDB 4.2+ is required for the $expr validators in this script.");

const SCHEMAS = {
  "accounts": {
    "bsonType": "object",
    "required": [
      "_id",
      "username",
      "email",
      "passwordHash",
      "status",
      "createdAt",
      "updatedAt"
    ],
    "properties": {
      "username": {
        "bsonType": "string"
      },
      "email": {
        "bsonType": "string"
      },
      "passwordHash": {
        "bsonType": "string"
      },
      "status": {
        "bsonType": "string"
      },
      "lastLoginAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "createdAt": {
        "bsonType": "date"
      },
      "updatedAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "roles": {
    "bsonType": "object",
    "required": [
      "_id",
      "code",
      "name"
    ],
    "properties": {
      "code": {
        "bsonType": "string"
      },
      "name": {
        "bsonType": "string"
      },
      "description": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "permissions": {
    "bsonType": "object",
    "required": [
      "_id",
      "code",
      "name"
    ],
    "properties": {
      "code": {
        "bsonType": "string"
      },
      "name": {
        "bsonType": "string"
      },
      "permissionGroup": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "description": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "accountRoles": {
    "bsonType": "object",
    "required": [
      "_id",
      "accountId",
      "roleId",
      "assignedAt"
    ],
    "properties": {
      "accountId": {
        "bsonType": "objectId"
      },
      "roleId": {
        "bsonType": "objectId"
      },
      "assignedAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "rolePermissions": {
    "bsonType": "object",
    "required": [
      "_id",
      "roleId",
      "permissionId"
    ],
    "properties": {
      "roleId": {
        "bsonType": "objectId"
      },
      "permissionId": {
        "bsonType": "objectId"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "employees": {
    "bsonType": "object",
    "required": [
      "_id",
      "accountId",
      "employeeCode",
      "fullName",
      "status"
    ],
    "properties": {
      "accountId": {
        "bsonType": "objectId"
      },
      "employeeCode": {
        "bsonType": "string"
      },
      "fullName": {
        "bsonType": "string"
      },
      "dateOfBirth": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "gender": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "phone": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "address": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "hiredAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "status": {
        "bsonType": "string"
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "departments": {
    "bsonType": "object",
    "required": [
      "_id",
      "code",
      "name",
      "status",
      "createdAt"
    ],
    "properties": {
      "code": {
        "bsonType": "string"
      },
      "name": {
        "bsonType": "string"
      },
      "description": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "responsibilityArea": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "status": {
        "bsonType": "string"
      },
      "createdAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "employeeDepartments": {
    "bsonType": "object",
    "required": [
      "_id",
      "employeeId",
      "departmentId",
      "departmentRole",
      "startDate",
      "status"
    ],
    "properties": {
      "employeeId": {
        "bsonType": "objectId"
      },
      "departmentId": {
        "bsonType": "objectId"
      },
      "departmentRole": {
        "bsonType": "string"
      },
      "startDate": {
        "bsonType": "date"
      },
      "endDate": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "status": {
        "bsonType": "string"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "guideSpecialties": {
    "bsonType": "object",
    "required": [
      "_id",
      "employeeId",
      "specialtyName"
    ],
    "properties": {
      "employeeId": {
        "bsonType": "objectId"
      },
      "specialtyName": {
        "bsonType": "string"
      },
      "level": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "languages": {
    "bsonType": "object",
    "required": [
      "_id",
      "code",
      "name",
      "status"
    ],
    "properties": {
      "code": {
        "bsonType": "string"
      },
      "name": {
        "bsonType": "string"
      },
      "status": {
        "bsonType": "string"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "employeeLanguages": {
    "bsonType": "object",
    "required": [
      "_id",
      "employeeId",
      "languageId"
    ],
    "properties": {
      "employeeId": {
        "bsonType": "objectId"
      },
      "languageId": {
        "bsonType": "objectId"
      },
      "proficiencyLevel": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "customers": {
    "bsonType": "object",
    "required": [
      "_id",
      "accountId",
      "customerCode",
      "fullName",
      "createdAt"
    ],
    "properties": {
      "accountId": {
        "bsonType": "objectId"
      },
      "customerCode": {
        "bsonType": "string"
      },
      "fullName": {
        "bsonType": "string"
      },
      "dateOfBirth": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "gender": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "phone": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "address": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "nationality": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "createdAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "countries": {
    "bsonType": "object",
    "required": [
      "_id",
      "code",
      "name",
      "status"
    ],
    "properties": {
      "code": {
        "bsonType": "string"
      },
      "name": {
        "bsonType": "string"
      },
      "status": {
        "bsonType": "string"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "provinces": {
    "bsonType": "object",
    "required": [
      "_id",
      "countryId",
      "name",
      "status"
    ],
    "properties": {
      "countryId": {
        "bsonType": "objectId"
      },
      "code": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "name": {
        "bsonType": "string"
      },
      "status": {
        "bsonType": "string"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "locations": {
    "bsonType": "object",
    "required": [
      "_id",
      "provinceId",
      "name",
      "status"
    ],
    "properties": {
      "provinceId": {
        "bsonType": "objectId"
      },
      "code": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "name": {
        "bsonType": "string"
      },
      "address": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "description": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "locationType": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "status": {
        "bsonType": "string"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "tourTypes": {
    "bsonType": "object",
    "required": [
      "_id",
      "code",
      "name",
      "status",
      "createdAt",
      "updatedAt"
    ],
    "properties": {
      "code": {
        "bsonType": "string"
      },
      "name": {
        "bsonType": "string"
      },
      "description": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "status": {
        "bsonType": "string"
      },
      "createdAt": {
        "bsonType": "date"
      },
      "updatedAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "tours": {
    "bsonType": "object",
    "required": [
      "_id",
      "code",
      "name",
      "durationDays",
      "durationNights",
      "adultPrice",
      "minGroupSize",
      "tourTypeId",
      "status",
      "createdByEmployeeId",
      "createdAt"
    ],
    "properties": {
      "code": {
        "bsonType": "string"
      },
      "name": {
        "bsonType": "string"
      },
      "shortDescription": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "description": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "durationDays": {
        "bsonType": "int"
      },
      "durationNights": {
        "bsonType": "int"
      },
      "adultPrice": {
        "bsonType": "decimal"
      },
      "childPrice": {
        "bsonType": [
          "decimal",
          "null"
        ]
      },
      "infantPrice": {
        "bsonType": [
          "decimal",
          "null"
        ]
      },
      "minGroupSize": {
        "bsonType": "int"
      },
      "maxGroupSize": {
        "bsonType": [
          "int",
          "null"
        ]
      },
      "tourTypeId": {
        "bsonType": "objectId"
      },
      "status": {
        "bsonType": "string",
        "enum": [
          "NHAP",
          "CHO_DUYET",
          "DA_DUYET",
          "CONG_KHAI",
          "NGUNG_BAN",
          "TU_CHOI"
        ]
      },
      "createdByEmployeeId": {
        "bsonType": "objectId"
      },
      "approvedByEmployeeId": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "createdAt": {
        "bsonType": "date"
      },
      "approvedAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      },
      "destinations": {
        "bsonType": "array",
        "items": {
          "bsonType": "object",
          "required": [
            "_id",
            "locationId",
            "order"
          ],
          "properties": {
            "locationId": {
              "bsonType": "objectId"
            },
            "order": {
              "bsonType": "int"
            },
            "note": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "_id": {
              "bsonType": "objectId"
            }
          },
          "additionalProperties": true
        }
      }
    },
    "additionalProperties": true
  },
  "departures": {
    "bsonType": "object",
    "required": [
      "_id",
      "tourId",
      "code",
      "startDate",
      "endDate",
      "capacity",
      "bookedSeats",
      "adultPrice",
      "status",
      "createdAt"
    ],
    "properties": {
      "tourId": {
        "bsonType": "objectId"
      },
      "code": {
        "bsonType": "string"
      },
      "startDate": {
        "bsonType": "date"
      },
      "endDate": {
        "bsonType": "date"
      },
      "capacity": {
        "bsonType": "int",
        "minimum": 1
      },
      "bookedSeats": {
        "bsonType": "int",
        "minimum": 0
      },
      "adultPrice": {
        "bsonType": "decimal"
      },
      "childPrice": {
        "bsonType": [
          "decimal",
          "null"
        ]
      },
      "infantPrice": {
        "bsonType": [
          "decimal",
          "null"
        ]
      },
      "status": {
        "bsonType": "string",
        "enum": [
          "MOI_TAO",
          "MO_DANG_KY",
          "DA_DAY",
          "DONG_DANG_KY",
          "DA_KHOI_HANH",
          "DANG_DI",
          "DA_HOAN_THANH",
          "DA_HUY"
        ]
      },
      "createdAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      },
      "itinerary": {
        "bsonType": "array",
        "items": {
          "bsonType": "object",
          "required": [
            "_id",
            "day",
            "title",
            "order"
          ],
          "properties": {
            "day": {
              "bsonType": "int"
            },
            "title": {
              "bsonType": "string"
            },
            "content": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "locationId": {
              "bsonType": [
                "objectId",
                "null"
              ]
            },
            "startTime": {
              "bsonType": [
                "string",
                "null"
              ],
              "pattern": "^(?:[01]\\d|2[0-3]):[0-5]\\d(?::[0-5]\\d)?$"
            },
            "endTime": {
              "bsonType": [
                "string",
                "null"
              ],
              "pattern": "^(?:[01]\\d|2[0-3]):[0-5]\\d(?::[0-5]\\d)?$"
            },
            "order": {
              "bsonType": "int"
            },
            "_id": {
              "bsonType": "objectId"
            }
          },
          "additionalProperties": true
        }
      }
    },
    "additionalProperties": true
  },
  "guideAssignments": {
    "bsonType": "object",
    "required": [
      "_id",
      "departureId",
      "employeeId",
      "role",
      "assignedAt",
      "status"
    ],
    "properties": {
      "departureId": {
        "bsonType": "objectId"
      },
      "employeeId": {
        "bsonType": "objectId"
      },
      "role": {
        "bsonType": "string"
      },
      "assignedAt": {
        "bsonType": "date"
      },
      "status": {
        "bsonType": "string"
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "tourProgress": {
    "bsonType": "object",
    "required": [
      "_id",
      "departureId",
      "employeeId",
      "content",
      "updatedAt"
    ],
    "properties": {
      "departureId": {
        "bsonType": "objectId"
      },
      "employeeId": {
        "bsonType": "objectId"
      },
      "itineraryItemId": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "content": {
        "bsonType": "string"
      },
      "updatedAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      },
      "attachments": {
        "bsonType": "array",
        "items": {
          "bsonType": "object",
          "required": [
            "_id",
            "fileUrl"
          ],
          "properties": {
            "fileUrl": {
              "bsonType": "string"
            },
            "description": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "_id": {
              "bsonType": "objectId"
            }
          },
          "additionalProperties": true
        }
      }
    },
    "additionalProperties": true
  },
  "cancellationPolicies": {
    "bsonType": "object",
    "required": [
      "_id",
      "name",
      "status",
      "effectiveFrom"
    ],
    "properties": {
      "name": {
        "bsonType": "string"
      },
      "description": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "status": {
        "bsonType": "string"
      },
      "effectiveFrom": {
        "bsonType": "date"
      },
      "endDate": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      },
      "rules": {
        "bsonType": "array",
        "items": {
          "bsonType": "object",
          "required": [
            "_id",
            "fromDays",
            "refundPercentage"
          ],
          "properties": {
            "fromDays": {
              "bsonType": "int"
            },
            "toDays": {
              "bsonType": [
                "int",
                "null"
              ]
            },
            "refundPercentage": {
              "bsonType": "decimal",
              "minimum": 0,
              "maximum": 100
            },
            "note": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "_id": {
              "bsonType": "objectId"
            }
          },
          "additionalProperties": true
        }
      }
    },
    "additionalProperties": true
  },
  "bookings": {
    "bsonType": "object",
    "required": [
      "_id",
      "code",
      "customerId",
      "departureId",
      "bookedAt",
      "adultCount",
      "childCount",
      "infantCount",
      "totalPassengers",
      "adultPrice",
      "totalAmount",
      "status"
    ],
    "properties": {
      "code": {
        "bsonType": "string"
      },
      "customerId": {
        "bsonType": "objectId"
      },
      "departureId": {
        "bsonType": "objectId"
      },
      "cancellationPolicyId": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "bookedAt": {
        "bsonType": "date"
      },
      "holdExpiresAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "adultCount": {
        "bsonType": "int"
      },
      "childCount": {
        "bsonType": "int"
      },
      "infantCount": {
        "bsonType": "int"
      },
      "totalPassengers": {
        "bsonType": "int",
        "minimum": 1
      },
      "adultPrice": {
        "bsonType": "decimal"
      },
      "childPrice": {
        "bsonType": [
          "decimal",
          "null"
        ]
      },
      "infantPrice": {
        "bsonType": [
          "decimal",
          "null"
        ]
      },
      "totalAmount": {
        "bsonType": "decimal"
      },
      "status": {
        "bsonType": "string",
        "enum": [
          "CHO_THANH_TOAN",
          "DA_THANH_TOAN",
          "DA_XAC_NHAN",
          "HOAN_THANH",
          "DA_HUY",
          "HET_HAN"
        ]
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      },
      "passengers": {
        "bsonType": "array",
        "items": {
          "bsonType": "object",
          "required": [
            "_id",
            "fullName",
            "passengerType",
            "isContactPerson"
          ],
          "properties": {
            "fullName": {
              "bsonType": "string"
            },
            "dateOfBirth": {
              "bsonType": [
                "date",
                "null"
              ]
            },
            "gender": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "passengerType": {
              "bsonType": "string"
            },
            "identityNumber": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "nationality": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "phone": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "email": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "isContactPerson": {
              "bsonType": "bool"
            },
            "note": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "_id": {
              "bsonType": "objectId"
            }
          },
          "additionalProperties": true
        }
      }
    },
    "additionalProperties": true
  },
  "payments": {
    "bsonType": "object",
    "required": [
      "_id",
      "bookingId",
      "transactionCode",
      "amount",
      "paymentMethod",
      "paymentType",
      "status"
    ],
    "properties": {
      "bookingId": {
        "bsonType": "objectId"
      },
      "transactionCode": {
        "bsonType": "string"
      },
      "amount": {
        "bsonType": "decimal"
      },
      "paymentMethod": {
        "bsonType": "string"
      },
      "paymentType": {
        "bsonType": "string"
      },
      "status": {
        "bsonType": "string",
        "enum": [
          "CHO_THANH_TOAN",
          "DANG_XU_LY",
          "THANH_CONG",
          "THAT_BAI"
        ]
      },
      "paidAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "providerPayload": {
        "bsonType": [
          "object",
          "array",
          "null"
        ]
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "paymentReconciliations": {
    "bsonType": "object",
    "required": [
      "_id",
      "paymentId",
      "reconciledByEmployeeId",
      "status",
      "reconciledAt"
    ],
    "properties": {
      "paymentId": {
        "bsonType": "objectId"
      },
      "reconciledByEmployeeId": {
        "bsonType": "objectId"
      },
      "status": {
        "bsonType": "string"
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "reconciledAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "bookingCancellations": {
    "bsonType": "object",
    "required": [
      "_id",
      "bookingId",
      "cancelledByType",
      "reason",
      "cancelledAt",
      "refundPercentage",
      "expectedRefundAmount",
      "status"
    ],
    "properties": {
      "bookingId": {
        "bsonType": "objectId"
      },
      "cancelledById": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "cancelledByType": {
        "bsonType": "string"
      },
      "reason": {
        "bsonType": "string"
      },
      "cancelledAt": {
        "bsonType": "date"
      },
      "refundPercentage": {
        "bsonType": "decimal"
      },
      "expectedRefundAmount": {
        "bsonType": "decimal"
      },
      "status": {
        "bsonType": "string"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "refunds": {
    "bsonType": "object",
    "required": [
      "_id",
      "bookingId",
      "amount",
      "status",
      "createdAt"
    ],
    "properties": {
      "bookingId": {
        "bsonType": "objectId"
      },
      "bookingCancellationId": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "amount": {
        "bsonType": "decimal"
      },
      "reason": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "status": {
        "bsonType": "string"
      },
      "processedByEmployeeId": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "createdAt": {
        "bsonType": "date"
      },
      "refundedAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "refundTransactionCode": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "customTourRequests": {
    "bsonType": "object",
    "required": [
      "_id",
      "code",
      "customerId",
      "name",
      "adultCount",
      "childCount",
      "infantCount",
      "status",
      "createdAt",
      "updatedAt"
    ],
    "properties": {
      "code": {
        "bsonType": "string"
      },
      "customerId": {
        "bsonType": "objectId"
      },
      "name": {
        "bsonType": "string"
      },
      "preferredStartDate": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "preferredEndDate": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "adultCount": {
        "bsonType": "int"
      },
      "childCount": {
        "bsonType": "int"
      },
      "infantCount": {
        "bsonType": "int"
      },
      "estimatedBudget": {
        "bsonType": [
          "decimal",
          "null"
        ]
      },
      "specialRequirements": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "status": {
        "bsonType": "string"
      },
      "createdAt": {
        "bsonType": "date"
      },
      "updatedAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      },
      "requestedLocations": {
        "bsonType": "array",
        "items": {
          "bsonType": "object",
          "required": [
            "_id",
            "locationId",
            "order"
          ],
          "properties": {
            "locationId": {
              "bsonType": "objectId"
            },
            "order": {
              "bsonType": "int"
            },
            "expectedDays": {
              "bsonType": [
                "int",
                "null"
              ]
            },
            "note": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "_id": {
              "bsonType": "objectId"
            }
          },
          "additionalProperties": true
        }
      }
    },
    "additionalProperties": true
  },
  "customTourAssignments": {
    "bsonType": "object",
    "required": [
      "_id",
      "requestId",
      "departmentId",
      "assignedByEmployeeId",
      "status",
      "assignedAt"
    ],
    "properties": {
      "requestId": {
        "bsonType": "objectId"
      },
      "departmentId": {
        "bsonType": "objectId"
      },
      "assignedByEmployeeId": {
        "bsonType": "objectId"
      },
      "receivedByEmployeeId": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "status": {
        "bsonType": "string"
      },
      "assignedAt": {
        "bsonType": "date"
      },
      "respondedAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "customTourQuotations": {
    "bsonType": "object",
    "required": [
      "_id",
      "requestId",
      "code",
      "version",
      "totalAmount",
      "status",
      "preparedByEmployeeId",
      "createdAt"
    ],
    "properties": {
      "requestId": {
        "bsonType": "objectId"
      },
      "code": {
        "bsonType": "string"
      },
      "version": {
        "bsonType": "int"
      },
      "totalAmount": {
        "bsonType": "decimal"
      },
      "validUntil": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "status": {
        "bsonType": "string"
      },
      "preparedByEmployeeId": {
        "bsonType": "objectId"
      },
      "createdAt": {
        "bsonType": "date"
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      },
      "items": {
        "bsonType": "array",
        "items": {
          "bsonType": "object",
          "required": [
            "_id",
            "itemName",
            "quantity",
            "unitPrice",
            "lineTotal"
          ],
          "properties": {
            "itemName": {
              "bsonType": "string"
            },
            "quantity": {
              "bsonType": "decimal"
            },
            "unitPrice": {
              "bsonType": "decimal"
            },
            "lineTotal": {
              "bsonType": "decimal"
            },
            "note": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "_id": {
              "bsonType": "objectId"
            }
          },
          "additionalProperties": true
        }
      }
    },
    "additionalProperties": true
  },
  "customTours": {
    "bsonType": "object",
    "required": [
      "_id",
      "requestId",
      "quotationId",
      "tourId",
      "createdByEmployeeId",
      "createdAt"
    ],
    "properties": {
      "requestId": {
        "bsonType": "objectId"
      },
      "quotationId": {
        "bsonType": "objectId"
      },
      "tourId": {
        "bsonType": "objectId"
      },
      "createdByEmployeeId": {
        "bsonType": "objectId"
      },
      "createdAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "departureBudgets": {
    "bsonType": "object",
    "required": [
      "_id",
      "departureId",
      "totalBudget",
      "preparedByEmployeeId",
      "preparedAt"
    ],
    "properties": {
      "departureId": {
        "bsonType": "objectId"
      },
      "totalBudget": {
        "bsonType": "decimal"
      },
      "preparedByEmployeeId": {
        "bsonType": "objectId"
      },
      "preparedAt": {
        "bsonType": "date"
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      },
      "items": {
        "bsonType": "array",
        "items": {
          "bsonType": "object",
          "required": [
            "_id",
            "itemName",
            "plannedAmount"
          ],
          "properties": {
            "itemName": {
              "bsonType": "string"
            },
            "plannedAmount": {
              "bsonType": "decimal"
            },
            "note": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "_id": {
              "bsonType": "objectId"
            }
          },
          "additionalProperties": true
        }
      }
    },
    "additionalProperties": true
  },
  "expenses": {
    "bsonType": "object",
    "required": [
      "_id",
      "departureId",
      "createdByEmployeeId",
      "expenseName",
      "amount",
      "expenseType",
      "isAdditional",
      "spentAt",
      "status",
      "createdAt"
    ],
    "properties": {
      "departureId": {
        "bsonType": "objectId"
      },
      "createdByEmployeeId": {
        "bsonType": "objectId"
      },
      "expenseName": {
        "bsonType": "string"
      },
      "amount": {
        "bsonType": "decimal",
        "minimum": 0
      },
      "expenseType": {
        "bsonType": "string"
      },
      "isAdditional": {
        "bsonType": "bool"
      },
      "spentAt": {
        "bsonType": "date"
      },
      "status": {
        "bsonType": "string"
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "createdAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      },
      "attachments": {
        "bsonType": "array",
        "items": {
          "bsonType": "object",
          "required": [
            "_id",
            "documentType",
            "fileUrl",
            "createdAt"
          ],
          "properties": {
            "documentType": {
              "bsonType": "string"
            },
            "fileUrl": {
              "bsonType": "string"
            },
            "description": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "createdAt": {
              "bsonType": "date"
            },
            "_id": {
              "bsonType": "objectId"
            }
          },
          "additionalProperties": true
        }
      },
      "approvals": {
        "bsonType": "array",
        "items": {
          "bsonType": "object",
          "required": [
            "_id",
            "approvedByEmployeeId",
            "action",
            "occurredAt"
          ],
          "properties": {
            "approvedByEmployeeId": {
              "bsonType": "objectId"
            },
            "action": {
              "bsonType": "string"
            },
            "note": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "occurredAt": {
              "bsonType": "date"
            },
            "_id": {
              "bsonType": "objectId"
            }
          },
          "additionalProperties": true
        }
      }
    },
    "additionalProperties": true
  },
  "tourIncidents": {
    "bsonType": "object",
    "required": [
      "_id",
      "departureId",
      "reportedByEmployeeId",
      "title",
      "description",
      "incidentType",
      "severity",
      "occurredAt",
      "status",
      "createdAt"
    ],
    "properties": {
      "departureId": {
        "bsonType": "objectId"
      },
      "reportedByEmployeeId": {
        "bsonType": "objectId"
      },
      "title": {
        "bsonType": "string"
      },
      "description": {
        "bsonType": "string"
      },
      "incidentType": {
        "bsonType": "string"
      },
      "severity": {
        "bsonType": "string"
      },
      "occurredAt": {
        "bsonType": "date"
      },
      "status": {
        "bsonType": "string"
      },
      "resolutionPlan": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "createdAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      },
      "attachments": {
        "bsonType": "array",
        "items": {
          "bsonType": "object",
          "required": [
            "_id",
            "documentType",
            "fileUrl",
            "createdAt"
          ],
          "properties": {
            "documentType": {
              "bsonType": "string"
            },
            "fileUrl": {
              "bsonType": "string"
            },
            "description": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "createdAt": {
              "bsonType": "date"
            },
            "_id": {
              "bsonType": "objectId"
            }
          },
          "additionalProperties": true
        }
      }
    },
    "additionalProperties": true
  },
  "scheduleChangeRequests": {
    "bsonType": "object",
    "required": [
      "_id",
      "departureId",
      "proposedByEmployeeId",
      "newContent",
      "reason",
      "status",
      "proposedAt"
    ],
    "properties": {
      "departureId": {
        "bsonType": "objectId"
      },
      "incidentId": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "proposedByEmployeeId": {
        "bsonType": "objectId"
      },
      "oldContent": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "newContent": {
        "bsonType": "string"
      },
      "reason": {
        "bsonType": "string"
      },
      "status": {
        "bsonType": "string"
      },
      "proposedAt": {
        "bsonType": "date"
      },
      "processedAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      },
      "responses": {
        "bsonType": "array",
        "items": {
          "bsonType": "object",
          "required": [
            "_id",
            "bookingId",
            "status"
          ],
          "properties": {
            "bookingId": {
              "bsonType": "objectId"
            },
            "status": {
              "bsonType": "string"
            },
            "respondedAt": {
              "bsonType": [
                "date",
                "null"
              ]
            },
            "note": {
              "bsonType": [
                "string",
                "null"
              ]
            },
            "_id": {
              "bsonType": "objectId"
            }
          },
          "additionalProperties": true
        }
      }
    },
    "additionalProperties": true
  },
  "departureCancellations": {
    "bsonType": "object",
    "required": [
      "_id",
      "departureId",
      "cancelledById",
      "reason",
      "cancelledAt",
      "status",
      "resolutionPlan"
    ],
    "properties": {
      "departureId": {
        "bsonType": "objectId"
      },
      "incidentId": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "cancelledById": {
        "bsonType": "objectId"
      },
      "reason": {
        "bsonType": "string"
      },
      "cancelledAt": {
        "bsonType": "date"
      },
      "status": {
        "bsonType": "string"
      },
      "resolutionPlan": {
        "bsonType": "string"
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "bookingTransfers": {
    "bsonType": "object",
    "required": [
      "_id",
      "bookingId",
      "oldDepartureId",
      "newDepartureId",
      "reason",
      "processedByEmployeeId",
      "transferredAt",
      "status"
    ],
    "properties": {
      "bookingId": {
        "bsonType": "objectId"
      },
      "oldDepartureId": {
        "bsonType": "objectId"
      },
      "newDepartureId": {
        "bsonType": "objectId"
      },
      "reason": {
        "bsonType": "string"
      },
      "processedByEmployeeId": {
        "bsonType": "objectId"
      },
      "transferredAt": {
        "bsonType": "date"
      },
      "status": {
        "bsonType": "string"
      },
      "note": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "tourReviews": {
    "bsonType": "object",
    "required": [
      "_id",
      "bookingId",
      "customerId",
      "rating",
      "reviewedAt",
      "status"
    ],
    "properties": {
      "bookingId": {
        "bsonType": "objectId"
      },
      "customerId": {
        "bsonType": "objectId"
      },
      "rating": {
        "bsonType": "int",
        "minimum": 1,
        "maximum": 5
      },
      "content": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "reviewedAt": {
        "bsonType": "date"
      },
      "status": {
        "bsonType": "string"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "favoriteTours": {
    "bsonType": "object",
    "required": [
      "_id",
      "customerId",
      "tourId",
      "createdAt"
    ],
    "properties": {
      "customerId": {
        "bsonType": "objectId"
      },
      "tourId": {
        "bsonType": "objectId"
      },
      "createdAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "notifications": {
    "bsonType": "object",
    "required": [
      "_id",
      "recipientAccountId",
      "title",
      "content",
      "notificationType",
      "isRead",
      "createdAt"
    ],
    "properties": {
      "recipientAccountId": {
        "bsonType": "objectId"
      },
      "title": {
        "bsonType": "string"
      },
      "content": {
        "bsonType": "string"
      },
      "notificationType": {
        "bsonType": "string"
      },
      "isRead": {
        "bsonType": "bool"
      },
      "fileUrl": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "createdAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "systemLogs": {
    "bsonType": "object",
    "required": [
      "_id",
      "action",
      "createdAt"
    ],
    "properties": {
      "accountId": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "action": {
        "bsonType": "string"
      },
      "entityName": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "recordId": {
        "bsonType": [
          "long",
          "null"
        ]
      },
      "oldData": {
        "bsonType": [
          "object",
          "array",
          "null"
        ]
      },
      "newData": {
        "bsonType": [
          "object",
          "array",
          "null"
        ]
      },
      "ipAddress": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "createdAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "contactMessages": {
    "bsonType": "object",
    "required": [
      "_id",
      "fullName",
      "subject",
      "content",
      "status",
      "createdAt"
    ],
    "properties": {
      "customerId": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "fullName": {
        "bsonType": "string"
      },
      "email": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "phone": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "subject": {
        "bsonType": "string"
      },
      "content": {
        "bsonType": "string"
      },
      "status": {
        "bsonType": "string"
      },
      "assignedToEmployeeId": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "createdAt": {
        "bsonType": "date"
      },
      "processedAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "loginSessions": {
    "bsonType": "object",
    "required": [
      "_id",
      "accountId",
      "refreshTokenHash",
      "createdAt",
      "expiresAt",
      "status"
    ],
    "properties": {
      "accountId": {
        "bsonType": "objectId"
      },
      "refreshTokenHash": {
        "bsonType": "string"
      },
      "createdAt": {
        "bsonType": "date"
      },
      "expiresAt": {
        "bsonType": "date"
      },
      "loggedOutAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "status": {
        "bsonType": "string"
      },
      "ipAddress": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "userAgent": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "passwordResetTokens": {
    "bsonType": "object",
    "required": [
      "_id",
      "accountId",
      "tokenHash",
      "createdAt",
      "expiresAt",
      "status"
    ],
    "properties": {
      "accountId": {
        "bsonType": "objectId"
      },
      "tokenHash": {
        "bsonType": "string"
      },
      "createdAt": {
        "bsonType": "date"
      },
      "expiresAt": {
        "bsonType": "date"
      },
      "usedAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "status": {
        "bsonType": "string"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  },
  "roleHistory": {
    "bsonType": "object",
    "required": [
      "_id",
      "accountId",
      "roleId",
      "action",
      "createdAt"
    ],
    "properties": {
      "accountId": {
        "bsonType": "objectId"
      },
      "roleId": {
        "bsonType": "objectId"
      },
      "action": {
        "bsonType": "string"
      },
      "startedAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "endedAt": {
        "bsonType": [
          "date",
          "null"
        ]
      },
      "performedByEmployeeId": {
        "bsonType": [
          "objectId",
          "null"
        ]
      },
      "reason": {
        "bsonType": [
          "string",
          "null"
        ]
      },
      "createdAt": {
        "bsonType": "date"
      },
      "_id": {
        "bsonType": "objectId"
      }
    },
    "additionalProperties": true
  }
};

function buildValidator(name) {
  const clauses = [{ $jsonSchema: SCHEMAS[name] }];
  if (name === "departures") {
    clauses.push({ $expr: { $and: [ { $lte: ["$bookedSeats", "$capacity"] }, { $lt: ["$startDate", "$endDate"] }, { $eq: [ { $size: { $ifNull: ["$itinerary", []] } }, { $size: { $setUnion: [ { $map: { input: { $ifNull: ["$itinerary", []] }, as: "i", in: { $concat: [ { $toString: "$$i.day" }, ":", { $toString: "$$i.order" } ] } } }, [] ] } } ] } ] } });
  }
  if (name === "tours") clauses.push({ $expr: { $and: [ { $or: [ { $eq: [ { $ifNull: ["$maxGroupSize", null] }, null ] }, { $lte: ["$minGroupSize", "$maxGroupSize"] } ] }, { $eq: [ { $size: { $ifNull: ["$destinations", []] } }, { $size: { $setUnion: [ { $map: { input: { $ifNull: ["$destinations", []] }, as: "d", in: "$$d.order" } }, [] ] } } ] } ] } });
  if (name === "customTourRequests") clauses.push({ $expr: { $eq: [ { $size: { $ifNull: ["$requestedLocations", []] } }, { $size: { $setUnion: [ { $map: { input: { $ifNull: ["$requestedLocations", []] }, as: "l", in: "$$l.order" } }, [] ] } } ] } });
  if (name === "scheduleChangeRequests") clauses.push({ $expr: { $eq: [ { $size: { $ifNull: ["$responses", []] } }, { $size: { $setUnion: [ { $map: { input: { $ifNull: ["$responses", []] }, as: "r", in: "$$r.bookingId" } }, [] ] } } ] } });
  return clauses.length === 1 ? clauses[0] : { $and: clauses };
}
const COLLECTION_NAMES = Object.keys(SCHEMAS);
let created = 0, updated = 0, existing = 0;
for (const name of COLLECTION_NAMES) {
  const names = targetDb.getCollectionNames();
  if (!names.includes(name)) {
    targetDb.createCollection(name, { validator: buildValidator(name), validationLevel: "strict", validationAction: "error" });
    print(`[CREATED] ${name}`); created++;
  } else {
    // Apply validator without dropping or rewriting existing documents.
    const result = targetDb.runCommand({ collMod: name, validator: buildValidator(name), validationLevel: "strict", validationAction: "error" });
    if (result.ok !== 1) throw new Error(`Failed to apply validator for ${name}: ${JSON.stringify(result)}`);
    print(`[EXISTS/VALIDATOR UPDATED] ${name}`); updated++;
  }
}

// Indexes: uniqueness from source SQL where preserved; query indexes from project workflows.
const INDEXES = {
  "accounts": [
    {
      "keys": {
        "username": 1
      },
      "unique": true,
      "name": "uq_accounts_username"
    },
    {
      "keys": {
        "email": 1
      },
      "unique": true,
      "name": "uq_accounts_email"
    }
  ],
  "roles": [
    {
      "keys": {
        "code": 1
      },
      "unique": true,
      "name": "uq_roles_code"
    }
  ],
  "permissions": [
    {
      "keys": {
        "code": 1
      },
      "unique": true,
      "name": "uq_permissions_code"
    }
  ],
  "accountRoles": [
    {
      "keys": {
        "accountId": 1,
        "roleId": 1
      },
      "unique": true,
      "name": "uq_accountRoles_account_role"
    }
  ],
  "rolePermissions": [
    {
      "keys": {
        "roleId": 1,
        "permissionId": 1
      },
      "unique": true,
      "name": "uq_rolePermissions_role_permission"
    }
  ],
  "employees": [
    {
      "keys": {
        "accountId": 1
      },
      "unique": true,
      "name": "uq_employees_account"
    },
    {
      "keys": {
        "employeeCode": 1
      },
      "unique": true,
      "name": "uq_employees_code"
    }
  ],
  "departments": [
    {
      "keys": {
        "code": 1
      },
      "unique": true,
      "name": "uq_departments_code"
    }
  ],
  "employeeDepartments": [
    {
      "keys": {
        "employeeId": 1,
        "departmentId": 1,
        "startDate": 1
      },
      "unique": false,
      "name": "ix_employeeDepartments_employee_department_start"
    }
  ],
  "guideSpecialties": [
    {
      "keys": {
        "employeeId": 1
      },
      "unique": false,
      "name": "ix_guideSpecialties_employee"
    }
  ],
  "languages": [
    {
      "keys": {
        "code": 1
      },
      "unique": true,
      "name": "uq_languages_code"
    }
  ],
  "employeeLanguages": [
    {
      "keys": {
        "employeeId": 1,
        "languageId": 1
      },
      "unique": true,
      "name": "uq_employeeLanguages_employee_language"
    }
  ],
  "customers": [
    {
      "keys": {
        "accountId": 1
      },
      "unique": true,
      "name": "uq_customers_account"
    },
    {
      "keys": {
        "customerCode": 1
      },
      "unique": true,
      "name": "uq_customers_code"
    }
  ],
  "countries": [
    {
      "keys": {
        "code": 1
      },
      "unique": true,
      "name": "uq_countries_code"
    },
    {
      "keys": {
        "name": 1
      },
      "unique": true,
      "name": "uq_countries_name"
    }
  ],
  "provinces": [
    {
      "keys": {
        "countryId": 1,
        "name": 1
      },
      "unique": true,
      "name": "uq_provinces_country_name"
    }
  ],
  "locations": [
    {
      "keys": {
        "provinceId": 1,
        "name": 1
      },
      "unique": true,
      "name": "uq_locations_province_name"
    }
  ],
  "tourTypes": [
    {
      "keys": {
        "code": 1
      },
      "unique": true,
      "name": "uq_tourTypes_code"
    },
    {
      "keys": {
        "name": 1
      },
      "unique": true,
      "name": "uq_tourTypes_name"
    }
  ],
  "tours": [
    {
      "keys": {
        "code": 1
      },
      "unique": true,
      "name": "uq_tours_code"
    },
    {
      "keys": {
        "status": 1,
        "tourTypeId": 1
      },
      "unique": false,
      "name": "ix_tours_status_type"
    },
    {
      "keys": {
        "createdByEmployeeId": 1
      },
      "unique": false,
      "name": "ix_tours_createdBy"
    }
  ],
  "departures": [
    {
      "keys": {
        "code": 1
      },
      "unique": true,
      "name": "uq_departures_code"
    },
    {
      "keys": {
        "tourId": 1,
        "startDate": 1
      },
      "unique": false,
      "name": "ix_departures_tour_start"
    },
    {
      "keys": {
        "status": 1,
        "startDate": 1
      },
      "unique": false,
      "name": "ix_departures_status_start"
    }
  ],
  "guideAssignments": [
    {
      "keys": {
        "departureId": 1,
        "employeeId": 1,
        "role": 1
      },
      "unique": false,
      "name": "ix_guideAssignments_departure_employee_role"
    }
  ],
  "tourProgress": [
    {
      "keys": {
        "departureId": 1,
        "updatedAt": -1
      },
      "unique": false,
      "name": "ix_tourProgress_departure_updated"
    }
  ],
  "cancellationPolicies": [
    {
      "keys": {
        "status": 1,
        "effectiveFrom": 1
      },
      "unique": false,
      "name": "ix_cancellationPolicies_status_effective"
    }
  ],
  "bookings": [
    {
      "keys": {
        "code": 1
      },
      "unique": true,
      "name": "uq_bookings_code"
    },
    {
      "keys": {
        "customerId": 1,
        "bookedAt": -1
      },
      "unique": false,
      "name": "ix_bookings_customer_booked"
    },
    {
      "keys": {
        "departureId": 1,
        "status": 1
      },
      "unique": false,
      "name": "ix_bookings_departure_status"
    },
    {
      "keys": {
        "cancellationPolicyId": 1
      },
      "unique": false,
      "name": "ix_bookings_cancellation_policy"
    },
    {
      "keys": {
        "status": 1,
        "holdExpiresAt": 1
      },
      "unique": false,
      "name": "ix_bookings_status_hold"
    }
  ],
  "payments": [
    {
      "keys": {
        "transactionCode": 1
      },
      "unique": true,
      "name": "uq_payments_transaction_code"
    },
    {
      "keys": {
        "bookingId": 1,
        "paidAt": -1
      },
      "unique": false,
      "name": "ix_payments_booking_paid"
    }
  ],
  "paymentReconciliations": [
    {
      "keys": {
        "paymentId": 1,
        "reconciledAt": -1
      },
      "unique": false,
      "name": "ix_paymentReconciliations_payment_time"
    }
  ],
  "bookingCancellations": [
    {
      "keys": {
        "bookingId": 1,
        "cancelledAt": -1
      },
      "unique": false,
      "name": "ix_bookingCancellations_booking_time"
    }
  ],
  "refunds": [
    {
      "keys": {
        "bookingId": 1,
        "createdAt": -1
      },
      "unique": false,
      "name": "ix_refunds_booking_created"
    },
    {
      "keys": {
        "bookingCancellationId": 1
      },
      "unique": false,
      "name": "ix_refunds_cancellation"
    },
    {
      "keys": {
        "refundTransactionCode": 1
      },
      "unique": false,
      "name": "ix_refunds_transaction_code"
    }
  ],
  "customTourRequests": [
    {
      "keys": {
        "code": 1
      },
      "unique": true,
      "name": "uq_customTourRequests_code"
    },
    {
      "keys": {
        "customerId": 1,
        "createdAt": -1
      },
      "unique": false,
      "name": "ix_customTourRequests_customer_created"
    },
    {
      "keys": {
        "status": 1,
        "createdAt": -1
      },
      "unique": false,
      "name": "ix_customTourRequests_status_created"
    }
  ],
  "customTourAssignments": [
    {
      "keys": {
        "requestId": 1,
        "departmentId": 1
      },
      "unique": false,
      "name": "ix_customTourAssignments_request_department"
    },
    {
      "keys": {
        "receivedByEmployeeId": 1
      },
      "unique": false,
      "name": "ix_customTourAssignments_receiver"
    }
  ],
  "customTourQuotations": [
    {
      "keys": {
        "code": 1
      },
      "unique": true,
      "name": "uq_customTourQuotations_code"
    },
    {
      "keys": {
        "requestId": 1,
        "version": 1
      },
      "unique": true,
      "name": "uq_customTourQuotations_request_version"
    },
    {
      "keys": {
        "requestId": 1,
        "createdAt": -1
      },
      "unique": false,
      "name": "ix_customTourQuotations_request_created"
    }
  ],
  "customTours": [
    {
      "keys": {
        "requestId": 1
      },
      "unique": false,
      "name": "ix_customTours_request"
    },
    {
      "keys": {
        "quotationId": 1
      },
      "unique": false,
      "name": "ix_customTours_quotation"
    },
    {
      "keys": {
        "tourId": 1
      },
      "unique": false,
      "name": "ix_customTours_tour"
    }
  ],
  "departureBudgets": [
    {
      "keys": {
        "departureId": 1
      },
      "unique": false,
      "name": "ix_departureBudgets_departure"
    }
  ],
  "expenses": [
    {
      "keys": {
        "departureId": 1,
        "status": 1
      },
      "unique": false,
      "name": "ix_expenses_departure_status"
    }
  ],
  "tourIncidents": [
    {
      "keys": {
        "departureId": 1,
        "createdAt": -1
      },
      "unique": false,
      "name": "ix_tourIncidents_departure_created"
    }
  ],
  "scheduleChangeRequests": [
    {
      "keys": {
        "departureId": 1,
        "status": 1
      },
      "unique": false,
      "name": "ix_scheduleChangeRequests_departure_status"
    }
  ],
  "departureCancellations": [
    {
      "keys": {
        "departureId": 1,
        "cancelledAt": -1
      },
      "unique": false,
      "name": "ix_departureCancellations_departure_cancelled"
    }
  ],
  "bookingTransfers": [
    {
      "keys": {
        "bookingId": 1,
        "transferredAt": -1
      },
      "unique": false,
      "name": "ix_bookingTransfers_booking_time"
    }
  ],
  "tourReviews": [
    {
      "keys": {
        "bookingId": 1,
        "customerId": 1
      },
      "unique": true,
      "name": "uq_tourReviews_booking_customer"
    }
  ],
  "favoriteTours": [
    {
      "keys": {
        "customerId": 1,
        "tourId": 1
      },
      "unique": true,
      "name": "uq_favoriteTours_customer_tour"
    }
  ],
  "notifications": [
    {
      "keys": {
        "recipientAccountId": 1,
        "isRead": 1,
        "createdAt": -1
      },
      "unique": false,
      "name": "ix_notifications_recipient_read_created"
    }
  ],
  "systemLogs": [
    {
      "keys": {
        "createdAt": -1,
        "action": 1
      },
      "unique": false,
      "name": "ix_systemLogs_created_action"
    },
    {
      "keys": {
        "accountId": 1,
        "createdAt": -1
      },
      "unique": false,
      "name": "ix_systemLogs_account_created"
    }
  ],
  "contactMessages": [
    {
      "keys": {
        "status": 1,
        "createdAt": -1
      },
      "unique": false,
      "name": "ix_contactMessages_status_created"
    }
  ],
  "loginSessions": [
    {
      "keys": {
        "refreshTokenHash": 1
      },
      "unique": true,
      "name": "uq_loginSessions_refresh_hash"
    },
    {
      "keys": {
        "accountId": 1,
        "status": 1
      },
      "unique": false,
      "name": "ix_loginSessions_account_status"
    }
  ],
  "passwordResetTokens": [
    {
      "keys": {
        "tokenHash": 1
      },
      "unique": true,
      "name": "uq_passwordResetTokens_hash"
    },
    {
      "keys": {
        "accountId": 1,
        "expiresAt": 1
      },
      "unique": false,
      "name": "ix_passwordResetTokens_account_expiry"
    }
  ],
  "roleHistory": [
    {
      "keys": {
        "accountId": 1,
        "createdAt": -1
      },
      "unique": false,
      "name": "ix_roleHistory_account_created"
    }
  ]
};
for (const [collection, defs] of Object.entries(INDEXES)) {
  for (const def of defs) {
    const options = { name: def.name };
    if (def.unique) options.unique = true;
    targetDb.getCollection(collection).createIndex(def.keys, options);
    print(`[INDEX] ${collection}.${def.name}`);
  }
}

// Seed data copied from INSERT statements in the SQL source. No admin account/password is created.
const seedNow = new Date();
const ROLE_SEEDS = [
  {
    "code": "ADMIN",
    "name": "Quản trị viên",
    "description": "Quản lý toàn bộ hệ thống"
  },
  {
    "code": "QUAN_LY_TONG",
    "name": "Quản lý tổng",
    "description": "Quản lý tổng thể"
  },
  {
    "code": "TRUONG_BAN",
    "name": "Trưởng ban",
    "description": "Quản lý một ban"
  },
  {
    "code": "HDV",
    "name": "Hướng dẫn viên",
    "description": "Thực hiện tour"
  },
  {
    "code": "NHAN_VIEN",
    "name": "Nhân viên",
    "description": "Nhân viên nội bộ"
  },
  {
    "code": "KHACH_HANG",
    "name": "Khách hàng",
    "description": "Người sử dụng dịch vụ"
  }
];
for (const item of ROLE_SEEDS) targetDb.roles.updateOne({ code: item.code }, { $setOnInsert: { ...item, createdAt: seedNow, updatedAt: seedNow } }, { upsert: true });

print("\n=== DPV Tour Du Lich MongoDB initialization completed ===");
print(`Database: ${DB_NAME}`);
print(`Collections expected: ${COLLECTION_NAMES.length}`);
print(`Collections present: ${targetDb.getCollectionNames().filter(n => COLLECTION_NAMES.includes(n)).length}`);
print("No existing documents were deleted or overwritten.");