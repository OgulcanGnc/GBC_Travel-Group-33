# GBC_Travel-Group-33

COMP 2139 Assignment 1.

Browse and search flights and hotels.

## Database setup

The connection string is in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5433;Database=GBC_Travel;Username=postgres;Password=bamya"
}
```

We used port **5433** and the password above. **Please change `Port` and `Password` to match your own PostgreSQL installation** (the PostgreSQL default port is 5432) before running. The database will be created automatically.

## Class diagram / ERD

```mermaid
classDiagram
    class Flight {
        +int Id  PK
        +string Airline
        +string FlightNumber
        +string Origin
        +string Destination
        +DateTime DepartureTime
        +DateTime ArrivalTime
        +int Stops
        +decimal Price
        +int SeatsAvailable
        +string Description
        +string ImageUrl
    }
    class Hotel {
        +int Id  PK
        +string Name
        +string Location
        +string Address
        +int StarRating
        +decimal PricePerNight
        +int RoomsAvailable
        +string Amenities
        +string Description
        +string ImageUrl
        +string GalleryUrls
    }
```

`Flight` and `Hotel` are independent in Assignment 1, and each has its own integer primary key `Id`.
