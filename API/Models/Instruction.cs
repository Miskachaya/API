using System;
using System.Collections.Generic;

namespace API.Models;

public partial class Instruction
{
    public int InstructionId { get; set; }

    public string Name { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public string? State { get; set; }

    public virtual ICollection<InstructionStep>? InstructionSteps { get; set; } = new List<InstructionStep>();
}
