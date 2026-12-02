#!/bin/zsh
set -e
printf 'Пароль MySQL для генерації моделей: '
read -rs NORTHWIND_SCAFFOLD_PASSWORD
printf '\n'
if [[ "$NORTHWIND_SCAFFOLD_PASSWORD" == *';'* || "$NORTHWIND_SCAFFOLD_PASSWORD" == *"'"* ]]; then
  printf 'Пароль містить символи, для яких потрібен інший спосіб передачі.\n' >&2
  exit 1
fi
connection="Server=127.0.0.1;Port=3306;Database=northwind_ef_practice;User=root;Password=$NORTHWIND_SCAFFOLD_PASSWORD;"
dotnet ef dbcontext scaffold "$connection" MySql.EntityFrameworkCore --context NorthwindGeneratedContext --output-dir Data/Generated --namespace NorthwindEfDesktop.Data.Generated --context-namespace NorthwindEfDesktop.Data.Generated --no-onconfiguring
unset NORTHWIND_SCAFFOLD_PASSWORD connection
