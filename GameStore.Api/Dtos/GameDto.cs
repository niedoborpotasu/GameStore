namespace GameStore.Api.Dtos;

// a dto is a container between the client and server since it represents
// a shared agreement about how the data will be transferred and used

public record GameDto (
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);
