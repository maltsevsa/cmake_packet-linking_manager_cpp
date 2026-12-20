using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace PacketLinkingManager.Model
{
    public class Project
    {
        
        public int ID { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public string DirectoryPath{ get; private set; }
        public string SourcePath{ get; private set; }
        public string HeaderPath{ get; private set; }
        public List<Library>? Dependencies { get; private set; }

    }
}
