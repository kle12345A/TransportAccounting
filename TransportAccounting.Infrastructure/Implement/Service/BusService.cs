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
    public class BusService : BaseService<Bus>, IBusService
    {
        private readonly IBusRepository _repository;
        public BusService(IBusRepository repository) : base(repository)
        {
            _repository = repository;
        }
    }
}
