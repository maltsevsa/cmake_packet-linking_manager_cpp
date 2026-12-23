using System;
using System.Collections.Generic;
using System.Text;

namespace PacketLinkingManager.View.DesignViewModel
{
    public class Library
    {
        public string Name { get;set; }
        public string Description { get; set; }

        public List<Library> Bindings { get; set; }
        public List<Version> Versions { get; set; }
    }
}
