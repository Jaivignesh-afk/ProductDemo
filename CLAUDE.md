# CLAUDE.md - ProductDemo

## Project Structure
- src/Api/ - Endpoints, middleware, DI configuration
- src/Application/ - Commands, queries, handlers, validators
- src/Domain/ - Entities, value objects, enums, domain events
- src/Infrastructure/ - EF Core, external services, repositories
- 	ests/UnitTests/ - Domain and application layer tests
- 	ests/IntegrationTests/ - API and database tests

## Git Workflow
- Branch naming: eature/, ugfix/, hotfix/
- Commit format: 	ype: description (feat, fix, refactor, test, docs)
- Always create a branch before changes
- Run tests before committing

@.claude/rules/architecture.md
@.claude/rules/conventions.md
@.claude/rules/testing.md
