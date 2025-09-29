using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Application.Interface.Base;
using TransportAccounting.Domain.Entities;

namespace TransportAccounting.Application.Interface.Service
{
    public interface IAccountingEntryService : IBaseService<AccountingEntry>
    {
    }
}
