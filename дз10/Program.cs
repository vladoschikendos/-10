using System;
using System.Collections;

namespace BuildingApp
{
    public class Building
    {
        private static int _lastId = 0;

        private int _id;
        private double _height;
        private int _floors;
        private int _apartments;
        private int _entrances;

        public int Id { get { return _id; } }
        public double Height { get { return _height; } }
        public int Floors { get { return _floors; } }
        public int Apartments { get { return _apartments; } }
        public int Entrances { get { return _entrances; } }

        internal Building()
        {
            _id = GenerateId();
            _height = 0;
            _floors = 0;
            _apartments = 0;
            _entrances = 0;
        }

        internal Building(double height, int floors, int apartments, int entrances)
        {
            _id = GenerateId();
            _height = height;
            _floors = floors;
            _apartments = apartments;
            _entrances = entrances;
        }

        private static int GenerateId()
        {
            _lastId++;
            return _lastId;
        }

        public void SetHeight(double height) { _height = height; }
        public void SetFloors(int floors) { _floors = floors; }
        public void SetApartments(int apartments) { _apartments = apartments; }
        public void SetEntrances(int entrances) { _entrances = entrances; }

        public double GetFloorHeight()
        {
            return _floors > 0 ? _height / _floors : 0;
        }

        public int GetApartmentsPerEntrance()
        {
            return _entrances > 0 ? _apartments / _entrances : 0;
        }

        public int GetApartmentsPerFloor()
        {
            return _floors > 0 ? _apartments / _floors : 0;
        }

        public override string ToString()
        {
            return $"Здание №{_id} | Высота: {_height}м | Этажей: {_floors} | " +
                   $"Квартир: {_apartments} | Подъездов: {_entrances}\n" +
                   $"  [Высота этажа: {GetFloorHeight():F2}м | Квартир в подъезде: {GetApartmentsPerEntrance()} | " +
                   $"Квартир на этаже: {GetApartmentsPerFloor()}]";
        }
    }

    public class Creator
    {
        private static Hashtable _buildings = new Hashtable();

        private Creator() { }

        public static int CreateBuild()
        {
            var building = new Building();
            _buildings.Add(building.Id, building);
            return building.Id;
        }

        public static int CreateBuild(double height, int floors, int apartments, int entrances)
        {
            var building = new Building(height, floors, apartments, entrances);
            _buildings.Add(building.Id, building);
            return building.Id;
        }

        public static Building GetBuild(int id)
        {
            if (_buildings.ContainsKey(id))
                return (Building)_buildings[id];
            return null;
        }

        public static bool DeleteBuild(int id)
        {
            if (_buildings.ContainsKey(id))
            {
                _buildings.Remove(id);
                return true;
            }
            return false;
        }

        public static void PrintAll()
        {
            Console.WriteLine($"\n--- Всего зданий: {_buildings.Count} ---");
            foreach (DictionaryEntry entry in _buildings)
            {
                Console.WriteLine(entry.Value);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int id1 = Creator.CreateBuild();
            int id2 = Creator.CreateBuild(50.5, 15, 120, 4);
            int id3 = Creator.CreateBuild(12.0, 4, 16, 2);

            Console.WriteLine($"Созданы здания с номерами: {id1}, {id2}, {id3}");
            Creator.PrintAll();

            Building b1 = Creator.GetBuild(id1);
            if (b1 != null)
            {
                b1.SetHeight(30.0);
                b1.SetFloors(10);
                b1.SetApartments(40);
                b1.SetEntrances(2);
            }
            Creator.PrintAll();

            Creator.DeleteBuild(id2);

            Creator.PrintAll();
        }
    }
}