using System;
using System.Collections.Generic;
using System.Text;

namespace PacketLinkingManager.View.DesignViewModel
{
    public class Platform
    {
        public string Name { get; set; }
        public Platform(string name)
        {
            Name = name;
        }
        public override string ToString()
        {
            return Name;
        }
    }
}
