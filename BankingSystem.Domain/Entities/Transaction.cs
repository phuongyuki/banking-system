using BankingSystem.Domain.Constants;

namespace BankingSystem.Domain.Entities;

public record Transaction(
    Guid Id,
    decimal Amount,
    TransactionType Type,
    DateTimeOffset Date,
    string Description
);