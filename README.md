# Full Stack Solution

## Requirements

- .NET 8 SDK
- Node.js 18+

## Run the API

```bash
cd src/SalaryFinanceAPI
dotnet run
```

Listens on `https://localhost:7100` and `http://localhost:5100`. Swagger UI is at the root URL.

## Build the client

```bash
cd src/SalaryFinanceAPIClient
dotnet build
```

## Run the UI

Build the components, copy the bundle, then start the host:

```bash
cd src/UI_X
npm install
npm run build:wc
cp dist/uix-components.umd.js ../UI_Host/public/

cd ../UI_Host
npm install
npm run dev
```

Open `http://localhost:8080`.
