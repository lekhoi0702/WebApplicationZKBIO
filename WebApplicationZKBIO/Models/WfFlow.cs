using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class WfFlow
{
    public string Id { get; set; } = null!;

    public string? AppId { get; set; }

    public string? BioTblId { get; set; }

    public string? CompanyId { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? CreaterCode { get; set; }

    public string? CreaterId { get; set; }

    public string? CreaterName { get; set; }

    public int? OpVersion { get; set; }

    public DateTime? UpdateTime { get; set; }

    public string? UpdaterCode { get; set; }

    public string? UpdaterId { get; set; }

    public string? UpdaterName { get; set; }

    public string? AuthDeptId { get; set; }

    public string? FlowName { get; set; }

    public string? FlowNo { get; set; }

    public string? FlowType { get; set; }

    public string? NotifierPerIds { get; set; }

    public short? NotifierType { get; set; }

    public string? AuthPositionId { get; set; }

    public string? AuthPositionName { get; set; }

    public short? ValidFlag { get; set; }

    public virtual ICollection<WfFlowNode> WfFlowNodes { get; set; } = new List<WfFlowNode>();
}
