using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Linq;
using System.Windows.Markup;
namespace PacketLinkingManager.ViewModel
{
    public class Main : INotifyPropertyChanged
    {
        AppDataContext _dbContext;
        public static List<Platform> Platforms
        {
            get;
        } = [new("Windows"), new("Linux"), new("MacOS")];
        public static List<Compiler> Compilers
        {
            get;
        } = [new("GCC"), new("Clang"), new("Visual Studio")];



        public static List<Bit> Bitnesses
        {
            get;
        } = [new() { Value = Bit.Types._32bit }, new() { Value = Bit.Types._64bit }];
        public static List<Library>? Libraries { get; set; } = [new() { Name = "TESTLIB", Description = "TEST"}];
        public static List<Version> Versions
        {
            get; set;
        } = [new("1.9", Compilers[0], null, Bitnesses[0], Model.Version.LinkType.Static, Libraries[0])];

        public ObservableCollection<Project> ProjectsList { get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new(nameof(ProjectsList)));
            }
        } = new()
        {
            new("TestProject1"){Dependencies = [Versions[0]]}, new("TestProject2"), new("TestProject3"), new("TestProject4")
            ,new("Test")
            ,new("Test")
            ,new("Test")
            ,new("Test")
            ,new("Test")
            ,new("Test")
            ,new("Test")
        };
        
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
        public Main(AppDataContext db)
        {
            _dbContext = db;
            if (ProjectsList.Count > 0) SelectedProject = ProjectsList.First();
            else SelectedProject = null;
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
