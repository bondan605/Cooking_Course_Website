namespace MyApp.WebAPI.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }

        public object? Errors { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // Response Success dengan data
        public static ApiResponse<T> SuccessResult(T data, string message = "Request successful")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        // Response Error
        public static ApiResponse<T> ErrorResult(string message, object? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Errors = errors
            };
        }

    }

    public class PagedResponse<T> : ApiResponse<T>
    {
        public int PageNumber { get; set; }

        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }

        public bool HasNextPage { get; set; }

        /// <summary>
        /// Whether there is a previous page
        /// </summary>
        public bool HasPreviousPage { get; set; }

        public static PagedResponse<IEnumerable<TData>> Create<TData>(
            IEnumerable<TData> data,
            int pageNumber,
            int pageSize,
            int totalRecords)
        {
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            return new PagedResponse<IEnumerable<TData>>
            {
                Success = true,
                Data = data,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                HasNextPage = pageNumber < totalPages,
                HasPreviousPage = pageNumber > 1
            };
        }
    }


    public class PaginationParameters
    {
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// Page size
        /// </summary>
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// Default constructor
        /// </summary>
        public PaginationParameters()
        {
            PageNumber = 1;
            PageSize = 10;
        }

        /// <summary>
        /// Constructor with parameters
        /// </summary>
        public PaginationParameters(int pageNumber, int pageSize)
        {
            PageNumber = pageNumber < 1 ? 1 : pageNumber;
            PageSize = pageSize > 50 ? 50 : pageSize; // Limit max page size
        }
    }


    public class CourseQueryParameters : PaginationParameters
    {
        public string? Search { get; set; }
        public string? CourseName { get; set; }

        public int? CategoryId { get; set; }
        public int? Id { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public string SortBy { get; set; } = "name";

        public string SortDirection { get; set; } = "asc";
    }
        public class CategoryQueryParameters
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Search { get; set; } = string.Empty;
        public string SortBy { get; set; } = "CategoryName";
        public string SortDirection { get; set; } = "asc";
    }


    public class UserQueryParameters : PaginationParameters
    {
        public string? Search { get; set; }
        public string SortBy { get; set; } = "name";
        public string SortDirection { get; set; } = "desc";
        public bool? IsActivated { get; set; }

    }
    public class PaymentMethodQueryParameters : PaginationParameters
    {
        public string? Search { get; set; }
        public string SortBy { get; set; } = "name";
        public string SortDirection { get; set; } = "desc";
        public bool? IsActivated { get; set; }

    }
}
