#!/bin/bash
# Chỉ chạy QuanLiTraSua.sql khi chưa có CSDL, vì script đó xoá CSDL cũ.
set -e
sql() { /opt/mssql-tools18/bin/sqlcmd -C -S db -U sa -b "$@"; }

for i in $(seq 1 30); do
    tt=$(sql -h -1 -W -Q "SET NOCOUNT ON; SELECT CASE WHEN DB_ID('QuanLiTraSua') IS NULL THEN 'CHUACO' ELSE CAST(DATABASEPROPERTYEX('QuanLiTraSua','Status') AS VARCHAR(20)) END")
    case "$tt" in
        CHUACO) sql -f 65001 -i /QuanLiTraSua.sql; exit 0 ;;
        ONLINE) echo "Da co CSDL, giu nguyen du lieu."; exit 0 ;;
    esac
    sleep 2
done
echo "CSDL chua san sang: $tt"
exit 1
