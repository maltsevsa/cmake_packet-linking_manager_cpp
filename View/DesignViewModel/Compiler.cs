using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PacketLinkingManager.View.DesignViewModel
{
    public class Compiler
    {
        public string Name { get; set; }
        public Compiler(string name)
        {
            Name = name;
        }
        public override string ToString()
        {
            return Name;
        }
    }
}
