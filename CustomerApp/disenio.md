# Diseño de Clases - CustomerApp

This is the class diagram. For details see [mermaid.md](mermaid.md).

```mermaid
classDiagram
    class Customer {
        +Name: string
        +Email: string
        +MobileNumber: string
        +Address: string
        +Password: string
        +Create(name, email, mobileNumber, address, password)$ Customer
    }
    class Validator {
        +ValidateCustomer(customer: Customer) bool
    }
    class DataAccessLayer {
        +Customers: List~Customer~
        +SaveCustomer(customer: Customer) bool
    }
    class EmailService {
        +SendRegistrationEmail(customer: Customer) bool
    }
    class CustomerRegistration {
        +RegisterCustomer(customer: Customer) bool
    }

    CustomerRegistration ..> Customer : uses
    CustomerRegistration ..> Validator : uses
    CustomerRegistration ..> DataAccessLayer : uses
    CustomerRegistration ..> EmailService : uses
```
