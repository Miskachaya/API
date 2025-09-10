using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace API.Models;

public partial class InstructionStep
{
    public int StepId { get; set; }

    public int StepNumber { get; set; }

    public int InstructionId { get; set; }

    public string Time { get; set; } = null!;

    public string Block { get; set; } = null!;
    //[JsonIgnore]
    public virtual Instruction? Instruction { get; set; } 

    public virtual ICollection<ParametersChange>? ParametersChanges { get; set; } = new List<ParametersChange>();

    public virtual ICollection<StateChange>? StateChanges { get; set; } = new List<StateChange>();
}
