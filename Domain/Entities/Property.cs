using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Property
{
    public Guid Id { get; set; }
    public string Address { get; set; } = string.Empty;

    public PropertyStatus Status { get; set; } = PropertyStatus.Disponivel;

    [Timestamp]
    public byte[]? RowVersion { get; set; } = Array.Empty<byte>();
}