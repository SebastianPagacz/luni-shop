using System;

namespace LuniShop.Module.Products.Core.Api.Requests;

public record PatchProductRequest(string? Name, decimal? Price, int? Stock, IList<Guid>? CategoryIds);
