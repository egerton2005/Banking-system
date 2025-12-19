using Lab5.Domain.ValueObjects;
using SourceKit.Generators.Builder.Annotations;

namespace Lab5.Application.Abstractions.Persistence.Queries;

[GenerateBuilder]
public sealed partial record SessionIdQuery(SessionId[] Ids);