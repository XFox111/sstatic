#!/bin/sh

# if first arg is hash-password, then run the password hashing command and exit
if [ "$1" = "hash-password" ]; then
	dotnet SStatic.dll "$@"
	exit $?
fi

echo "sstatic";
echo "Version: $SSTATIC_VERSION";
echo "Commit hash: $SSTATIC_COMMIT";

DATA_ROOT="$(dotnet SStatic.dll get-root)"

echo "DATA_ROOT=$DATA_ROOT"

echo "Ensuring data directories exist and have proper ownership..."
mkdir -p "$DATA_ROOT"
chown -R $APP_UID:$APP_UID $DATA_ROOT

echo "Starting SStatic..."
exec su -p app -c "cd /app; dotnet SStatic.dll $@"
