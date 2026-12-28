using HomeService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeService.Application.Interfaces
{
    public interface IAdminRepository
    {
        Task<Admin?> GetActiveAdminByMemberIdAsync(string memberId);
    }
}
