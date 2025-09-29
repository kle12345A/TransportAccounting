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
    public class PaymentsService : BaseService<Payments>, IPaymentService
    {
        private readonly IPaymentsRepository _repository;
        public PaymentsService(IPaymentsRepository repository) : base(repository)
        {
            _repository = repository;
        }
    }
}
