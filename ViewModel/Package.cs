using System;
using System.Collections.Generic;
using System.Text;

namespace PacketLinkingManager.ViewModel
{
    public class Package
    {
        internal Model.Package Model { get; set; } = new();
        public Package()
        {

        }
        public Package(Model.Package model)
        {
            Model = model;
        }
    }
}
