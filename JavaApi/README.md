# JavaApi

Small Spring Boot API backed by MySQL. The application exposes one POST endpoint that loads region data from the `RGON_M` table and returns it in a common response wrapper.

## Quick review

### What is good

- Clear Spring Boot structure: controller, service, repository, entity, DTO.
- Docker-based startup is already prepared with [docker-compose.yml](docker-compose.yml) and [Dockerfile](Dockerfile).
- Database bootstrap is simple and reproducible through [script/init.sql](script/init.sql).
- Query logic is straightforward in [src/main/java/test/palpha/JavaApi/repository/RegionRepository.java](src/main/java/test/palpha/JavaApi/repository/RegionRepository.java).

### Current limitations

- The request field `kindRef` is accepted but not used in [src/main/java/test/palpha/JavaApi/service/impl/RefSelectServiceImpl.java](src/main/java/test/palpha/JavaApi/service/impl/RefSelectServiceImpl.java).
- There is no request validation or custom error handling yet.
- Test coverage is minimal. Only application context loading exists in [src/test/java/test/palpha/JavaApi/JavaApiApplicationTests.java](src/test/java/test/palpha/JavaApi/JavaApiApplicationTests.java).
- The endpoint currently always returns region data and an empty `refSelectHTML` string.

## Tech stack

- Java 21
- Spring Boot 3.5
- Spring Web
- Spring Data JPA
- MySQL 8
- Docker / Docker Compose

## How the app works

The controller in [src/main/java/test/palpha/JavaApi/controller/RefSelectRestController.java](src/main/java/test/palpha/JavaApi/controller/RefSelectRestController.java) exposes:

- `POST /purchase/event_entry/event_info/ajax/ref_select_load`

The service loads active regions from the `RGON_M` table through [src/main/java/test/palpha/JavaApi/repository/RegionRepository.java](src/main/java/test/palpha/JavaApi/repository/RegionRepository.java) and returns them as `rgonInfoDto`.

## Run with Docker

### Prerequisites

- Docker
- Docker Compose

### Start the application

From the project root, run:

```sh
docker compose up --build
```

This starts:

- MySQL on port `3306`
- Spring Boot API on port `8080`

On first startup, MySQL executes [script/init.sql](script/init.sql) and creates the `RGON_M` table with seed data.

### Stop the application

```sh
docker compose down
```

To remove containers, network, and database data created by the compose run, use:

```sh
docker compose down -v
```

## Test the API

After the containers are up, call the endpoint:

```sh
curl -X POST http://localhost:8080/purchase/event_entry/event_info/ajax/ref_select_load \
	-H "Content-Type: application/json" \
	-d '{"kindRef":1}'
```

Or use the helper script:

```sh
bash script/test.sh
```

## Example response

```json
{
	"code": 200,
	"message": "Request successful !",
	"data": {
		"rgonInfoDto": [
			{ "rgonCd": 1, "rgonNm": "北海道" },
			{ "rgonCd": 2, "rgonNm": "東北" }
		],
		"refSelectHTML": ""
	}
}
```

## Runtime configuration

The application reads database settings from environment variables in [src/main/resources/application.properties](src/main/resources/application.properties):

- `SPRING_DATASOURCE_URL`
- `SPRING_DATASOURCE_USERNAME`
- `SPRING_DATASOURCE_PASSWORD`

These are already provided by [docker-compose.yml](docker-compose.yml), so no manual configuration is needed for Docker startup.

## Main files

- [docker-compose.yml](docker-compose.yml) - starts MySQL and the API
- [Dockerfile](Dockerfile) - multi-stage Docker build for the Spring Boot app
- [script/init.sql](script/init.sql) - creates and seeds `RGON_M`
- [script/test.sh](script/test.sh) - simple curl-based API test
- [src/main/java/test/palpha/JavaApi/controller/RefSelectRestController.java](src/main/java/test/palpha/JavaApi/controller/RefSelectRestController.java) - REST endpoint
- [src/main/java/test/palpha/JavaApi/service/impl/RefSelectServiceImpl.java](src/main/java/test/palpha/JavaApi/service/impl/RefSelectServiceImpl.java) - business logic
- [src/main/java/test/palpha/JavaApi/repository/RegionRepository.java](src/main/java/test/palpha/JavaApi/repository/RegionRepository.java) - JPA query

## Notes

- If port `3306` or `8080` is already in use, update the port mapping in [docker-compose.yml](docker-compose.yml).
- This project is currently designed to be run through Docker. Local non-Docker startup will also need database environment variables.
