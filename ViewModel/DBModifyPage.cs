using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Controls;
using System.Xml.Linq;

namespace PacketLinkingManager.ViewModel
{
    public class DBModifyPage: INotifyPropertyChanged
    {
        AppDataContext _dbContext ;
        public LibraryFilename? SelectedRow { get; set
            {
                field = value;
                PropertyChanged?.Invoke(this,new(nameof(SelectedRow)));
            } }
        public ObservableCollection<Package> Packages { get; set { field = value; PropertyChanged?.Invoke(this, new(nameof(Packages))); } } 
        public ObservableCollection<LibraryFilename> Filenames{ get; set { field = value; PropertyChanged?.Invoke(this, new(nameof(Filenames))); } }
        public event PropertyChangedEventHandler? PropertyChanged;
        public DBModifyPage(AppDataContext db)
        {
            Packages = new();
            foreach (Model.Package model in db.Packages)
                Packages.Add(new Package(model));
            Filenames = new();
            foreach (Model.LibraryFilename model in db.Filenames)
                Filenames.Add(new LibraryFilename(model));
            _dbContext = db;
        }
        public RelayCommand UpdateDatabaseCommand
        {
            get
            {
                return field ??
                  (field = new RelayCommand(obj =>
                  {
                      foreach (Package package in Packages)
                          if(!_dbContext.Packages.Contains(package.Model))
                          _dbContext.Packages.Add(package.Model);
                      foreach (LibraryFilename file in Filenames)
                          if(!_dbContext.Filenames.Contains(file.Model))
                          _dbContext.Filenames.Add(file.Model);

                      _dbContext.SaveChanges();
                  }));
            }
        }

        public RelayCommand DeleteCommand
        {
            get
            {
                return field ??
                  (field = new RelayCommand(obj =>
                  {
                      if (SelectedRow == null) return;

                      if (Filenames.Contains(SelectedRow))
                      {
                          if (_dbContext.Filenames.Contains(SelectedRow.Model))
                          {
                              _dbContext.Remove(SelectedRow.Model); /*TODO проработать все таблицы*/
                          }
                          Filenames.Remove(SelectedRow);
                      }
                  }));
            }
        }
    }
}
