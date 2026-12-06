using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.Customer;
using Microsoft.EntityFrameworkCore;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Blazor.Shop.Services.Services.Customer
{
    public class CustomerViewSource : ICustomerViewSource
    {
        private readonly IDbContextFactory<EshopContext> _contextFactory;

        public CustomerViewSource(IDbContextFactory<EshopContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        static string? InetNtoa(long? ipAddress)
        {
            if (ipAddress is not long value || value < 0 || value > uint.MaxValue)
                return null;

            Span<byte> bytes = stackalloc byte[4];
            BinaryPrimitives.WriteUInt32BigEndian(bytes, (uint)value);
            return new IPAddress(bytes).ToString();
        }

        public async Task<CustomerViewData?> GetAsync(long customerId, CancellationToken cancellationToken)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var customer = dbContext.EshopCustomers.FirstOrDefault(t => t.IdCustomer == customerId);
            if (customer == null)
            {
                return null;
            }
            CustomerInfo customerData = new CustomerInfo();
            customerData.Data = new Model.LogicalEntities.Customer();
            customerData.Data.CustomerItem = customer;
            customerData.Data.CustomerGroups = new List<CustomerGroup>();
            var lstCustGroups = dbContext.EshopCustomerGroups.Where(t=>t.IdCustomer == customerId).ToList();
            foreach (var group in lstCustGroups) 
            {
                customerData.Data.CustomerGroups.Add(new CustomerGroup() { Group = group });
            }

            customerData.Data.Sessions = new List<CustomerSession>();
            var lstCustSessions = dbContext.EshopCustomerSessions.Where(t => t.IdCustomer == customerId).ToList();

            foreach (var session in lstCustSessions)
            {
                customerData.Data.Sessions.Add(new CustomerSession() { Session = session });
            }

            customerData.Data.Threads = new List<CustomerThread>();
            var lstThreads = dbContext.EshopCustomerThreads.Where(t => t.IdCustomer == customerId).ToList();
            var lstMessages = dbContext.EshopCustomerMessages.Where(t => t.IdCustomerThread != null && lstThreads.Select(s => s.IdCustomerThread).Contains(t.IdCustomerThread.Value)).ToList();
            foreach(var thread  in lstThreads)
            {
                CustomerThread cThread = new CustomerThread();
                cThread.Messages = new List<CustomerMessage>();
                cThread.Thread = thread;
                var threadMessages = lstMessages.Where(t => t.IdCustomerThread == thread.IdCustomerThread).ToList();
                foreach (var msg in threadMessages)
                {
                    cThread.Messages.Add(new CustomerMessage() { Message = msg });
                }
                customerData.Data.Threads.Add(cThread);
            }

            CustomerViewData result = new CustomerViewData() { 
                Customer = customerData, 
                Carts = new List<CustomerCartRow>(), 
                Vouchers = new List<CustomerVoucherRow>(),
                Connections = new List<CustomerConnectionRow>(),
                CountryNames = new Dictionary<long, string>(),
                Emails = new List<CustomerEmailRow>(),
                CurrencyCodes = new Dictionary<long, string>(),
                GroupNames = new Dictionary<long, string>(),
                LanguageId = 1,
                

            };
            var carts = dbContext.EshopCarts.Where(t=>t.IdCustomer == customerId).ToList();
            var cartItems = dbContext.EshopCartProducts.Where(t => carts.Select(s => s.IdCart).Contains(t.IdCart)).ToList();
            var prods = dbContext.EshopProducts.Where(t => cartItems.Select(s => s.IdProduct).Contains(t.IdProduct)).ToList();
            var currencies = dbContext.EshopCurrencies.Where(t => carts.Select(s => s.IdCurrency).Contains(t.IdCurrency)).ToList();
            var carriers = dbContext.EshopCarriers.Where(t => carts.Select(s => s.IdCarrier).Contains(t.IdCarrier)).ToList();
            
            foreach(var cart in carts)
            {
                var curr = currencies.FirstOrDefault(t => t.IdCurrency == cart.IdCurrency);
                var carrier = carriers.FirstOrDefault(t=>t.IdCarrier == cart.IdCarrier);
                var itemsInCart = cartItems.Where(t => t.IdCart == cart.IdCart).ToList();
                foreach(var cItem in itemsInCart)
                {
                    var itemProduct = prods.FirstOrDefault(t => t.IdProduct == cItem.IdProduct);

                    CustomerCartRow item = new CustomerCartRow(cItem.IdCart, cItem.DateAdd, carrier.Name, cItem.Quantity * itemProduct.Price,
                        curr.IsoCode);
                    result.Carts.Append(item);
                }
            }

            var vouchers = dbContext.EshopCartRules.Where(t => t.IdCustomer == customerId).ToList();
            foreach(var voucher in vouchers)
            {
                CustomerVoucherRow item = new CustomerVoucherRow(voucher.Code, voucher.Description);
                result.Vouchers.Append(item);
            }    

            var guests = dbContext.EshopGuests.Where(t=>t.IdCustomer == customerId).ToList();
            var connections = dbContext.EshopConnections.Where(t => guests.Select(s => s.IdGuest).Contains(t.IdGuest)).ToList();
            var connPages = dbContext.EshopConnectionsPages.Where(t => connections.Select(s => s.IdConnections).Contains(t.IdConnections)).ToList();
            foreach(var connection in connections)
            {
                var connPagesForConn = connPages.Where(t => t.IdConnections == connection.IdConnections).ToList();
                var latest = connPagesForConn.OrderByDescending(t => t.TimeEnd).FirstOrDefault(t => t.TimeEnd != null);

                TimeSpan ts = new TimeSpan(0);
                if (latest != null && latest.TimeEnd != null)
                {
                    ts = latest.TimeEnd.Value.Subtract(connection.DateAdd);
                }
                CustomerConnectionRow item = new CustomerConnectionRow(connection.DateAdd, connPagesForConn.Count(),
                    ts, connection.HttpReferer, InetNtoa(connection.IpAddress));
                result.Connections.Append(item);
            }

            return result;
        }
    }
}
