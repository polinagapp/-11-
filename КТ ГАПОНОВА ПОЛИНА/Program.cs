using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace КТ_ГАПОНОВА_ПОЛИНА
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("СИСТЕМА УПРАВЛЕНИЯ ТРАНСПОРТНЫМИ СРЕДСТВАМИ\n");

            // СОЗДАНИЕ ОБЪЕКТОВ
            //создаем объекты Car и Motorcycle, но сохраняем их в переменные типа Vehicle
            // Это возможно благодаря наследованию

            // Создаем автомобиль Toyota Camry 2022 года с 4 дверями
            Vehicle car1 = new Car("Toyota", "Camry", 2022, 4);

            // Создаем автомобиль BMW X5 2023 года с 5 дверями
            Vehicle car2 = new Car("BMW", "X5", 2023, 5);

            // Создаем мотоцикл Harley-Davidson без коляски
            Vehicle motorcycle1 = new Motorcycle("Harley-Davidson", "Sportster", 2021, false);

            // Создаем мотоцикл Ural с коляской
            Vehicle motorcycle2 = new Motorcycle("Ural", "Gear-Up", 2020, true);

            // СОЗДАЕМ МАССИВ ТРАНСПОРТНЫХ СРЕДСТВ
            // Массив типа Vehicle может хранить любые объекты-наследники Vehicle
            Vehicle[] vehicles = { car1, car2, motorcycle1, motorcycle2 };

            Console.WriteLine("ДЕМОНСТРАЦИЯ\n");

            //foreach - перебирает все элементы массива
            // vehicle - переменная цикла, принимает значение каждого элемента массива по очереди
            foreach (Vehicle vehicle in vehicles)
            {
                Console.WriteLine($"Информация: {vehicle.GetInfo()}");

                // Каждый тип транспортного средства запускает двигатель по-своему
                vehicle.StartEngine();

            }

            Console.WriteLine("ДЕМОНСТРАЦИЯ ИНТЕРФЕЙСА\n");

            // Создаем массив объектов, реализующих интерфейс IDrivable
            // Приведение типов (cast) - преобразуем Vehicle к IDrivable
            IDrivable[] drivables = {
            (IDrivable)car1,           // Приводим car1 к типу IDrivable
            (IDrivable)car2,           // Приводим car2 к типу IDrivable
            (IDrivable)motorcycle1,    // Приводим motorcycle1 к типу IDrivable  
            (IDrivable)motorcycle2     // Приводим motorcycle2 к типу IDrivable
        };

            // Перебираем все "водимые" объекты
            foreach (IDrivable drivable in drivables)
            {
                // Вызываем метод Drive() интерфейса IDrivable
                // Каждый объект реализует этот метод по-своему
                drivable.Drive();
            }

            // ДЕМОНСТРАЦИЯ ИНКАПСУЛЯЦИИ ЧЕРЕЗ СВОЙСТВА
            Console.WriteLine("\nДЕМОНСТРАЦИЯ ИНКАПСУЛЯЦИИ\n");

            // Создаем новый автомобиль для демонстрации
            Car testCar = new Car("Audi", "A4", 2023, 4);

            // ДОСТУП не напрямую к полям!
            Console.WriteLine($"Марка: {testCar.Brand}");         
            Console.WriteLine($"Модель: {testCar.Model}");          
            Console.WriteLine($"Год: {testCar.Year}");              
            Console.WriteLine($"Двери: {testCar.NumberOfDoors}");   

            // ИЗМЕНЕНИЕ ЧЕРЕЗ СВОЙСТВА
            testCar.Brand = "Mercedes";
            testCar.NumberOfDoors = 2;   

            Console.WriteLine($"\nПосле изменения:");
            Console.WriteLine($"Марка: {testCar.Brand}");        
            Console.WriteLine($"Двери: {testCar.NumberOfDoors}"); 

            // Создаем мотоцикл с коляской для демонстрации
            Motorcycle specialMoto = new Motorcycle("Honda", "Gold Wing", 2023, true);


            Console.WriteLine(specialMoto.GetInfo());
            specialMoto.StartEngine();        
            ((IDrivable)specialMoto).Drive();  

            // Завершение программы
            Console.WriteLine("\nПРОГРАММА ЗАВЕРШЕНА");
            Console.ReadKey();
        }
    }

    // Интерфейс IDrivable - определяет контракт для всех транспортных средств, которые могут ехать
    public interface IDrivable
    {
        void Drive();  // Объявляем метод Drive без реализации
    }

    // Абстрактный класс Vehicle - базовый класс для всех транспортных средств
    // Абстрактный - нельзя создать экземпляр этого класса напрямую
    public abstract class Vehicle
    {
        // ЗАЩИЩЕННЫЕ ПОЛЯ - доступны только этому классу и наследникам
        protected string brand;
        protected string model;
        protected int year;       
                                   
        protected Vehicle(string brand, string model, int year)
        {
            //this ссылается на текущий экземпляр класса
            // Используется для различения параметров и полей класса с одинаковыми именами
            this.brand = brand;
            this.model = model; 
            this.year = year;  
        }

        // СВОЙСТВА - обеспечивают контролируемый доступ к полям
        // Свойство Brand - предоставляет доступ к полю brand
        public string Brand
        {
            // возвращает значение поля при чтении свойства
            get { return brand; }
            //устанавливает значение поля при записи свойства
            set { brand = value; } //присваиваемое значение
        }

        //Model предоставляет доступ к полю model
        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        //Year предоставляет доступ к полю year
        public int Year
        {
            get { return year; }
            set { year = value; }
        }

        // abstract указывает, что метод не реализован
        public abstract void StartEngine();

        // ВИРТУАЛЬНЫЙ МЕТОД - имеет реализацию в базовом классе. может быть переопределен в классах-наследниках
        // virtual - ключевое слово, разрешающее переопределение
        public virtual string GetInfo()
        {
            // Возвращает строку с общей информацией о транспортном средстве
            return $"{brand} {model} ({year} год)";
        }
    }
    //Car наследуется от Vehicle и реализует интерфейс IDrivable
    // : Vehicle - наследование от класса Vehicle
    // , IDrivable - реализация интерфейса IDrivable
    public class Car : Vehicle, IDrivable
    {
        // ПРИВАТНОЕ ПОЛЕ доступно только внутри этого класса
        // Инкапсуляция - поле скрыто от внешнего мира
        private int numberOfDoors;

        public int NumberOfDoors
        {
            get { return numberOfDoors; }
            set { numberOfDoors = value; }
        }

        // Принимает параметры для базового класса и собственный параметр
        public Car(string brand, string model, int year, int numberOfDoors)
            : base(brand, model, year) 
        {
            // Инициализируем собственное поле класса Car
            this.numberOfDoors = numberOfDoors;
        }

        // РЕАЛИЗАЦИЯ АБСТРАКТНОГО МЕТОДА из базового класса
        // override - ключевое слово, указывающее что мы переопределяем метод базового класса
        public override void StartEngine()
        {
            
            Console.WriteLine($"Двигатель автомобиля {brand} {model} заведён!");
        }

        // ПЕРЕОПРЕДЕЛЕНИЕ ВИРТУАЛЬНОГО МЕТОДА из базового класса
        public override string GetInfo()
        {
            return base.GetInfo() + $", Количество дверей: {numberOfDoors}";
        }

        // РЕАЛИЗАЦИЯ МЕТОДА ИНТЕРФЕЙСА IDrivable
        // Не требует override, т.к. интерфейсный метод не имеет реализации
        public void Drive()
        {
            // Реализация метода Drive для автомобиля
            Console.WriteLine($"Автомобиль {brand} {model} едет по дороге");
        }
    }
    // Класс Motorcycle наследуется от Vehicle и реализует интерфейс IDrivable
    public class Motorcycle : Vehicle, IDrivable
    {
        // ПРИВАТНОЕ ПОЛЕ - наличие коляски (true/false)
        private bool hasSidecar;

        // СВОЙСТВО для доступа к полю hasSidecar
        public bool HasSidecar
        {
            get { return hasSidecar; }     // Возвращает true если есть коляска, false если нет
            set { hasSidecar = value; }    // Устанавливает наличие коляски
        }

        // КОНСТРУКТОР класса Motorcycle
        public Motorcycle(string brand, string model, int year, bool hasSidecar)
            : base(brand, model, year)
        {
            this.hasSidecar = hasSidecar;  // Инициализация собственного поля
        }

        // РЕАЛИЗАЦИЯ АБСТРАКТНОГО МЕТОДА StartEngine
        public override void StartEngine()
        {
            // Уникальная реализация для мотоцикла
            Console.WriteLine($"Двигатель мотоцикла {brand} {model} заведён!");
        }

        // ПЕРЕОПРЕДЕЛЕНИЕ ВИРТУАЛЬНОГО МЕТОДА
        public override string GetInfo()
        {
            string sidecarInfo = hasSidecar ? "с коляской" : "без коляски";

            return base.GetInfo() + $", {sidecarInfo}";
        }

        // РЕАЛИЗАЦИЯ МЕТОДА ИНТЕРФЕЙСА Drive
        public void Drive()
        {
            string action = hasSidecar ? "едет с коляской" : "маневрирует между машинами";
            Console.WriteLine($"Мотоцикл {brand} {model} {action}");
        }
    }
}