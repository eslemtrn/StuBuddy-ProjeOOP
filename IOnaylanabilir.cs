using System;
using System.Collections.Generic;
using System.Text;

namespace ProjeOOP.StuBuddyLibrary
{
    public interface IOnaylanabilir
    {
        string Durum { get; set; }
        void Onayla();
        void Reddet();
    }
}
