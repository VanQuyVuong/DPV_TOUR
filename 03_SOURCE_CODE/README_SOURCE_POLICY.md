# Source Code Creation Policy

## Project creation belongs to the human team

This foundation pack deliberately does not create any application solution/project. Team creates projects using its selected IDE after decisions are approved.

## Before creating a project

- Confirm platform decision and ADR.
- Confirm runtime/framework support lifecycle.
- Confirm repository root and exact folder path.
- Confirm package manager and lockfile.
- Confirm build/test commands and CI requirements.
- Confirm secrets/configuration policy.

## Never

- Create nested duplicate projects accidentally.
- Copy old scaffold without auditing package/runtime versions.
- Commit generated build/cache folders.
- Put DB credentials or real customer data in sample configs.
- Implement business rules independently in each client.
