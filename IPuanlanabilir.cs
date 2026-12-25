using System;
using System.Collections.Generic;
using System.Text;
namespace ProjeOOP.StuBuddyLibrary
{
    public interface IPuanlanabilir
    {
        int YardimseverlikPuani { get; }
        void PuanEkle(int puan);
    }
}