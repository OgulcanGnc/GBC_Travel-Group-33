# GBC_Travel-Group-33

COMP 2139 Assignment 2.

Search and book flights, hotels and car rentals. Admins manage the listings. A member can book flights and hotels and also rent a car.

## Admin login (seeded on startup)

| Email | Password |
| --- | --- |
| `admin@gbctravel.ca` | `Admin123!` |

New accounts created with **Register** are given the **Traveller** role.

## Database setup

The connection string is in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5433;Database=GBC_Travel;Username=postgres;Password=bamya"
}
```

We used port **5433** and the password above. **Please change `Port` and `Password` to match your own PostgreSQL installation** (the PostgreSQL default port is 5432) before running.

### Design decision: deleting a listing that has bookings

If an Admin tries to delete a flight, hotel or car rental which already has bookings,
the delete is **blocked** and a message is displayed  ("can't be deleted because
travellers have already booked it").

We chose this instead of cascade delete so that travellers' booking history is never
lost. The foreign keys from `Bookings` to `Flights`, `Hotels` and `CarRentals` use
`DeleteBehavior.Restrict`, and the controllers also check `Bookings.AnyAsync(...)`
before deleting.

## Class diagram / ERD

```mermaid
erDiagram
    AspNetUsers ||--o{ Booking : "makes"
    AspNetUsers }o--o{ AspNetRoles : "AspNetUserRoles"
    Flight   |o--o{ Booking : "FlightId"
    Hotel    |o--o{ Booking : "HotelId"
    CarRental |o--o{ Booking : "CarRentalId"

    Booking {
        int Id PK
        string UserId FK
        string ServiceType "Flight | Hotel | CarRental"
        int FlightId FK "nullable"
        int HotelId FK "nullable"
        int CarRentalId FK "nullable"
        int Quantity "passengers / rooms / cars"
        datetime StartDate "nullable"
        int Duration "nights or days, nullable"
        decimal TotalPrice
        datetime BookedOn
    }
    Flight {
        int Id PK
        string Airline
        string FlightNumber
        string Origin
        string Destination
        datetime DepartureTime
        datetime ArrivalTime
        int Stops
        decimal Price
        int SeatsAvailable
        string Description
        string ImageUrl
    }
    Hotel {
        int Id PK
        string Name
        string Location
        string Address
        int StarRating
        decimal PricePerNight
        int RoomsAvailable
        string Amenities
        string Description
        string ImageUrl
        string GalleryUrls
    }
    CarRental {
        int Id PK
        string Company
        string Model
        string CarType
        string PickupLocation
        decimal PricePerDay
        int CarsAvailable
        string Description
        string ImageUrl
    }
```

Each booking belongs to one user and to exactly one listing (the other two listing ids are null). `Quantity` is passengers, rooms or cars; `Duration` is nights (hotel) or days (car rental) and is empty for flights.
