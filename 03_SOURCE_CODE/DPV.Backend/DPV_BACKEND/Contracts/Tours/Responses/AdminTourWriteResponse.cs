namespace DPV_BACKEND.Contracts.Tours.Responses;

public sealed record AdminTourWriteResponse(string TourId, string Code, string Name, string Status, string Message);

public sealed record AdminTourDeleteResponse(string TourId, bool Retired, string Status, string Message);
