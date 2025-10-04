using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class WfFlowNode
{
    public string Id { get; set; } = null!;

    public string? ExprConditionValue { get; set; }

    public string? Expression { get; set; }

    public string? NodeName { get; set; }

    public string? NodeType { get; set; }

    public string? NotifierPerIds { get; set; }

    public short? NotifierType { get; set; }

    public string? PersPersonId { get; set; }

    public string? PersPositionId { get; set; }

    public string? SortNo { get; set; }

    public string? FlowId { get; set; }

    public virtual WfFlow? Flow { get; set; }
}
