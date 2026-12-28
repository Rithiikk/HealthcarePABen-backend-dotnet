using System;
using System.Collections.Generic;
using System.Text;
using HomeService.Application.DTOs;

namespace HomeService.Application.Interfaces
{
    public interface IPABenHomeService
    {
        Task<HomeSummaryDto?> GetHomeSummaryAsync(string memberId);
    }
}
