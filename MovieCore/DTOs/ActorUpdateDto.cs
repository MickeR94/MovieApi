using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieCore.DTOs
{
    public class ActorUpdateDto
    {
        [Required(ErrorMessage = "Skådespelarens namn måste vara med")]
        public string Name { get; set; } = string.Empty;
        [Range(1920, 2026, ErrorMessage = "Välj ett giltigt födelseår")]
        public int BirthYear { get; set; }
    }
}
