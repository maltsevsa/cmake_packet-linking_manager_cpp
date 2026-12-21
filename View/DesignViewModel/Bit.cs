using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Text;

namespace PacketLinkingManager.View.DesignViewModel
{
    public class Bit
    {
        public enum Types : byte
        {
            _32bit,
            _64bit
        }
        public Types Value { get; set; }
        public override string ToString()
        {
            return Value == Types._32bit ? "32bit" : "64bit";
        }
    }
}
