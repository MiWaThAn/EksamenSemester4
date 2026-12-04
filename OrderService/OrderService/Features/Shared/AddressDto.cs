namespace OrderService.Features.Shared
{

    public record AddressDto
    {
        public string StreetNumber { get; init; } = string.Empty;
        public string Street { get; init; } = string.Empty;
        public string City { get; init; } = string.Empty;
        public string ZipCode { get; init; } = string.Empty;
        public string Country { get; init; } = string.Empty;

        public AddressDto Trimmed() => this with
        {
            StreetNumber = StreetNumber?.Trim() ?? string.Empty,
            Street = Street?.Trim() ?? string.Empty,
            City = City?.Trim() ?? string.Empty,
            ZipCode = ZipCode?.Trim() ?? string.Empty,
            Country = Country?.Trim() ?? string.Empty
        };
    }
}