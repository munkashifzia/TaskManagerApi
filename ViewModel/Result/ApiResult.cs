using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel.Sevice;

namespace ViewModel.Result
{ 
    public class ApiResult
{
    public bool Success { get; set; }
    public List<string> Errors { get; set; }
    public EMassageCode Code { get; set; }
    public string Message { get; set; }
}
}
