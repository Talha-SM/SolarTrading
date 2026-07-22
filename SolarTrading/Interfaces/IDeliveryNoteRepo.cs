using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface IDeliveryNoteRepo
    {
        Task<List<tblDeliveryNoteHeader>> GetAllDeliveryNoteAsync();
        Task<DeliveryNoteHeaderDTO> GetDeliveryNoteByIdAsync(int id);
        Task<bool> AddDeliveryNoteAsync(DeliveryNoteHeaderDTO dto);
        Task<(bool Success, string Message)> UpdateDeliveryNoteAsync(int id, DeliveryNoteHeaderDTO dto);
        Task<bool> ToggleStatusAsync(int id, bool isActive);
        Task<bool> SetStatusAsync(int grId, EStatus1 status);
    }
}
