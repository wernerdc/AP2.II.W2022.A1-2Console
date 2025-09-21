namespace AP2.II.W2022.A1_2Console
{
    public class Liste<T>
    {
        private List<T> _list;

        public Liste()
        {
            _list = new();
        }

        public T Get(int index) 
        { 
            return _list[index]; 
        }

        public void Set(int index, T element) 
        { 
            _list[index] = element; 
        }

        public int Size() 
        { 
            return _list.Count; 
        }

        // helpers
        public void Add(T item)
        {
            _list.Add(item);
        }

        public void AddArray(T[] array)
        {
            foreach (T item in array)
            {
                _list.Add(item);
            }
        }

        public T[] ToArray()
        {
            return _list.ToArray();
        }
    }
}
