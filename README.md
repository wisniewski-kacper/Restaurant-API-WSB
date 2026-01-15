# Restaurant CRM - API (Backend)

Aplikacja backendowa Restaurant CRM - ASP.NET Core Web API z Entity Framework Core i MySQL.

## 📋 Spis treści

- [Wymagania](#wymagania)
- [Jak uruchomić całą aplikację](#jak-uruchomić-całą-aplikację)
- [Jak uruchomić tylko API lokalnie](#jak-uruchomić-tylko-api-lokalnie)
- [Pierwsze kroki po uruchomieniu](#pierwsze-kroki-po-uruchomieniu)
- [Struktura projektu](#struktura-projektu)
- [Najczęstsze problemy](#najczęstsze-problemy)

---

## 🔧 Wymagania

### Wymagania minimalne (Docker - ZALECANE):
- **Docker Desktop** (najnowsza wersja): [Pobierz tutaj](https://www.docker.com/products/docker-desktop)
- **Git**: [Pobierz tutaj](https://git-scm.com/downloads)

### Wymagania do uruchomienia lokalnego (bez Dockera):
- **.NET SDK 8.0**: [Pobierz tutaj](https://dotnet.microsoft.com/download/dotnet/8.0)
- **MySQL Server 8.0+** zainstalowany i uruchomiony
- **Git**: [Pobierz tutaj](https://git-scm.com/downloads)

### Sprawdzenie wersji:

Otwórz terminal/wiersz polecenia i wpisz:

```bash
# Sprawdź wersję Dockera
docker --version
# Powinno pokazać: Docker version 24.x.x lub wyżej

# Sprawdź czy Docker działa
docker ps
# Jeśli pokazuje listę (nawet pustą) - działa!

# Sprawdź wersję .NET (jeśli uruchamiasz lokalnie)
dotnet --version
# Powinno pokazać: 8.0.x

# Sprawdź wersję Git
git --version
# Powinno pokazać: git version 2.x.x
```

---

## 🚀 Jak uruchomić całą aplikację

### Krok 1: Sklonuj repozytoria

Otwórz terminal/wiersz polecenia i przejdź do folderu, gdzie chcesz mieć projekt:

```bash
# Sklonuj wszystkie trzy repozytoria
git clone <URL-do-restaurant-crm-api>
git clone <URL-do-restaurant-crm-client>
git clone <URL-do-restaurant-crm-kitchen>
```

**WAŻNE:** Wszystkie trzy foldery muszą być w tym samym katalogu:
```
C:\Users\TwojeImię\Desktop\
├── restaurant-crm-api/
├── restaurant-crm-client/
└── restaurant-crm-kitchen/
```

### Krok 2: Uruchom Docker Desktop

1. Uruchom **Docker Desktop**
2. Poczekaj aż Docker się w pełni załaduje (ikona w pasku zadań przestanie się kręcić)

### Krok 3: Uruchom aplikację

Przejdź do folderu `deploy` w repo API:

```bash
cd restaurant-crm-api/deploy
```

Uruchom Docker Compose:

```bash
docker compose up -d --build
```

**Co się dzieje?**
- `docker compose up` - uruchamia wszystkie kontenery (MySQL, API, Client, Kitchen)
- `-d` - uruchamia w tle (detached mode)
- `--build` - buduje obrazy od nowa (ważne przy pierwszym uruchomieniu)

### Krok 4: Poczekaj na uruchomienie

Pierwsze uruchomienie może zająć **5-10 minut** (pobieranie obrazów, budowanie, migracje bazy).

Sprawdź status kontenerów:

```bash
docker compose ps
```

Powinny być **4 kontenery** w statusie "running":
- `restaurant-mysql`
- `restaurant-api`
- `restaurant-client`
- `restaurant-kitchen`

Sprawdź logi (jeśli coś nie działa):

```bash
# Logi wszystkich kontenerów
docker compose logs

# Logi konkretnego kontenera
docker compose logs api
docker compose logs mysql
```

### Krok 5: Otwórz aplikację w przeglądarce

Po uruchomieniu, otwórz:

- **Swagger (API)**: http://localhost:8080/swagger
- **Klient (rezerwacje)**: http://localhost:5173
- **Kuchnia**: http://localhost:5174

---

## 🎯 Pierwsze kroki po uruchomieniu

### 1. Zaloguj się do Klienta

- Otwórz: http://localhost:5173
- Wpisz PIN: **1111** (rola Customer)
- Kliknij "Zaloguj"

### 2. Stwórz rezerwację

1. Przejdź do zakładki **"Rezerwacje"**
2. Kliknij **"Nowa rezerwacja"**
3. Wypełnij formularz:
   - Imię i nazwisko: "Jan Kowalski"
   - Email: "jan@example.com"
   - Telefon: "123456789"
   - Data: wybierz jutrzejszą datę
   - Godzina: 18:00
   - Liczba osób: 2
   - Stolik: Wybierz dowolny
4. Kliknij **"Utwórz rezerwację"**

### 3. Złóż zamówienie

1. Przejdź do zakładki **"Zamówienia"**
2. Kliknij **"Nowe zamówienie"**
3. Wybierz utworzoną rezerwację
4. Dodaj pozycje menu (wpisz ilości przy wybranych daniach)
5. Kliknij **"Złóż zamówienie"**

### 4. Obsłuż zamówienie w Kuchni

- Otwórz: http://localhost:5174
- Wpisz PIN: **1234** (rola Kitchen)
- Przejdź do **"Tablica zamówień"**
- Znajdź swoje zamówienie ze statusem **"Nowe"**
- Zmień status na **"W przygotowaniu"** → **"Gotowe"** → **"Podane"**
- Wróć do klienta i zobacz zaktualizowany status!

---

## 📁 Struktura projektu

```
restaurant-crm-api/
├── deploy/                          # Pliki Docker Compose
│   ├── docker-compose.yml          # Główny plik konfiguracji
│   ├── .env                        # Zmienne środowiskowe
│   └── nginx/                      # Konfiguracja nginx dla frontów
├── src/
│   └── RestaurantCRM.Api/
│       ├── Controllers/            # API endpoints
│       │   ├── AuthController.cs   # Login (JWT)
│       │   ├── TablesController.cs # Stoliki
│       │   ├── ReservationsController.cs  # Rezerwacje
│       │   ├── MenuController.cs   # Menu
│       │   └── OrdersController.cs # Zamówienia
│       ├── Domain/Entities/        # Modele domenowe
│       ├── Application/            # DTOs i serwisy
│       ├── Infrastructure/         # DbContext, migracje, seeding
│       └── Program.cs              # Konfiguracja aplikacji
├── Dockerfile                      # Dockerfile dla API
└── README.md                       # Ten plik
```

---

## 🛠️ Jak uruchomić tylko API lokalnie

### Krok 1: Uruchom MySQL

Opcja A - Docker (zalecane):
```bash
docker run --name mysql-local -e MYSQL_ROOT_PASSWORD=rootpassword -e MYSQL_DATABASE=restaurant_crm -p 3306:3306 -d mysql:8.0
```

Opcja B - Zainstaluj MySQL ręcznie i utwórz bazę `restaurant_crm`.

### Krok 2: Zbuduj i uruchom API

```bash
cd restaurant-crm-api/src/RestaurantCRM.Api

# Zainstaluj zależności
dotnet restore

# Zastosuj migracje (tworzy tabele w bazie)
dotnet ef database update

# Uruchom aplikację
dotnet run
```

API będzie dostępne pod: **http://localhost:8080**

Swagger UI: **http://localhost:8080/swagger**

---

## ⚙️ Zmienne środowiskowe

Plik `/deploy/.env`:

```env
MYSQL_ROOT_PASSWORD=rootpassword    # Hasło do MySQL
MYSQL_DATABASE=restaurant_crm       # Nazwa bazy danych

DB_SERVER=mysql                     # Adres serwera bazy (w Docker: nazwa kontenera)
DB_PORT=3306
DB_NAME=restaurant_crm
DB_USER=root
DB_PASSWORD=rootpassword

JWT_KEY=SuperSecretKeyForRestaurantCRMApplication123456789
JWT_ISSUER=RestaurantCRM
JWT_AUDIENCE=RestaurantCRMClients
```

---

## 🔍 Najczęstsze problemy

### Problem 1: Port 3306 (MySQL) jest zajęty

**Objaw:**
```
Error: bind: address already in use
```

**Rozwiązanie:**
1. Sprawdź czy masz innego MySQL uruchomionego lokalnie
2. Zatrzymaj lokalnego MySQL:
   ```bash
   # Windows (jako Administrator)
   net stop MySQL80

   # Linux/Mac
   sudo systemctl stop mysql
   ```
3. Albo zmień port w `docker-compose.yml`:
   ```yaml
   ports:
     - "3307:3306"  # Zmień z 3306 na 3307
   ```

### Problem 2: Port 8080 (API) jest zajęty

**Rozwiązanie:**
Zmień port w `docker-compose.yml`:
```yaml
ports:
  - "8081:8080"  # Zmień z 8080 na 8081
```

I zaktualizuj `ApiBaseUrl` w frontach (client/kitchen `appsettings.json`):
```json
{
  "ApiBaseUrl": "http://localhost:8081"
}
```

### Problem 3: Docker nie działa / WSL2 problem (Windows)

**Objaw:**
```
error during connect: This error may indicate that the docker daemon is not running
```

**Rozwiązanie:**
1. Upewnij się że Docker Desktop jest uruchomiony
2. Na Windows może być potrzebny WSL2:
   - Otwórz PowerShell jako Administrator
   - Wpisz: `wsl --install`
   - Uruchom ponownie komputer

### Problem 4: Migracje się nie wykonały

**Objaw:**
API zwraca błędy "Table doesn't exist" w logach.

**Rozwiązanie:**
```bash
# Zatrzymaj kontenery
docker compose down

# Usuń volumen bazy danych
docker volume rm restaurant_mysql_data

# Uruchom ponownie
docker compose up -d --build
```

### Problem 5: CORS error w przeglądarce

**Objaw:**
```
Access to fetch at 'http://localhost:8080' from origin 'http://localhost:5173' has been blocked by CORS policy
```

**Rozwiązanie:**
To nie powinno się zdarzyć - API ma CORS skonfigurowany dla wszystkich originów. Jeśli jednak występuje:
1. Sprawdź czy API działa: http://localhost:8080/swagger
2. Sprawdź logi API: `docker compose logs api`
3. Upewnij się że używasz prawidłowego `ApiBaseUrl` w frontach

### Problem 6: Jak wyczyścić bazę danych i zacząć od nowa?

```bash
# Zatrzymaj wszystko
docker compose down

# Usuń volumen z danymi
docker volume rm restaurant_mysql_data

# Uruchom ponownie (seedowanie danych nastąpi automatycznie)
docker compose up -d --build
```

### Problem 7: Jak zatrzymać aplikację?

```bash
# W folderze deploy/
docker compose down

# Jeśli chcesz też usunąć volumeny (baza danych)
docker compose down -v
```

### Problem 8: Zbyt wolne działanie / brak pamięci

Docker Desktop może potrzebować więcej zasobów:
1. Otwórz **Docker Desktop**
2. Settings → Resources
3. Zwiększ CPU (min. 2 rdzenie) i RAM (min. 4GB)
4. Kliknij "Apply & Restart"

---

## 📚 Dodatkowe informacje

### Endpointy API

Wszystkie endpointy wymagają JWT tokenu (oprócz `/api/auth/login`).

**Auth:**
- `POST /api/auth/login` - logowanie (zwraca JWT)

**Tables:**
- `GET /api/tables` - lista stolików

**Reservations:**
- `GET /api/reservations` - lista rezerwacji
- `POST /api/reservations` - nowa rezerwacja

**Menu:**
- `GET /api/menu` - lista pozycji menu
- `GET /api/menu/categories` - lista kategorii

**Orders:**
- `GET /api/orders` - lista zamówień (filtrowanie: `?status=New`)
- `POST /api/orders` - nowe zamówienie
- `PATCH /api/orders/{id}/status` - aktualizacja statusu (tylko Kitchen)

### Dane seedowane (przykładowe dane)

Po pierwszym uruchomieniu baza zawiera:
- **8 stolików** (1, 2, 3, 4, 5, 6, 7, VIP1)
- **12 pozycji menu** (zupy, dania główne, desery, napoje)
- **2 przykładowe rezerwacje** na jutro
- **1 przykładowe zamówienie**

### Role i PINy

- **Customer** (PIN: 1111) - dostęp do rezerwacji i zamówień
- **Kitchen** (PIN: 1234) - dostęp do tablicy zamówień i zmiany statusów

---

## 🆘 Pomoc

Jeśli nadal masz problemy:

1. Sprawdź logi:
   ```bash
   docker compose logs api
   ```

2. Sprawdź czy wszystkie kontenery działają:
   ```bash
   docker compose ps
   ```

3. Usuń wszystko i zacznij od nowa:
   ```bash
   docker compose down -v
   docker compose up -d --build
   ```

---

**Powodzenia! 🎉**
