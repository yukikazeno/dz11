namespace BuildLibrary
{
    public class BuildingMass
    {
        private Building[] _buildings = new Building[10];

        public Building this[int index]
        {
            get
            {
                if (index < 0 || index >= _buildings.Length)
                {
                    throw new IndexOutOfRangeException("Индекс здания находится вне границ массива.");
                }
                return _buildings[index];
            }
            set
            {
                if (index < 0 || index >= _buildings.Length)
                {
                    throw new IndexOutOfRangeException("Индекс здания находится вне границ массива.");
                }
                _buildings[index] = value;
            }
        }

        public Building this[uint buildNum]
        {
            get
            {
                foreach (var building in _buildings)
                {
                    if (building != null && building.BuildNum == buildNum)
                    {
                        return building;
                    }
                }
                throw new ArgumentException("Здание с указанным номером не найдено.");
            }
        }
    }
}
