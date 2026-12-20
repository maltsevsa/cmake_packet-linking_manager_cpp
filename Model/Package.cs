using System;
using System.Collections.Generic;
using System.Text;

namespace PacketLinkingManager.Model
{
    public class Package
    {
        public int ID { get; private set; }
        public string Reference{ get; private set; }//reference to package (e. g. https://www.sfml-dev.org/files/SFML-3.1.0-windows-vc17-32-bit.zip)

        public List<LibraryFilename> Files { get; private set; }//files within package
    }
}
