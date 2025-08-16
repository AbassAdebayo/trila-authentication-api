using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models
{
    public class BaseResponse
    {
        public string Message { get; set; }

        public bool Status { get; set; }
    }

    public class BaseResponse<T>
    {
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public T Data { get; set; }
        public List<T> DataList { get; set; }

    }
}
