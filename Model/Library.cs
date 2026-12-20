using System;
using System.Collections.Generic;
using System.Text;

namespace PacketLinkingManager.Model
{
    public class Library
    {
        public int ID { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }

        public List<Library> Bindings { get; private set; }
        public List<Model.Version> Versions { get; private set; }

    }
}
