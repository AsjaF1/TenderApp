using System;
using System.Collections.Generic;
﻿using System.Linq;
﻿using System.Text;
﻿using System.Threading.Tasks;

namespace TenderApp.Models
{
    public class Tender
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required double Budget { get; set; }
        public required DateTime Deadline { get; set; }

        public string Category { get; set; } = "Uncategorized";
        public bool IsActive { get; set; } = true;
    }
}
