# Database Scripts Policy

Only safe connectivity verification is provided initially. New scripts must be categorized as `init`, `indexes`, `validators`, `seed`, `migration`, `verify`, or `backup`. Every write script requires owner, environment guard, dry-run where possible, idempotency, explicit database name check and review. Destructive operations are forbidden in routine scripts.
