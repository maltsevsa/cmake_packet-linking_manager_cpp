using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using static PacketLinkingManager.Model.Version;

namespace PacketLinkingManager.ViewModel
{
    public class Version(string number, Compiler compiler, Platform? platform, Bit bit, LinkType type, Library library)
    {
        public string Number { get; set; } = number;//exact version (e. g. 3.1.0) 
        public Compiler Compiler { get; private set; } = compiler;//(e. g. Visual Studio 17)
        public Platform? Platform { get; private set; } = platform;//target OS (e. g. Windows)
        public Bit Bitness { get; private set; } = bit;
        public LinkType Type { get; private set; } = type;
        public Library Library { get; private set; } = library;
        public List<Version>? Dependencies { get; private set; }

    }
}
