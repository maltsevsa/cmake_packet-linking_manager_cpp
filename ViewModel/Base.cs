using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace PacketLinkingManager.ViewModel
{
    public class Base : INotifyPropertyChanged
    {
        protected void InvokeChange(string propertyname)
        {
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(propertyname));
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
