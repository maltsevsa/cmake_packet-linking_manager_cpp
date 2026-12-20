using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace PacketLinkingManager.Model
{
    public class LibraryFilename
    {
        public enum Extension : byte
        {
            lib,
            dll,
            a,
            h,
            hpp
        }
        public string Name { get; private set; }//имя без расширения
        public Extension FileExtension { get; private set; }
        public string FullName { get;}
        public string PackageDirectory { get; private set; }// directory which contains respective file (e. g. /bin, /lib, /include) within package
        public int ID { get; private set; }
    }
}
