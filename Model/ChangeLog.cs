using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PacketLinkingManager.Model
{
    public class ChangeLog
    {
        public int ID { get; private set; }
        public DateTime ChangeTime { get; private set; } = DateTime.Now;
        public Project Project { get; private set; } 
    }
}
