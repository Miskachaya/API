using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace API.Models;

public partial class StateChange
{
    public int ChangeId { get; set; }

    public int StepId { get; set; }

    public int SwitchL { get; set; }

    public int SwitchR { get; set; }
    //[JsonIgnore]
    public virtual InstructionStep? Step { get; set; }
}
