using System;
using System.Collections.Generic;
using System.Text;

namespace GreedFoxShared.ModelsDTO
{
    public class ApiResult
    {
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
