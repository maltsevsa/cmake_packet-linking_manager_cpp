using System;
using System.Collections.Generic;
using System.Text;
using static PacketLinkingManager.Model.Version;

namespace PacketLinkingManager.View.DesignViewModel
{
    public class Version
    {
        public string Number { get; set; }//exact version (e. g. 3.1.0) 
        public string Compiler { get; private set; }//(e. g. Visual Studio 17)
        public string Platform { get; private set; }//target OS (e. g. Windows)
        public Bit Bitness { get; private set; }
        public LinkType Type { get; private set; }

        public List<Version> Dependencies { get; private set; }
    }
}
