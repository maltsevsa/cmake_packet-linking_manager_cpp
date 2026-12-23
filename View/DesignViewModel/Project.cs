using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;

namespace PacketLinkingManager.View.DesignViewModel
{
    public class Project : INotifyPropertyChanged, ICloneable
    {
        public string Name{ get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
            }
        } = "";
        public string Description{
            get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Description)));
            }
        } = "";
        public string DirectoryPath
        {
            get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DirectoryPath)));
            }
        } = "";
        public string SourcePath
        {
            get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SourcePath)));
            }
        } = "";
        public string HeaderPath
        {
            get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HeaderPath)));
            }
        } = "";
        
        
        public Compiler Compiler {
            get; set 
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HeaderPath)));
            }
        }
        public Platform Platform
        {
            get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HeaderPath)));
            }
        }
        public Bit Bitness
        {
            get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Bitness)));
            }
        } = new (){ Value = Bit.Types._32bit };
        public DateTime CreationTime { get; private set; } = DateTime.Now;
        public DateTime LatestChange
        {
            get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new(nameof(LatestChange)));
            }
        }
        public Project()
        {

        }
        public Project(string name)
        {
            Name = name;
            Description = "TEST DESCRIPTION";
            DirectoryPath = "TESTPATH";
            SourcePath = "TESTPATH";
            HeaderPath = "TESTPATH";
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        public List<Library>? Dependencies { get; set; }
        public List<Library>? Libraries { get; set; }
        public object Clone()
        {
            return MemberwiseClone();
        }
    }
}
