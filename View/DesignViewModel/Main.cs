using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Linq;
using System.Windows.Markup;
namespace PacketLinkingManager.View.DesignViewModel
{
    public class Main : INotifyPropertyChanged
    {
        public ObservableCollection<Project> ProjectsList { get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new(nameof(ProjectsList)));
            }
        } = new()
        {
            new("TestProject1"), new("TestProject2"), new("TestProject3"), new("TestProject4")
            ,new("Test")
            ,new("Test")
            ,new("Test")
            ,new("Test")
            ,new("Test")
            ,new("Test")
            ,new("Test")
        };
        public static List<Platform> Platforms { get;
        } = [new("Windows"), new("Linux"), new("MacOS")];
        public static List<Compiler> Compilers{ get;
        } = [new("GCC"), new("Clang"), new("Visual Studio")];
        public static List<Bit> Bitnesses { get;
        } = [new() { Value=Bit.Types._32bit}, new() { Value = Bit.Types._64bit }];

        public Project Project { get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new(nameof(Project)));
            }
        } = new() { Name = "Новый проект" };
        public Project? SelectedProject
        {
            get;
            set
            {
                field = value;
                if(field != null)
                Project = (Project)field.Clone();
                PropertyChanged?.Invoke(this,new(nameof(SelectedProject)));
            }
        } = null;
        public Main()
        {
            if (ProjectsList.Count > 0) SelectedProject = ProjectsList.First();
            else SelectedProject = null;
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
