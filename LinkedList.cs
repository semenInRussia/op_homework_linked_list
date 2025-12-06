using System;

namespace Program
{
    /// <summary>
    /// Односвязный список с элементами обобщённого типа.
    /// 
    /// Параметр <typeparamref name="T"/> обозначает тип значений,
    /// которые будут храниться в списке.
    /// Например:
    /// - LinkedList<int>  — список целых чисел
    /// - LinkedList<string> — список строк
    /// - LinkedList<MyClass> — список объектов пользовательского класса
    /// </summary>
    public class MyLinkedList<T>()
    {
        // Внутренний узел списка
        private class Node(T value)
        {
            public T Value { get; set; } = value;
            public Node? Next { get; set; } = null;
        }

        public int size = 0;
        private Node? head;

        /// <summary>
        /// Добавить элемент в конец списка.
        /// Если список пустой – новый узел становится head.
        /// Если не пустой – в цикле (или рекурсией) пройти по Next до конца и добавить там новый узел.
        /// </summary>
        public void Add(T item)
        {
            size++;
            if (head == null)
            {
                head = new Node(item);
                return;
            }
            Node x = head;
            while (x.Next != null)
            {
                x = x.Next;
            }
            x.Next = new Node(item);
        }

        /// <summary>
        /// Удалить первый найденный элемент по значению.
        /// Если элемент найден – удалить и вернуть true.
        /// Если элемента нет – вернуть false.
        /// </summary>
        public bool Remove(T item)
        {
            Node? prv = null;
            Node? x = head;
            while (x != null)
            {
                if (x!.Value!.Equals(item) && prv == null)
                {
                    --size;
                    head = head.Next;
                    return true;
                }
                if (x!.Value.Equals(item) && prv != null)
                {
                    --size;
                    prv.Next = x.Next;
                    return true;
                }
                prv = x;
                x = x.Next;
            }
            return false;
        }

        /// <summary>
        /// Вернуть элемент по индексу (0-based).
        /// Пройти по цепочке Next, пока не дойдём до нужного индекса.
        /// Если индекс за пределами списка – выбросить ArgumentOutOfRangeException.
        /// </summary>
        public T Get(int index)
        {
            if (index >= size || index < 0)
            {
                throw new ArgumentOutOfRangeException();
            }
            Node x = head!;
            for (int k = 0; k < index; k++)
            {
                x = x.Next!;
            }
            return x.Value;
        }

        /// <summary>
        /// Подсчитать количество элементов в списке.
        /// Пройти по цепочке Next от head до конца, увеличивая счётчик.
        /// Вернуть количество.
        /// </summary>
        public int Count()
        {
            return size;
        }

        /// <summary>
        /// Очистить список.
        /// Достаточно обнулить head, тогда вся цепочка узлов будет недоступна и сборщик мусора освободит память.
        /// </summary>
        public void Clear()
        {
            head = null;
            size = 0;
        }
    }
}
