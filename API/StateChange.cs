using System;
using System.Collections.Generic;

namespace API;

public partial class StateChange
{
    public int ChangeId { get; set; }

    public int StepId { get; set; }

    public int SwitchL { get; set; }

    public int SwitchR { get; set; }

    public virtual InstructionStep Step { get; set; } = null!;
}
