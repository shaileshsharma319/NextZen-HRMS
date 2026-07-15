# Upgrade guide
Back up the database and protected storage, verify the checksum, read the changelog, deploy compatible application images, run EF migrations once, then execute readiness and smoke checks. Do not downgrade across destructive migrations. Restore the previous images and verified backup only through the approved disaster-recovery procedure.
