using System;
using System.Collections.Generic;

namespace API;

public partial class ParametersChange
{
    public int ChangeId { get; set; }

    public int StepId { get; set; }

    public string Parameter { get; set; } = null!;

    public double ParameterValue { get; set; }

    public virtual InstructionStep? Step { get; set; } = null!;
}
