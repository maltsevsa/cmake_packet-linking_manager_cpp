using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace PacketLinkingManager.ViewModel
{
    public class Main : Base
    {
        AppDataContext _dataContext;
        public Main()
        {
            _dataContext = new();
            _dataContext.Database.EnsureCreated();
        }
    }
}
