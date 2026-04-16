using System;
namespace Interface{
    class Program{
        static void Main(string[] args){
            vehicle v1 = new mercedes("Mercedes-Benz", "C-Class", "C300");
            mercedes m1 = new mercedes("Mercedes-Benz", "C-Class", "Cla45");
            Idrive ca = new catelpiler("Catelpiler", "D6T", "Bulldozer");
            
        }
    }

    class vehicle{

        protected string brand;
        protected string model;
        protected string name;
        public vehicle(string brand, string model, string name){
            this.brand = brand;
            this.model = model;
            this.name = name;
          
        }
    }

    interface Idrive{
        void drive();
        void stop();
    }


    interface Idisplay{
        void display();
    }

    class mercedes : vehicle, Idrive{
        public mercedes(string brand, string model, string name) : base(brand, model, name){
        }
        public void drive(){
            Console.WriteLine("Mercedes is driving");
        }
        public void stop(){
            Console.WriteLine("Mercedes has stopped");
        }
    }

    class catelpiler : vehicle, Idisplay, Idrive{
        public catelpiler(string brand, string model, string name) : base(brand, model, name){
        }
        public void display(){
            Console.WriteLine("Brand: " + brand);
            Console.WriteLine("Model: " + model);
            Console.WriteLine("Name: " + name);
        }

        public void drive() { 
            Console.WriteLine("Catelpiler is driving");
        }

        public void stop() { Console.WriteLine("Catelpiler has stopped"); }
    }
}
