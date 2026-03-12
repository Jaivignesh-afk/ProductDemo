## Code Conventions

### Naming
- Commands: Create[Entity]Command, Update[Entity]Command
- Queries: Get[Entity]Query, List[Entities]Query
- Handlers: [Command/Query]Handler
- DTOs: [Entity]Dto, Create[Entity]Request

### Patterns We Use
- Primary constructors for DI
- Records for DTOs and commands
- Result<T> pattern for error handling (no exceptions for flow control)
- File-scoped namespaces
- Always pass CancellationToken to async methods

### Patterns We DON'T Use (Never Suggest)
- Repository pattern (use EF Core directly)
- AutoMapper (write explicit mappings)
- Exceptions for business logic errors
- Stored procedures
