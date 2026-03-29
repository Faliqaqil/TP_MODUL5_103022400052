using System;

namespace TP_MODUL5_NIM
{

    public class HaloGeneric
    {
        public void SapaUser<T>(T x)
        {
            Console.WriteLine("Halo user " + x);
        }
    }

    public class DataGeneric<T>
    {
        private T data;

        public DataGeneric(T data)
        {
            this.data = data;
        }

        public void PrintData()
        {
            Console.WriteLine("Data yang tersimpan adalah: " + this.data);
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {

            HaloGeneric halo = new HaloGeneric();
            halo.SapaUser("Faliq");
        
            DataGeneric<string> dataNIM = new DataGeneric<string>("103022400052");
            dataNIM.PrintData();
        }
    }
}

