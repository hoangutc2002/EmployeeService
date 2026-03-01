using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Application.DTOs
{
    public class PagedApiResponse<T>
    {
        public bool Success { get; set; } = true;
        public IEnumerable<T> Data { get; set; }
        public GridRequest GridRequest { get; set; }
    }

    public class GridRequest
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }
    }
}
