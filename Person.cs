
    internal class Person
    {
        private string _name = string.Empty;

        public string Name
        {
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    _name = value;
                }
                else
                {
                    throw new ArgumentException("Name cannot be null or empty.");
                }
            }

            get
            {
                return _name;
            }
        }

        public void displayInfo()
        {
            Console.WriteLine($"Name: {Name}");
        }
    }