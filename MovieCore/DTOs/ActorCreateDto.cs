using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieCore.DTOs
{
    public class ActorCreateDto
    {
        [Required(ErrorMessage = "Skådespelarens namn måste vara med")]
        public string Name { get; set; } = string.Empty;
        [Range(1920, 2026, ErrorMessage = "Välj ett giltigt födelseår")] // Would be cool to make this dynamic so that the youngest an actor can be is the current year. Maybe oldest too
        public int BirthYear { get; set; }
    }
}
