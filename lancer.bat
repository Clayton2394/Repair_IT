@echo off
chcp 65001 > nul
setlocal
cd /d "%~dp0"

echo ==========================================
echo   RepairIT - lancement de tous les projets
echo ==========================================

echo [1/4] Compilation de la solution...
dotnet build RepairIT.sln -v q --nologo
if errorlevel 1 (
    echo La compilation a echoue. Lancement annule.
    pause
    exit /b 1
)

echo [2/4] Demarrage de PostgreSQL (Docker, port 5432)...
docker compose up -d --wait
if errorlevel 1 (
    echo PostgreSQL n'a pas pu demarrer. Verifiez que Docker Desktop est lance.
    pause
    exit /b 1
)

echo [3/4] Demarrage des microservices (une fenetre par service)...
start "RepairIT.CatalogService  :5101" cmd /k dotnet run --no-build --project src\RepairIT.CatalogService
start "RepairIT.UserService     :5102" cmd /k dotnet run --no-build --project src\RepairIT.UserService
start "RepairIT.RepairService   :5103" cmd /k dotnet run --no-build --project src\RepairIT.RepairService
start "RepairIT.SalesService    :5104" cmd /k dotnet run --no-build --project src\RepairIT.SalesService
start "RepairIT.AuthService     :5105" cmd /k dotnet run --no-build --project src\RepairIT.AuthentificationService
start "RepairIT.CustomerService :5106" cmd /k dotnet run --no-build --project src\RepairIT.CustomerService

echo [4/4] Demarrage du front Blazor...
start "RepairIT.Client          :5000" cmd /k dotnet run --no-build --project src\RepairIT.Client

echo.
echo Front       : http://localhost:5000
echo Admin       : http://localhost:5000/admin
echo Catalogue   : http://localhost:5101/api/ordinateurs
echo Utilisateurs: http://localhost:5102/api/utilisateurs
echo Clients     : http://localhost:5106/api/clients
echo Reparations : http://localhost:5103/api/reparations
echo Ventes      : http://localhost:5104/api/ventes
echo Statistiques: http://localhost:5104/api/statistiques
echo Swagger     : http://localhost:5101/swagger  (idem sur 5102 a 5106)
echo PostgreSQL  : localhost:5432  (utilisateur repairit / mot de passe repairit)
echo.
echo Fermez les fenetres ouvertes (ou lancez arreter.bat) pour tout arreter.

timeout /t 8 > nul
start "" http://localhost:5000
endlocal
