namespace HIS.Infrastructure.Common.Persistence;

/// <summary>A DbContext owned by one module. The host migrates each of them at startup.</summary>
public sealed record ModuleDbContext(Type ContextType);
