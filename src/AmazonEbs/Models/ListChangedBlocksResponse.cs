using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEbs.Core.Extensions;
using AmazonEbs.Core.Models;

namespace AmazonEbs.Models;

public record ListChangedBlocksResponse
{
    /// <summary>
    /// An array of objects containing information about the changed blocks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangedBlocks")]
    public IReadOnlyList<ChangedBlock>? ChangedBlocks { get; init; }

    /// <summary>
    /// The time when the BlockToken expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpiryTime")]
    public DateTimeOffset? ExpiryTime { get; init; }

    /// <summary>
    /// The size of the volume in GB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeSize")]
    public int? VolumeSize { get; init; }

    /// <summary>
    /// The size of the blocks in the snapshot, in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockSize")]
    public int? BlockSize { get; init; }

    /// <summary>
    /// The token to use to retrieve the next page of results. This value is null when there are no more results to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListChangedBlocksResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ChangedBlocks.ValueEquals(other.ChangedBlocks)
            && ExpiryTime.ValueEquals(other.ExpiryTime)
            && VolumeSize.ValueEquals(other.VolumeSize)
            && BlockSize.ValueEquals(other.BlockSize)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ChangedBlocks);
        hash.AddValue(ExpiryTime);
        hash.AddValue(VolumeSize);
        hash.AddValue(BlockSize);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
