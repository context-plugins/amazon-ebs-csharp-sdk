using System;
using System.Text.Json.Serialization;
using AmazonEbs.Core.Enum;

namespace AmazonEbs.Models.Enums;

/// <summary>
/// The reason for the exception.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonSnapshotnotfound>))]
public sealed class ReasonSnapshotnotfound : OpenStringEnum<ReasonSnapshotnotfound>
{
    private ReasonSnapshotnotfound(string value) : base(value)
    {
    }

    public static readonly ReasonSnapshotnotfound SnapshotNotFound = new("SNAPSHOT_NOT_FOUND");

    public static readonly ReasonSnapshotnotfound GrantNotFound = new("GRANT_NOT_FOUND");

    public static readonly ReasonSnapshotnotfound DependencyResourceNotFound = new("DEPENDENCY_RESOURCE_NOT_FOUND");

    public static readonly ReasonSnapshotnotfound ImageNotFound = new("IMAGE_NOT_FOUND");

    public TResult Match<TResult>(Func<TResult> onSnapshotNotFound,
        Func<TResult> onGrantNotFound,
        Func<TResult> onDependencyResourceNotFound,
        Func<TResult> onImageNotFound,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SnapshotNotFound => onSnapshotNotFound(),
            _ when this == GrantNotFound => onGrantNotFound(),
            _ when this == DependencyResourceNotFound => onDependencyResourceNotFound(),
            _ when this == ImageNotFound => onImageNotFound(),
            _ => otherwise(Value)
        };

    public void Match(Action onSnapshotNotFound,
        Action onGrantNotFound,
        Action onDependencyResourceNotFound,
        Action onImageNotFound,
        Action<string> otherwise)
    {
        if (this == SnapshotNotFound) onSnapshotNotFound();
        else if (this == GrantNotFound) onGrantNotFound();
        else if (this == DependencyResourceNotFound) onDependencyResourceNotFound();
        else if (this == ImageNotFound) onImageNotFound();
        else otherwise(Value);
    }
}
