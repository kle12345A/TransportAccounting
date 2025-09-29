using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Application.Interface.Repository;
using TransportAccounting.Application.Interface.Service;
using TransportAccounting.Domain.Entities;
using TransportAccounting.Infrastructure.Implement.Base;

namespace TransportAccounting.Infrastructure.Implement.Service
{
    public class AuditLogService : BaseService<AuditLog>, IAuditLogService
    {
        private readonly IAuditLogRepository _repository;
        public AuditLogService(IAuditLogRepository repository) : base(repository)
        {
            _repository = repository;
        }
    }
}
