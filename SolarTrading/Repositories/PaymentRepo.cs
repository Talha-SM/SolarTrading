using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Threading.Tasks;

namespace SolarTrading.Repositories
{
    public class PaymentRepo : IPaymentRepo
    {
        private readonly STSDbContext _context;

        public PaymentRepo(STSDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblPayment>> GetAllPaymentsAsync()
        {
            return await _context.Payment
                .Include(p => p.VendorBillHeader)
                .Include(p => p.Bank)
                .OrderByDescending(p => p.PaymentId)
                .ToListAsync();
        }

        public async Task<PaymentDTO> GetPaymentByIdAsync(int id)
        {
            var payment = await _context.Payment
                .Include(p => p.VendorBillHeader)
                .Include(p => p.Bank)
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null) return null;

            return new PaymentDTO
            {
                PaymentId = payment.PaymentId,
                Journal = payment.Journal,
                BankId = payment.BankId,
                PaymentMethod = payment.PaymentMethod,
                PaymentDate = payment.PaymentDate,
                InvoiceId = payment.InvoiceId,
                Amount = payment.Amount,
                IsActive = (int)payment.IsActive
            };
        }

        public async Task<bool> AddPaymentAsync(PaymentDTO dto)
        {
            try
            {
                var payment = new tblPayment
                {
                    Journal = dto.Journal,
                    BankId = dto.BankId,
                    PaymentMethod = dto.PaymentMethod,
                    PaymentDate = dto.PaymentDate,
                    InvoiceId = dto.InvoiceId,
                    Amount = dto.Amount,
                    IsActive = EStatus1.Paid,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Admin"
                };

                await _context.Payment.AddAsync(payment);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddPaymentAsync Error: {ex.Message}");
                return false;
            }
        }

        public async Task<(bool Success, string Message)> UpdatePaymentAsync(int id, PaymentDTO dto)
        {
            try
            {
                var payment = await _context.Payment.FindAsync(id);

                if (payment == null)
                    return (false, "Payment record not found.");

                if (payment.IsActive == EStatus1.Paid)
                    return (false, "This Payment is already COMPLETE and cannot be edited.");


                payment.Journal = dto.Journal;
                payment.BankId = dto.BankId;
                payment.PaymentMethod = dto.PaymentMethod;
                payment.PaymentDate = dto.PaymentDate;
                payment.InvoiceId = dto.InvoiceId;
                payment.Amount = dto.Amount;
                payment.UpdatedDate = DateTime.Now;
                payment.UpdatedBy = "Admin";

                _context.Payment.Update(payment);
                await _context.SaveChangesAsync();
                return (true, "Updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<bool> ToggleStatusAsync(int id, int isActive)
        {
            try
            {
                var payment = await _context.Payment.FindAsync(id);
                if (payment == null) return false;

                payment.IsActive = (EStatus1)isActive;
                payment.UpdatedDate = DateTime.Now;
                payment.UpdatedBy = "System";

                _context.Payment.Update(payment);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ToggleStatusAsync Error: {ex.Message}");
                return false;
            }
        }
        public async Task<bool> SetStatusAsync(int paymentId, EStatus1 status)
        {
            var pay = await _context.Payment.FindAsync(paymentId);
            if (pay == null) return false;

            pay.IsActive = status;
            pay.UpdatedDate = DateTime.Now;
            pay.UpdatedBy = "System";

            _context.Payment.Update(pay);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
