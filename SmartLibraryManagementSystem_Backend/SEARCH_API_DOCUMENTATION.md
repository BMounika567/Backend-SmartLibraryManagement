# Search API Documentation

## Overview
The Smart Library Management System includes comprehensive search functionality with autocomplete and save search features.

## Available Endpoints

### 1. GET /api/Search/autocomplete
**Description**: Provides autocomplete suggestions for search queries.

**Parameters**:
- `query` (string, required): The search term to get suggestions for
- `limit` (integer, optional): Maximum number of suggestions to return (default: 10)

**Response**:
```json
{
  "success": true,
  "data": [
    {
      "text": "Learning C#",
      "type": "Title",
      "count": 1
    },
    {
      "text": "John Smith",
      "type": "Author",
      "count": 3
    }
  ]
}
```

### 2. POST /api/Search/save-search
**Description**: Saves a user's search criteria for future use.

**Request Body**:
```json
{
  "userId": "33333333-3333-3333-3333-333333333333",
  "searchName": "My Favorite Books",
  "searchCriteria": {
    "query": "programming",
    "categoryIds": ["55555555-5555-5555-5555-555555555555"],
    "availability": "available",
    "minRating": 4,
    "sortBy": "rating",
    "sortOrder": "DESC"
  }
}
```

**Response**:
```json
{
  "success": true,
  "message": "Search saved successfully"
}
```

### 3. GET /api/Search/saved-searches/{userId}
**Description**: Retrieves all saved searches for a specific user.

**Parameters**:
- `userId` (GUID, required): The ID of the user whose saved searches to retrieve

**Response**:
```json
{
  "success": true,
  "data": [
    {
      "id": "12345678-1234-1234-1234-123456789012",
      "searchName": "My Favorite Books",
      "searchCriteria": {
        "query": "programming",
        "categoryIds": ["55555555-5555-5555-5555-555555555555"],
        "availability": "available",
        "minRating": 4,
        "sortBy": "rating",
        "sortOrder": "DESC"
      },
      "createdDate": "2025-01-15T10:30:00Z",
      "resultCount": 25
    }
  ]
}
```

### 4. POST /api/Search/advanced
**Description**: Performs advanced search with multiple criteria.

**Request Body**:
```json
{
  "query": "programming",
  "categoryIds": ["55555555-5555-5555-5555-555555555555"],
  "availability": "available",
  "minRating": 4,
  "maxRating": 5,
  "publishYearFrom": 2020,
  "publishYearTo": 2024,
  "language": "English",
  "publisher": "Tech Books",
  "sortBy": "rating",
  "sortOrder": "DESC",
  "page": 1,
  "pageSize": 20
}
```

### 5. GET /api/Search/popular-searches
**Description**: Returns the most popular search queries.

**Parameters**:
- `limit` (integer, optional): Maximum number of popular searches to return (default: 10)

**Response**:
```json
{
  "success": true,
  "data": [
    {
      "query": "programming",
      "searchCount": 45,
      "lastSearched": "2025-01-15T10:30:00Z"
    }
  ]
}
```

## Additional Features

### Search History Tracking
- All search queries are automatically tracked in the `SearchHistory` table
- Includes query text, result count, and search timestamp
- Used to generate popular search statistics

### Saved Search Management
- Users can save complex search criteria with custom names
- Saved searches are stored as JSON in the database
- Users can retrieve and reuse their saved searches

### Autocomplete Intelligence
- Suggests both book titles and author names
- Results are ranked by relevance and frequency
- Supports partial matching for better user experience

## Database Schema

### SearchHistory Table
- `Id` (GUID): Primary key
- `UserId` (GUID): Foreign key to Users table
- `Query` (string): The search query text
- `ResultCount` (int): Number of results returned
- `SearchDate` (DateTime): When the search was performed
- `TenantId` (GUID): Multi-tenant support

### SavedSearch Table
- `Id` (GUID): Primary key
- `UserId` (GUID): Foreign key to Users table
- `SearchName` (string): User-defined name for the search
- `SearchCriteria` (JSON string): Serialized search parameters
- `ResultCount` (int): Number of results when saved
- `TenantId` (GUID): Multi-tenant support

## Implementation Notes

1. **Multi-tenant Support**: All search operations are scoped to the current tenant
2. **Performance**: Autocomplete queries are optimized with appropriate indexing
3. **Security**: All endpoints respect tenant isolation
4. **Extensibility**: Search criteria can be easily extended with new parameters

## Migration Required

To use the search functionality, run the following migration:
```bash
dotnet ef database update
```

This will create the `SearchHistories` and `SavedSearches` tables in your database.