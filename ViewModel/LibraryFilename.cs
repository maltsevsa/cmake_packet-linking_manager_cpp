using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using static PacketLinkingManager.Model.LibraryFilename;

namespace PacketLinkingManager.ViewModel 
{
    public class LibraryFilename : INotifyPropertyChanged
    {
        internal Model.LibraryFilename Model { get; set; } = new();
        public LibraryFilename()
        {

        }
        public LibraryFilename(Model.LibraryFilename model)
        {
            Model = model;
        }
        public int ID { get => Model.ID; }
        public string Name { get=>Model.Name;  set { Model.Name = value; PropertyChanged?.Invoke(this, new(nameof(Name))); } }//имя без расширения
        public string FileExtension { get
            {
                switch(Model.FileExtension)
                {
                    case Extension.a:   return "a";
                    case Extension.dll: return "dll";
                    case Extension.h:   return "h";
                    case Extension.hpp: return "hpp";
                    case Extension.lib: return "lib";
                }
                throw new InvalidCastException();
            }  set
            {
                switch(value)
                {
                    case "a":Model.FileExtension =    Extension.a;    break;
                    case "dll": Model.FileExtension = Extension.dll;  break;
                    case "h":Model.FileExtension=     Extension.h;    break;
                    case "hpp":Model.FileExtension=   Extension.hpp;  break;
                    case "lib": Model.FileExtension=  Extension.lib;  break;
                    default: throw new InvalidCastException();
                }
                PropertyChanged?.Invoke(this, new(nameof(FileExtension)));
            }
        }

        public string PackageDirectory { get => Model.PackageDirectory; set
            {
                Model.PackageDirectory = value;
                PropertyChanged?.Invoke(this, new(nameof(PackageDirectory)));
            }
        }// directory which contains respective file (e. g. /bin, /lib, /include) within package

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
