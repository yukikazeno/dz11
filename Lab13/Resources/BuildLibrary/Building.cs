using Tumakov;

namespace BuildLibrary
{
    [DeveloperOrgInfo("Testik Testov", "TestikOrg")]
    public class Building
    {
        private static uint _buildCount = 10;
        private uint _buildNum;
        private double _height;
        private byte _floorsQuantity;
        private uint _apartmentsQuantity;
        private byte _entrantsQuantity;

        public uint BuildNum
        {
            get { return _buildNum; }
            set { _buildNum = value; }
        }
        public double Height
        {
            get { return _height; }
            set { _height = value; }
        }
        public byte FloorsQuantity 
        { 
            get { return _floorsQuantity; } 
            set { _floorsQuantity = value; }
        }
        public uint ApartmentQuantity 
        { 
            get { return _apartmentsQuantity; } 
            set { _apartmentsQuantity = value; }
        }
        public byte EntrantsQuantity 
        {
            get { return _entrantsQuantity; } 
            set { _entrantsQuantity = value; }
        }

        internal Building() { }
        internal Building(double Height, byte FloorsQuantity, uint ApartmentsQuantity, byte EntrantsQuantity)
        {
            _buildNum = GetAutoNumber();
            _height = Height;
            _floorsQuantity = FloorsQuantity;
            _apartmentsQuantity = ApartmentsQuantity;
            _entrantsQuantity = EntrantsQuantity;
        }

        private static uint GetAutoNumber()
        {
            _buildCount++;
            return _buildCount;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Номер здания - {_buildNum} \nВысота - {_height} \nКоличество этажей - {_floorsQuantity} \nКоличество квартир - {_apartmentsQuantity} \nКоличество подъездов - {_entrantsQuantity}");
        }

        public double FloorHeight()
        {
            return (_height / _floorsQuantity);
        }
        public uint apartmentsInEntrants()
        {
            return (_apartmentsQuantity / _entrantsQuantity);
        }
        public byte apartmentsInFloors()
        {
            return (byte)(_apartmentsQuantity / _floorsQuantity);
        }

        public override string ToString()
        {
            return $"Номер здания - {_buildNum} \nВысота - {_height} \nКоличество этажей - {_floorsQuantity} \nКоличество квартир - {_apartmentsQuantity} \nКоличество подъездов - {_entrantsQuantity}";
        }
    }
}