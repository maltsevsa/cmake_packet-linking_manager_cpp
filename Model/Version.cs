using System;
using System.Collections.Generic;
using System.Text;

namespace PacketLinkingManager.Model
{
    public class Version
    {
        public enum Bit : byte
        {
            _32bit,
            _64bit
        }
        public enum LinkType : byte
        {
            Dynamic,
            Static
        }
        public int ID { get; private set; }
        public Package Package{ get; private set; }
        public string Number { get; private set; }//exact version (e. g. 3.1.0) 
        public Compiler Compiler { get; private set; }//(e. g. Visual Studio 17)
        public Platform? Platform { get; private set; }//target OS (e. g. Windows)
        public Bit Bitness { get; private set; }
        public LinkType Type { get; private set; }
        public Library Library { get; private set; }
        public List<Version> Dependencies { get; private set; }
        public List<LibraryFilename> Files { get; private set; }//files used within version (all by default)
    }
}
