using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Application.Interface.Base;
using TransportAccounting.Application.Interface.Repository;
using TransportAccounting.Application.Interface.Service;
using TransportAccounting.Domain.Entities;
using TransportAccounting.Infrastructure.Implement.Base;

namespace TransportAccounting.Infrastructure.Implement.Service
{
    public class TripService : BaseService<Trip>, ITripService
    {
        private readonly ITripRepository _repository;
        public TripService(ITripRepository repository) : base(repository)
        {
            _repository = repository;

        }
    }
}
