using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sep2026.GameShop.Domain.Shared.PointSystemService;

public sealed class PointSystemServiceException(string? message, PointSystemServiceFailure failure = PointSystemServiceFailure.IsNotEnabled) : Exception(message)
{
    public PointSystemServiceFailure Failure { get; } = failure;
}

public enum PointSystemServiceFailure
{
    InvalidRequest,
    IsNotEnabled,
    ApiError
}



