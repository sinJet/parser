using parserCbRf.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace parserCbRf.Services
{
    public interface ILoggerService
    {
        Task LogErrorAsync(string error);
    }
}