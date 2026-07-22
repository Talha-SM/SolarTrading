using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class OutgoingPaymentRepo : IOutgoingPaymentRepo
    {
        private readonly STSDbContext _context;

        public OutgoingPaymentRepo(STSDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblOutgoingPayment>> GetAllPaymentsAsync()
        {
            return await _context.OutgoingPayment
                .Include(p => p.InvoiceHeader)
                .Include(p => p.Bank)
                .OrderByDescending(p => p.PaymentId)
                .ToListAsync();
        }

        public async Task<OutgoingPaymentDTO> GetPaymentByIdAsync(int id)
        {
            var payment = await _context.OutgoingPayment
                .Include(p => p.InvoiceHeader)
                .Include(p => p.Bank)
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null) return null;

            return new OutgoingPaymentDTO
            {
                PaymentId = payment.PaymentId,
                Journal = payment.Journal,
                BankId = payment.BankId,
                PaymentMethod = payment.PaymentMethod,
                PaymentDate = payment.PaymentDate,
                InvId = payment.InvId,
                Amount = payment.Amount,
                IsActive = (int)payment.IsActive
            };
        }

        public async Task<bool> AddPaymentAsync(OutgoingPaymentDTO dto)
        {
            try
            {
                var payment = new tblOutgoingPayment
                {
                    Journal = dto.Journal,
                    BankId = dto.BankId,
                    PaymentMethod = dto.PaymentMethod,
                    PaymentDate = dto.PaymentDate,
                    InvId = dto.InvId,
                    Amount = dto.Amount,
                    IsActive = EStatus1.Paid,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Admin"
                };

                await _context.OutgoingPayment.AddAsync(payment);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddOutgoingPaymentAsync Error: {ex.Message}");
                return false;
            }
        }

        public async Task<(bool Success, string Message)> UpdatePaymentAsync(int id, OutgoingPaymentDTO dto)
        {
            try
            {
                var payment = await _context.OutgoingPayment.FindAsync(id);

                if (payment == null)
                    return (false, "OutgoingPayment record not found.");

                if (payment.IsActive == EStatus1.Paid)
                    return (false, "This OutgoingPayment is already COMPLETE and cannot be edited.");


                payment.Journal = dto.Journal;
                payment.BankId = dto.BankId;
                payment.PaymentMethod = dto.PaymentMethod;
                payment.PaymentDate = dto.PaymentDate;
                payment.InvId = dto.InvId;
                payment.Amount = dto.Amount;
                //payment.IsActive = (EStatus1)dto.IsActive;
                payment.UpdatedDate = DateTime.Now;
                payment.UpdatedBy = "Admin";

                _context.OutgoingPayment.Update(payment);
                await _context.SaveChangesAsync();
                return (true, "Updated successfully.");
            }
            catch (Exception ex)
            {
                //System.Diagnostics.Debug.WriteLine($"UpdatePaymentAsync Error: {ex.Message}");
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<bool> ToggleStatusAsync(int id, int isActive)
        {
            try
            {
                var payment = await _context.OutgoingPayment.FindAsync(id);
                if (payment == null) return false;

                payment.IsActive = (EStatus1)isActive;
                payment.UpdatedDate = DateTime.Now;
                payment.UpdatedBy = "System";

                _context.OutgoingPayment.Update(payment);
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
            var pay = await _context.OutgoingPayment.FindAsync(paymentId);
            if (pay == null) return false;

            pay.IsActive = status;
            pay.UpdatedDate = DateTime.Now;
            pay.UpdatedBy = "System";

            _context.OutgoingPayment.Update(pay);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
