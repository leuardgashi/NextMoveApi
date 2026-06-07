# Quick Reference Guide - New Features

## 1. DTO VALIDATION

### How to Add Validation to New DTOs:

```csharp
using System.ComponentModel.DataAnnotations;

public class YourDto
{
    [Required(ErrorMessage = "Field is required")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Must be 3-100 chars")]
    public string Field { get; set; } = null!;

    [Url(ErrorMessage = "Invalid URL")]
    public string? OptionalUrl { get; set; }

    [Range(1, 100, ErrorMessage = "Must be between 1 and 100")]
    public int Number { get; set; }
}
```

### Controllers Automatically Handle Validation:

```csharp
[HttpPost]
public async Task<IActionResult> YourAction(YourDto dto)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);
    
    // Your logic here
}
```

---

## 2. SERVICE RESULT PATTERN

### In Services - Return Success:

```csharp
public async Task<ServiceResult<YourDto>> GetSomething(int id)
{
    var data = await _context.YourEntity.FindAsync(id);
    
    if (data == null)
        return ServiceResult<YourDto>.Fail(
            ErrorCodes.NotFound,
            "Item not found");
    
    var dto = MapToDto(data);
    return ServiceResult<YourDto>.Ok(dto);
}
```

### In Services - Return Success (Non-Generic):

```csharp
public async Task<ServiceResult> DeleteSomething(int id)
{
    var item = await _context.Items.FindAsync(id);
    
    if (item == null)
        return ServiceResult.Fail(
            ErrorCodes.NotFound,
            "Item not found");
    
    _context.Items.Remove(item);
    await _context.SaveChangesAsync();
    
    return ServiceResult.Ok();
}
```

### In Controllers - Handle ServiceResult:

```csharp
[HttpGet("{id}")]
public async Task<IActionResult> Get(int id)
{
    var result = await _service.GetSomething(id);
    
    if (!result.Success)
        return NotFoundResponse(result.ErrorCode!, result.ErrorMessage!);
    
    return OkResponse(result.Data);
}

[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
    var result = await _service.DeleteSomething(id);
    
    if (!result.Success)
        return NotFoundResponse(result.ErrorCode!, result.ErrorMessage!);
    
    return OkResponse(new { message = "Deleted successfully" });
}
```

---

## 3. PAGINATION

### Define Interface Method:

```csharp
Task<ServiceResult<PagedResult<YourDto>>> GetPaginatedItems(
    int userId, 
    PaginationParams pagination);
```

### Implement in Service:

```csharp
public async Task<ServiceResult<PagedResult<YourDto>>> GetPaginatedItems(
    int userId, 
    PaginationParams pagination)
{
    var query = _context.Items
        .AsNoTracking()
        .Where(x => x.UserId == userId)
        .OrderByDescending(x => x.CreatedAt);

    var totalCount = await query.CountAsync();

    var items = await query
        .Skip((pagination.Page - 1) * pagination.PageSize)
        .Take(pagination.PageSize)
        .Select(x => new YourDto 
        { 
            // Map properties
        })
        .ToListAsync();

    var pagedResult = new PagedResult<YourDto>
    {
        Items = items,
        Page = pagination.Page,
        PageSize = pagination.PageSize,
        TotalCount = totalCount
    };

    return ServiceResult<PagedResult<YourDto>>.Ok(pagedResult);
}
```

### Use in Controller:

```csharp
[HttpGet]
public async Task<IActionResult> GetItems(
    [FromQuery] int page = 1, 
    [FromQuery] int pageSize = 20)
{
    var pagination = new PaginationParams { Page = page, PageSize = pageSize };
    var result = await _service.GetPaginatedItems(User.GetUserId(), pagination);
    
    return OkResponse(result.Data);
}
```

### API Response Example:

```json
{
  "success": true,
  "data": {
    "items": [ /* array of items */ ],
    "page": 1,
    "pageSize": 20,
    "totalCount": 145,
    "totalPages": 8,
    "hasPrevious": false,
    "hasNext": true
  },
  "errors": null
}
```

---

## 4. ERROR CODES

### Add New Error Codes:

Edit `NextMoveApi/Models/ErrorCodes.cs`:

```csharp
public static class ErrorCodes
{
    // Existing codes...
    public const string YourNewErrorCode = "YOUR_NEW_ERROR_CODE";
}
```

### Use in Services:

```csharp
if (someCondition)
    return ServiceResult<T>.Fail(
        ErrorCodes.YourNewErrorCode,
        "Descriptive error message");
```

---

## 5. EXCEPTION MIDDLEWARE

### No Action Required

The middleware is already registered and will catch all unhandled exceptions automatically.

### Custom Exception Handling (Optional):

If you want to handle specific exception types differently, modify `ExceptionMiddleware.cs`:

```csharp
private static Task HandleExceptionAsync(HttpContext context, Exception exception)
{
    context.Response.ContentType = "application/json";
    
    var (statusCode, errorCode, message) = exception switch
    {
        UnauthorizedAccessException => (401, ErrorCodes.Unauthorized, "Access denied"),
        ArgumentException => (400, ErrorCodes.InvalidArgument, exception.Message),
        _ => (500, ErrorCodes.InternalServerError, "An unexpected error occurred")
    };
    
    context.Response.StatusCode = statusCode;
    
    var response = ApiResponse<object>.Fail(errorCode, message);
    var json = JsonSerializer.Serialize(response, options);
    
    return context.Response.WriteAsync(json);
}
```

---

## COMMON PATTERNS

### Pattern 1: Create Resource

```csharp
[HttpPost]
public async Task<IActionResult> Create(CreateDto dto)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    var result = await _service.Create(dto, User.GetUserId());

    if (!result.Success)
        return BadRequestResponse(result.ErrorCode!, result.ErrorMessage!);

    return CreatedResponse(nameof(GetById), 
        new { id = result.Data!.Id }, 
        result.Data);
}
```

### Pattern 2: Get Single Resource

```csharp
[HttpGet("{id}")]
public async Task<IActionResult> GetById(int id)
{
    var result = await _service.GetById(id, User.GetUserId());

    if (!result.Success)
        return NotFoundResponse(result.ErrorCode!, result.ErrorMessage!);

    return OkResponse(result.Data);
}
```

### Pattern 3: Get Paginated List

```csharp
[HttpGet]
public async Task<IActionResult> GetList(
    [FromQuery] int page = 1, 
    [FromQuery] int pageSize = 20)
{
    var pagination = new PaginationParams { Page = page, PageSize = pageSize };
    var result = await _service.GetList(User.GetUserId(), pagination);

    return OkResponse(result.Data);
}
```

### Pattern 4: Update Resource

```csharp
[HttpPut("{id}")]
public async Task<IActionResult> Update(int id, UpdateDto dto)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    var result = await _service.Update(id, dto, User.GetUserId());

    if (!result.Success)
    {
        if (result.ErrorCode == ErrorCodes.NotFound)
            return NotFoundResponse(result.ErrorCode, result.ErrorMessage!);
        
        return BadRequestResponse(result.ErrorCode!, result.ErrorMessage!);
    }

    return OkResponse(result.Data);
}
```

### Pattern 5: Delete Resource

```csharp
[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
    var result = await _service.Delete(id, User.GetUserId());

    if (!result.Success)
        return NotFoundResponse(result.ErrorCode!, result.ErrorMessage!);

    return OkResponse(new { message = "Deleted successfully" });
}
```

---

## TESTING WITH CURL

### Test Validation:

```bash
# Missing required field
curl -X POST https://localhost:5001/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"test"}'

# Expected: 400 with validation errors
```

### Test Pagination:

```bash
# Default pagination
curl -X GET https://localhost:5001/api/v1/urls \
  -H "Authorization: Bearer YOUR_TOKEN"

# Custom pagination
curl -X GET "https://localhost:5001/api/v1/urls?page=2&pageSize=10" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### Test Error Codes:

```bash
# Not found
curl -X GET https://localhost:5001/api/v1/urls/invalid \
  -H "Authorization: Bearer YOUR_TOKEN"

# Expected: 404 with URL_NOT_FOUND error code
```

---

## SWAGGER/OPENAPI

All new query parameters (page, pageSize) are automatically documented in Swagger UI.

Access Swagger at: `https://localhost:5001/swagger`

---

## TIPS

1. **Always check ModelState first** in controller actions that accept DTOs
2. **Use ServiceResult.Fail** with specific error codes for better client-side error handling
3. **Keep pagination parameters optional** with sensible defaults
4. **Let the exception middleware handle unexpected errors** - don't catch generic exceptions in controllers
5. **Add new error codes to ErrorCodes class** before using them
6. **Use AsNoTracking()** for read-only queries with pagination
7. **Order your results** before applying pagination (Skip/Take)

---

## MIGRATION FROM OLD PATTERN

### Old (null return):
```csharp
var item = await _service.GetItem(id);
if (item == null)
    return NotFoundResponse(ErrorCodes.NotFound, "Not found");
return OkResponse(item);
```

### New (ServiceResult):
```csharp
var result = await _service.GetItem(id);
if (!result.Success)
    return NotFoundResponse(result.ErrorCode!, result.ErrorMessage!);
return OkResponse(result.Data);
```

---

## QUESTIONS?

Refer to existing implementations:
- `UrlService.cs` - Full ServiceResult + Pagination example
- `UrlsController.cs` - Controller patterns with validation
- `AnalyticsService.cs` - Pagination example
- `AuthService.cs` - Simple ServiceResult example
