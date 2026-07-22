using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class CustomerRepo : ICustomerRepo
    {
        private readonly STSDbContext _context;

        public CustomerRepo(STSDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblCustomerMaster>> GetAllCustomerAsync()
        {
            return await _context.CustomerMaster
                .OrderByDescending(x => x.CustomerId)
                .ToListAsync();
        }

        public async Task<CustomerMasterDTO> GetCustomerByIdAsync(int id)
        {
            var customer = await _context.CustomerMaster.FindAsync(id);
            if (customer == null) return null;

            return new CustomerMasterDTO
            {
                CustomerId = customer.CustomerId,
                CustomerCode = customer.CustomerCode,
                CustomerName = customer.CustomerName,
                CNIC = customer.CNIC,
                Phone = customer.Phone,
                Email = customer.Email,
                Address = customer.Address,
                City = customer.City,
                Country = customer.Country,
                Currency = customer.Currency,
                Sales = customer.Sales,
                Invoices = customer.Invoices,
                IsActive = customer.IsActive == EStatus1.Active
            };
        }

        public async Task<bool> AddCustomerAsync(CustomerMasterDTO dto)
        {
            try
            {
                var entity = new tblCustomerMaster
                {
                    CustomerName = dto.CustomerName,
                    CNIC = dto.CNIC,
                    Phone = dto.Phone,
                    Email = dto.Email,
                    Address = dto.Address,
                    City = dto.City,
                    Country = dto.Country,
                    Currency = dto.Currency,
                    Sales =  dto.Sales ,
                    Invoices =  dto.Invoices ,
                    IsActive = dto.IsActive ? EStatus1.Active : EStatus1.Remove,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Admin"
                };

                // First save (to get auto-generated ID)
                await _context.CustomerMaster.AddAsync(entity);
                await _context.SaveChangesAsync();

                // Generate CustomerCode using Series + ID
                entity.CustomerCode = "CU-" + entity.CustomerId.ToString().PadLeft(5, '0');

                _context.CustomerMaster.Update(entity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateCustomerAsync(int id, CustomerMasterDTO dto)
        {
            try
            {
                var customer = await _context.CustomerMaster.FindAsync(id);
                if (customer == null)
                    return false;

                customer.CustomerName = dto.CustomerName;
                customer.CNIC = dto.CNIC;
                customer.Phone = dto.Phone;
                customer.Email = dto.Email;
                customer.Address = dto.Address ?? "";
                customer.City = dto.City;
                customer.Country = dto.Country;
                customer.Currency = dto.Currency;
                customer.Sales = dto.Sales;
                customer.Invoices = dto.Invoices;
                customer.IsActive = dto.IsActive ? EStatus1.Active : EStatus1.Remove;
                customer.UpdatedDate = DateTime.Now;
                customer.UpdatedBy = "System";

                _context.CustomerMaster.Update(customer);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ToggleStatusAsync(int id, bool isActive)
        {
            try
            {
                var customer = await _context.CustomerMaster.FindAsync(id);
                if (customer == null) return false;

                customer.IsActive = isActive ? EStatus1.Active : EStatus1.Remove;
                customer.UpdatedDate = DateTime.Now;
                customer.UpdatedBy = "System";

                _context.CustomerMaster.Update(customer);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var customer = await _context.CustomerMaster.FindAsync(id);

            if (customer == null)
                return false;

            customer.IsActive = SolarTrading.Helpers.EStatus1.Remove;

            _context.CustomerMaster.Update(customer);
            await _context.SaveChangesAsync();

            return true;
        }


    }
}
