namespace BuildLibrary
{
    public class Creator
    {
        private static Dictionary<uint, Building> _builds = new Dictionary<uint, Building>();

        public Creator() { }

        public Building CreateBuild()
        {
            Building build = new Building();
            _builds.Add(build.BuildNum, build);
            Console.WriteLine($"Задние No.{build.BuildNum} создано.");
            return build;
        }

        public Building CreateBuild(double Height, byte FloorsQuantity, uint ApartmentsQuantity, byte EntrantsQuantity)
        {
            Building build = new Building(Height, FloorsQuantity, ApartmentsQuantity, EntrantsQuantity);
            _builds.Add(build.BuildNum, build);
            Console.WriteLine($"Задние No.{build.BuildNum} создано.");
            return build;
        }

        public void RemoveBuild(uint buildNum)
        {
            if (_builds.ContainsKey(buildNum))
            {
                _builds.Remove(buildNum);
            }
            else
            {
                throw new ArgumentException("Такого здания не существует.");
            }
        }

        public static void GetAccountsInfo()
        {
            foreach (var build in _builds)
            {
                _builds[build.Key].PrintInfo();
                Console.WriteLine();
            }
        }
    }
}
