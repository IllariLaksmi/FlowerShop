# FlowerShop Management System

A comprehensive, scalable web application for managing a flower shop business. Built with .NET 7+ backend and React.js frontend, featuring real-time order management, inventory tracking, and external channel integrations.

## 🏗️ Architecture

This project follows Clean Architecture principles with the following layers:

- **Domain**: Core business entities and rules
- **Application**: Use cases and interfaces
- **Infrastructure**: Data access, messaging, and external services
- **API**: Controllers and authentication
- **Frontend**: React PWA with real-time capabilities

## 🚀 Features

### Core Functionality
- **Product Management**: Comprehensive catalog for flowers, plants, pots, accessories, gifts, and beverages
- **Order Management**: Complete order lifecycle with real-time updates
- **Customer Management**: Customer profiles and order history
- **Inventory Tracking**: Stock management with low-stock alerts
- **Payment Processing**: Multiple payment methods and status tracking

### Real-time Features
- **Live Order Dashboard**: TV-friendly display for order monitoring
- **WebSocket Integration**: Real-time order updates via SignalR
- **Fallback Polling**: Ensures reliability when WebSocket is unavailable

### External Integrations
- **WhatsApp Business**: Product catalog and order notifications
- **Facebook Shops**: Multi-channel sales management
- **Rappi**: Delivery platform integration

### Security & Compliance
- **JWT Authentication**: Secure token-based authentication
- **Role-based Authorization**: Granular access control
- **GDPR Compliance**: Data protection and privacy controls
- **Input Validation**: XSS and injection attack prevention
- **HTTPS Enforcement**: Secure communication protocols

## 🛠️ Tech Stack

### Backend
- **.NET 7+**: Modern C# framework
- **Entity Framework Core**: ORM with PostgreSQL
- **SignalR**: Real-time communication
- **RabbitMQ**: Message queuing
- **JWT**: Authentication and authorization
- **Serilog**: Structured logging

### Frontend
- **React 18**: Modern UI framework
- **Material-UI**: Component library
- **Redux Toolkit**: State management
- **SignalR Client**: Real-time updates
- **PWA**: Progressive Web App capabilities

### Database & Infrastructure
- **PostgreSQL**: Primary database
- **RabbitMQ**: Message broker
- **Docker**: Containerization
- **Nginx**: Reverse proxy and static file serving

## 🚀 Quick Start

### Prerequisites
- .NET 7 SDK
- Node.js 18+
- Docker and Docker Compose
- PostgreSQL (or use Docker)

### Development Setup

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd flowershop
   ```

2. **Start infrastructure services**
   ```bash
   docker-compose up postgres rabbitmq -d
   ```

3. **Configure the backend**
   ```bash
   cd src/FlowerShop.Api
   dotnet restore
   dotnet ef database update
   dotnet run
   ```

4. **Start the frontend**
   ```bash
   cd frontend
   npm install
   npm start
   ```

### Docker Deployment

1. **Build and start all services**
   ```bash
   docker-compose up --build
   ```

2. **Access the application**
   - Frontend: http://localhost:3000
   - API: http://localhost:7001
   - RabbitMQ Management: http://localhost:15672
   - TV Dashboard: http://localhost:3000/tv

## 📱 Progressive Web App

The frontend is built as a PWA with:
- **Offline Support**: Service worker for offline functionality
- **Push Notifications**: Real-time order alerts
- **App-like Experience**: Installable on mobile devices
- **Responsive Design**: Optimized for all screen sizes

## 🔧 Configuration

### Environment Variables

#### Backend (.NET)
```env
ConnectionStrings__DefaultConnection=Host=localhost;Database=flowershop;Username=flowershop;Password=flowershop123
RabbitMQ__HostName=localhost
RabbitMQ__Port=5672
RabbitMQ__UserName=flowershop
RabbitMQ__Password=flowershop123
Jwt__Key=your-super-secret-jwt-key-that-is-at-least-32-characters-long
Jwt__Issuer=FlowerShop
Jwt__Audience=FlowerShop
```

#### Frontend (React)
```env
REACT_APP_API_URL=http://localhost:7001/api
```

### External Service Configuration

#### WhatsApp Business
```env
WhatsApp__AccessToken=your-whatsapp-access-token
WhatsApp__PhoneNumberId=your-phone-number-id
```

#### Facebook Shops
```env
Facebook__AccessToken=your-facebook-access-token
Facebook__ShopId=your-shop-id
```

#### Rappi
```env
Rappi__ApiKey=your-rappi-api-key
Rappi__StoreId=your-store-id
```

## 🧪 Testing

### Backend Tests
```bash
cd tests/FlowerShop.Tests
dotnet test
```

### Frontend Tests
```bash
cd frontend
npm test
```

## 📊 Monitoring & Logging

- **Serilog**: Structured logging with console and file outputs
- **Application Insights**: Azure monitoring (optional)
- **Health Checks**: Built-in health monitoring endpoints
- **Performance Metrics**: Real-time performance tracking

## 🔒 Security Best Practices

- **JWT Token Management**: Secure token storage and rotation
- **Input Validation**: Comprehensive input sanitization
- **HTTPS Enforcement**: TLS 1.2+ with HSTS headers
- **CORS Configuration**: Proper cross-origin resource sharing
- **SQL Injection Prevention**: Parameterized queries
- **XSS Protection**: Content Security Policy headers

## 🚀 Deployment

### Azure Deployment
1. Create Azure App Service
2. Configure PostgreSQL and Redis
3. Set up CI/CD pipeline
4. Deploy with Azure DevOps

### Kubernetes Deployment
1. Create Kubernetes cluster
2. Deploy with Helm charts
3. Configure ingress and load balancing
4. Set up monitoring and logging

## 📈 Scalability

- **Horizontal Scaling**: Stateless API design
- **Database Optimization**: Indexed queries and connection pooling
- **Caching Strategy**: Redis for session and data caching
- **Load Balancing**: Nginx reverse proxy
- **Message Queuing**: RabbitMQ for async processing

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Support

For support and questions:
- Create an issue in the repository
- Check the documentation
- Contact the development team

## 🔄 Changelog

### v1.0.0
- Initial release
- Core order management
- Real-time dashboard
- External integrations
- PWA capabilities