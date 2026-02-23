using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Application.DTOs
{
    public sealed record CreateZoneRequestDto(
        string Name,
        int Capacity,
        decimal PriceAmount,
        string PriceCurrency
    );
}
