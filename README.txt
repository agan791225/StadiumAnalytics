Features
.NET 8 Minimal API
Event-driven architecture using Channel<T>
Background simulation of gate traffic
EF Core with SQLite for persistence
Aggregated analytics endpoint with filtering
Swagger UI for easy testing
----------------------------------------------------
Tech Stack
Component    Technology
Framework		.NET 8
Database		SQLite (via EF Core)
Event Simulation		BackgroundService + Channel
API Docs		Swagger (Swashbuckle)
----------------------------------------------------
API Usage
GET /api/analytics
Returns aggregated people counts grouped by gate and type.

Query Parameters (optional):
Parameter  |  Description
gate | Filter by gate name (e.g. Gate A) 
type | enter or leave
startTime |  ISO timestamp (UTC) 
endTime |  ISO timestamp (UTC) 
----------------------------------------------------
Example Response:
[
  {
    "gate": "Gate A",
    "type": "enter",
    "numberOfPeople": 120
  },
  {
    "gate": "Gate B",
    "type": "leave",
    "numberOfPeople": 85
  }
]
----------------------------------------------------
Testing
You can test the API using:
- Swagger UI
- Postman or curl
- Unit tests (optional extension)
----------------------------------------------------
Project Structure
StadiumAnalytics/
├── Models/                 # SensorEvent model
├── Data/                   # EF Core DbContext
├── Services/               # Event simulator and consumer
├── Program.cs              # Minimal API setup
├── appsettings.json
----------------------------------------------------
Time Spent
Estimated: 3–4 hours
- Architecture & setup: 1h
- Event simulation & persistence: 1h
- API & filtering logic: 1h
- Testing & polish: 1h
----------------------------------------------------
Potential Improvements
- Add authentication & role-based access
- Replace in-memory channel with message broker (e.g., RabbitMQ)
- Add unit/integration tests
- Add health checks and metrics
- Dockerize for deployment



