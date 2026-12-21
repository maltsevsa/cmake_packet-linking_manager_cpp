using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Linq;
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
        public static List<string> Platforms { get;
        } = ["Windows", "Linux", "MacOS"];
        public static List<Bit> Bitnesses { get;
        } = [new() { Value=Bit.Types._32bit}, new() { Value = Bit.Types._64bit }];

        private Project _tempProject = new() { Name = "Новый проект" };
        public Project? SelectedProject
        {
            get
            {
                if (field == null) return _tempProject;
                return field;
            }
            set
            {
                field = value;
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
