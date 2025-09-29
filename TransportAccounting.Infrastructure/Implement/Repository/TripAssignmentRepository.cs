using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Application.Interface.Repository;
using TransportAccounting.Domain.Entities;
using TransportAccounting.Infrastructure.Context;
using TransportAccounting.Infrastructure.Implement.Base;

namespace TransportAccounting.Infrastructure.Implement.Repository
{
    public class TripAssignmentRepository : BaseRepository<TripAssignment>, ITripAssignmentRepository
    {
        private readonly TransportDbContext _context;
        public TripAssignmentRepository(TransportDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
