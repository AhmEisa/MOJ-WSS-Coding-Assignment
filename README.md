<<<<<<< HEAD
# MOJ-WSS-Coding-Assignment
Product Management System - A full-stack application built with .NET Core and Vue.js
=======
# Product Management System

A comprehensive full-stack application for managing products, suppliers, and inventory with a modern architecture built on .NET 8 and Vue.js 3.

## 🚀 Features

- **Product Management**: CRUD operations for products with inventory tracking
- **Supplier Management**: Complete supplier lifecycle management
- **Statistics Dashboard**: Real-time analytics and reporting
- **Lookup Services**: Dynamic enum value management
- **Modern UI**: Responsive Vue.js frontend with Tailwind CSS
- **RESTful API**: Clean ASP.NET Core Web API with CQRS pattern
- **Comprehensive Testing**: Unit tests for all backend components

## 🏗️ Architecture

### Backend (.NET 8)
- **Clean Architecture** with Domain, Application, Infrastructure, and API layers
- **CQRS Pattern** using MediatR for command/query separation
- **Repository Pattern** with Entity Framework Core
- **Unit of Work** pattern for transaction management
- **Comprehensive Unit Testing** with xUnit and Moq

### Frontend (Vue.js 3)
- **Composition API** with TypeScript
- **Vite** for fast development and building
- **Tailwind CSS** for modern, responsive styling
- **Vue Router** for navigation
- **Pinia** for state management

## 📁 Project Structure

```
ProductManagementSystem/
├── ProductManagementSystem.Domain/          # Domain entities and enums
├── ProductManagementSystem.Application/     # Application services and DTOs
├── ProductManagementSystem.Infrastructure/  # Data access and external services
├── ProductManagementSystem.API/            # Web API controllers
├── ProductManagementSystem.Tests/          # Unit tests
├── ProductManagementSystem.Web/            # Vue.js frontend
└── docs/                                   # Documentation
```

## 🛠️ Prerequisites

- **.NET 8 SDK**
- **Node.js 18+** and npm
- **SQL Server** or **SQLite** (for development)
- **Visual Studio 2022** or **VS Code**

## 🚀 Getting Started

### Backend Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/product-management-system.git
   cd product-management-system
   ```

2. **Restore .NET dependencies**
   ```bash
   dotnet restore
   ```

3. **Update connection string** in `ProductManagementSystem.API/appsettings.json`
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ProductManagementSystem;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

4. **Run database migrations**
   ```bash
   cd ProductManagementSystem.API
   dotnet ef database update
   ```

5. **Run the API**
   ```bash
   dotnet run
   ```

### Frontend Setup

1. **Navigate to frontend directory**
   ```bash
   cd ProductManagementSystem.Web
   ```

2. **Install dependencies**
   ```bash
   npm install
   ```

3. **Start development server**
   ```bash
   npm run dev
   ```

4. **Build for production**
   ```bash
   npm run build
   ```

## 🧪 Running Tests

### Backend Tests
```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test ProductManagementSystem.Tests/
```

### Frontend Tests
```bash
cd ProductManagementSystem.Web
npm run test
```

## 📊 API Endpoints

### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product
- `GET /api/products/search?term={searchTerm}` - Search products
- `GET /api/products/reorder` - Get products needing reorder
- `GET /api/products/min-orders` - Get product with minimum orders

### Suppliers
- `GET /api/suppliers` - Get all suppliers
- `GET /api/suppliers/{id}` - Get supplier by ID
- `POST /api/suppliers` - Create new supplier
- `PUT /api/suppliers/{id}` - Update supplier
- `DELETE /api/suppliers/{id}` - Delete supplier

### Statistics
- `GET /api/statistics` - Get system statistics

### Lookups
- `GET /api/lookups/quantity-per-unit` - Get quantity per unit options

## 🗄️ Database Schema

### Products Table
- `Id` (Primary Key)
- `Name`
- `QuantityPerUnit` (Enum: Box, Kilo, Liter, Piece, etc.)
- `UnitPrice`
- `UnitsInStock`
- `UnitsOnOrder`
- `ReorderLevel`
- `SupplierId` (Foreign Key)

### Suppliers Table
- `Id` (Primary Key)
- `Name`
- `ContactName`
- `ContactTitle`
- `Address`
- `City`
- `Country`
- `Phone`
- `Email`

## 🔧 Configuration

### Environment Variables
```bash
# Backend
ASPNETCORE_ENVIRONMENT=Development
ConnectionStrings__DefaultConnection=your_connection_string

# Frontend
VITE_API_BASE_URL=http://localhost:5000/api
```

### App Settings
Key configuration options can be found in:
- `ProductManagementSystem.API/appsettings.json`
- `ProductManagementSystem.Web/.env`

## 🚀 Deployment

### Backend Deployment
```bash
# Publish for production
dotnet publish -c Release -o ./publish

# Docker deployment
docker build -t product-management-api .
docker run -p 5000:5000 product-management-api
```

### Frontend Deployment
```bash
# Build for production
npm run build

# Deploy dist/ folder to your hosting provider
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🆘 Support

If you encounter any issues or have questions:
- Create an issue in the GitHub repository
- Check the documentation in the `docs/` folder
- Review the setup guides in the root directory

## 🙏 Acknowledgments

- Built with [.NET 8](https://dotnet.microsoft.com/)
- Frontend powered by [Vue.js 3](https://vuejs.org/)
- Styling with [Tailwind CSS](https://tailwindcss.com/)
- Testing with [xUnit](https://xunit.net/) and [Moq](https://github.com/moq/moq4)

---

**Happy Coding! 🎉** 
>>>>>>> 2ba19ff (Initial commit: Product Management System with .NET Core and Vue.js)
