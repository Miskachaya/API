using System;
using System.Collections.Generic;

namespace API;

public partial class InstructionStep
{
    public int StepId { get; set; }

    public int StepNumber { get; set; }

    public int InstructionId { get; set; }

    public string Time { get; set; } = null!;

    public int BlockId { get; set; }

    public virtual Instruction? Instruction { get; set; } = null!;

    public virtual ICollection<ParametersChange>? ParametersChanges { get; set; } = new List<ParametersChange>();

    public virtual ICollection<StateChange>? StateChanges { get; set; } = new List<StateChange>();
}
