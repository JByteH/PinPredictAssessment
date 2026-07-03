# Database Scripts

The database scripts are organized under one `grate` migration root.

- `database/Grate/up`: one-time migrations that create and update the `Oms` and `OmsRefs` schemas.
- `database/Grate/sprocs`: stored procedures for the `Oms` schema.

The current scripts target MySQL.

From the repository root, run the MySQL container and single grate migration container with:

```powershell
docker compose up
```

`docker-compose.yml` runs grate once against `Oms`. The scripts still create and maintain both `Oms` and `OmsRefs`, but grate migration history is stored only for the `Oms` target.
