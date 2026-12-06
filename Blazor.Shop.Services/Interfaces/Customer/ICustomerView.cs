using Blazor.Shop.Model.LogicalEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Services.Interfaces.Customer
{
    public interface ICustomerViewSource
    {
        // Apply the current employee's shop scope before returning any customer data.
        Task<CustomerViewData?> GetAsync(long customerId, CancellationToken cancellationToken);
    }
}
