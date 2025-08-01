using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace API.Models;

public partial class ParametersChange
{
    public int ChangeId { get; set; }

    public int StepId { get; set; }

    public string Parameter { get; set; } = null!;

    public double ParameterValue { get; set; }
    //[JsonIgnore]
    public virtual InstructionStep? Step { get; set; }
}
