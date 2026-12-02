# Story-Spoiler API testing

The seven RestSharp/NUnit scenarios cover authentication setup, create/read/edit/delete, missing mandatory fields and nonexistent record IDs. Each test owns and cleans up its data.

Default mode uses a local ASP.NET Core HTTP teaching double on loopback. Its token is not a real JWT. This demonstrates test mechanics, not external service behavior.

For authorized external integration testing, set STORY_MODE=external, STORY_BASE_URL, STORY_USER and STORY_PASSWORD, then run `dotnet test tests/Api/Api.csproj -c Release`. Tests create and delete records: never use a production or shared account. Do not commit credentials. External response schemas or permissions may differ.

| ID | Operation | Expected status |
|---|---|---|
| API-01 | POST create | 201 |
| API-02 | PUT existing | 200 |
| API-03 | GET all | 200 |
| API-04 | DELETE existing | 200 or 204 |
| API-05 | POST missing fields | 400 |
| API-06 | PUT nonexistent | 404 or 400 |
| API-07 | DELETE nonexistent | 400 |
