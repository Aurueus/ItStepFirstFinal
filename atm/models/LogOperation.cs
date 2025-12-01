using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace atm.models
{
    public class LogOperation
    {
        public OperationType OperationType { get; set; }
        public DateTime Timestamp { get; set; }
        public string Message { get; set; }

        public LogOperation(OperationType operationType, string message)
        {
            OperationType = operationType;
            Timestamp = DateTime.Now;
            Message = message;
        }
    }
}