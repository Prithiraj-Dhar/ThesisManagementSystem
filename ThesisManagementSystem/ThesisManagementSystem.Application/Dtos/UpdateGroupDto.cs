using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThesisManagementSystem.Application.Dtos
{
    public class UpdateGroupDto
    {
        [Required, StringLength(200, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(3000, MinimumLength = 10)]
        public string Abstract { get; set; } = string.Empty;
    }

}
