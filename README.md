# Smart Inventory, Procurement & Distribution ERP (KSA)

A comprehensive Enterprise Resource Planning system designed specifically for Saudi Arabia, featuring multi-branch inventory management, procurement workflows, and real-time distribution tracking.

## 🌟 Features

### Core Modules
- **Authentication & Authorization** - JWT-based with role management (Admin, BranchManager, Storekeeper, Procurement)
- **Product Management** - Complete CRUD with barcode support, categories, and reorder thresholds
- **Branch Management** - Multi-location support with central and branch offices
- **Vendor Management** - Supplier database with performance rating
- **Stock Management** - Real-time inventory tracking across branches
- **Procurement** - Purchase requests and purchase orders workflow
- **Distribution** - Transfer orders between branches
- **Real-time Updates** - SignalR for live notifications and stock updates

### Saudi Arabia Specific Features
- **Arabic & English Localization** - Full bilingual support
- **Hijri Calendar** - Islamic calendar integration
- **SAR Currency** - Saudi Riyal pricing
- **KSA Cities** - Pre-configured for Riyadh, Jeddah, Makkah

## 🏗️ Architecture

### Backend (.NET 9)
- **ASP.NET Core 9 Web API** - RESTful API with Swagger documentation
- **Entity Framework Core** - Code First approach with SQL Server
- **JWT Authentication** - Secure token-based authentication
- **SignalR** - Real-time communication
- **DinkToPdf** - PDF generation for reports and invoices

### Database
- **SQL Server** - Primary database
- **Azure SQL** - Cloud deployment option
- **Comprehensive Schema** - 15+ tables with proper relationships

### Frontend (Coming Soon)
- **Angular 20** - Modern SPA framework
- **Angular Material** - Material Design components
- **SignalR Client** - Real-time updates
- **Responsive Design** - Mobile-friendly interface

## 🚀 Quick Start

### Prerequisites
- .NET 9 SDK
- SQL Server (LocalDB or Full SQL Server)
- Visual Studio 2022 or VS Code

### Database Setup
1. Update connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=YOUR_SERVER;Initial Catalog=SIP_ERP;Persist Security Info=True;User ID=sa;Password=YOUR_PASSWORD;Encrypt=True;Trust Server Certificate=True;MultipleActiveResultSets=true"
  }
}
```

### Running the Application
1. **Clone the repository**
```bash
git clone <repository-url>
cd SmartInventoryKSA
```

2. **Restore packages**
```bash
dotnet restore
```

3. **Update database**
```bash
cd src/SmartInventory.Api
dotnet ef database update --project ../SmartInventory.Infrastructure --startup-project .
```

4. **Run the API**
```bash
dotnet run
```

5. **Access Swagger Documentation**
   - Open browser to `https://localhost:7017/swagger` or `http://localhost:5094/swagger`

### Default Login Credentials
- **Username:** admin
- **Password:** admin123
- **Role:** Admin

## 📊 Database Schema

### Core Tables
- **Users** - System users with role-based access
- **Roles** - Admin, BranchManager, Storekeeper, Procurement
- **Branches** - Multi-location support
- **Products** - Inventory items with SKU and barcode
- **Batches** - Product batch tracking with expiry dates
- **BranchStocks** - Stock levels per branch
- **StockTransactions** - All stock movements
- **Vendors** - Supplier information
- **PurchaseRequests** - Internal purchase requests
- **PurchaseOrders** - Vendor purchase orders
- **TransferOrders** - Inter-branch transfers
- **Notifications** - System alerts and notifications

## 🔧 API Endpoints

### Authentication
- `POST /api/v1/auth/login` - User login
- `POST /api/v1/auth/refresh` - Refresh token
- `POST /api/v1/auth/validate` - Validate token

### Products
- `GET /api/v1/products` - List products (paginated)
- `GET /api/v1/products/{id}` - Get product details
- `POST /api/v1/products` - Create product
- `PUT /api/v1/products/{id}` - Update product
- `DELETE /api/v1/products/{id}` - Delete product

### Branches
- `GET /api/v1/branches` - List all branches
- `GET /api/v1/branches/{id}` - Get branch details
- `POST /api/v1/branches` - Create branch
- `PUT /api/v1/branches/{id}` - Update branch
- `DELETE /api/v1/branches/{id}` - Delete branch

### Vendors
- `GET /api/v1/vendors` - List vendors (paginated)
- `GET /api/v1/vendors/{id}` - Get vendor details
- `POST /api/v1/vendors` - Create vendor
- `PUT /api/v1/vendors/{id}` - Update vendor
- `DELETE /api/v1/vendors/{id}` - Delete vendor

### SignalR Hub
- **Endpoint:** `/hubs/stock`
- **Groups:** `branch-{branchId}`, `admin`
- **Methods:** `JoinBranchGroup`, `LeaveBranchGroup`, `JoinAdminGroup`, `LeaveAdminGroup`

## 🛡️ Security Features

- **JWT Authentication** - Secure token-based authentication
- **Role-based Authorization** - Granular permission system
- **Password Hashing** - BCrypt for secure password storage
- **CORS Configuration** - Cross-origin request security
- **Input Validation** - Comprehensive data validation

## 📱 Real-time Features

- **Stock Updates** - Live inventory changes
- **Transfer Notifications** - Real-time transfer status
- **Low Stock Alerts** - Automatic reorder notifications
- **Purchase Order Updates** - Procurement workflow notifications

## 🌍 Localization

- **Arabic Support** - Right-to-left text support
- **English Support** - Left-to-right text support
- **Hijri Calendar** - Islamic calendar integration
- **SAR Currency** - Saudi Riyal formatting
- **KSA Timezone** - Local time handling

## 📈 Future Enhancements

- [ ] Angular 20 Frontend
- [ ] Mobile App (MAUI or Ionic)
- [ ] Advanced Reporting
- [ ] Barcode Scanning
- [ ] Email/SMS Notifications
- [ ] Advanced Analytics
- [ ] Machine Learning for Demand Forecasting
- [ ] E-invoicing Integration
- [ ] Azure Cloud Deployment

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Support

For support and questions:
- Create an issue in the repository
- Contact the development team
- Check the documentation

## 🏢 About

This ERP system is designed specifically for Saudi Arabian businesses requiring comprehensive inventory, procurement, and distribution management across multiple branches.

---

**Built with ❤️ for Saudi Arabia**
