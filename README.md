# CisoLab Rank REST API

ASP.NET Web API 2, .NET Framework 4.7, VB.NET example for these stored procedures:

- `dbo.SP_RANK_INSERT`
- `dbo.SP_RANK_SELECT`

## Endpoints

### Insert score

`POST /api/rank`

```json
{
  "projectKey": 1,
  "playerName": "player01",
  "score": 1000
}
```

Response:

```json
{
  "rankKey": 123
}
```

### Select rank list

`GET /api/rank/123`

Response:

```json
[
  {
    "rankKey": 123,
    "projectKey": 1,
    "playerName": "player01",
    "score": 1000,
    "rank": 1,
    "regDate": "2026-06-29T17:30:00"
  }
]
```

## Setup

1. Install NuGet packages in `packages.config`.
2. Update `DefaultConnection` in `web.config`.
3. Deploy to IIS with an application pool using .NET CLR v4.0 and Integrated pipeline mode.
