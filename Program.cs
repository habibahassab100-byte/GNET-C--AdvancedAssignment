using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics.Metrics;
using System.Reflection.Metadata;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace GNET_C__AdvancedAssignment
{
    internal class Program
    {
        #region Question 2
        // Write a generic class Container<T> with Add and Get
        //methods
        class Container<T>
        {
            private List<T> items = new List<T>();
            public void Add(T item) => items.Add(item);
            public T Get(int index) => items[index];
        }

        #endregion
        #region Question 3 
        //What are multiple type parameters? Write Pair<TKey,
        //TValue>.
      //A class can have more than one type parameter.
         class Pair<TKey, TValue>
        {
            public TKey Key { get; set; }
            public TValue Value { get; set; }
            public Pair(TKey key, TValue value) { Key = key; Value = value; }
        }
        #endregion
        #region Question 4 
        //What is a generic method? Write Swap<T> method
        // generic method has its own type parameter and works with any type.
        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        #endregion
        #region Question 5 
       // Write a generic method FindMax < T > that finds maximum
       //value

        static T FindMax<T>(IEnumerable<T> items) where T : IComparable<T>
        {
            T max = items.First();
            foreach (var item in items)
                if (item.CompareTo(max) > 0) max = item;
            return max;
        }
        #endregion
        #region Question 6 
        // What is a generic interface? Write IRepository<T>.
       // A generic interface defines a contract that works with any type.
         interface IRepository<T>
        {
            void Add(T item);
            T GetById(int id);
            IEnumerable<T> GetAll();
            void Delete(int id);
        }
        #endregion
        #region Question 7
        //struct constraint : T must be a non-nullable value type.
        class Wrapper<T> where T : struct { public T Value; }
        #endregion
        #region Question 8 
        // class constraint : T must be a reference type.
        class Service<T> where T : class { public T Item = null; }

        #endregion
        #region Question 9
        //new () constraint: T must have a public parameterless constructor
        static T Create<T>() where T : new() => new T();

        #endregion
        #region Question 10
        //Interface constraint: T must implement the interface
        static bool IsGreater<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b) > 0;
        #endregion
        #region Question 11
        //Base class constraint : T must inherit from a specific class.
        class Animal { public void Eat() { } }
        class Zoo<T> where T : Animal
        {
            public void Feed(T animal) => animal.Eat();
        }

        #endregion
        #region Question 12
        // Separate the constraints with commas(class/struct first, new () last).
        class Zoo1<T> where T : Animal, IComparable<T>, new() { }

        #endregion
        #region Question 13 
        // default(T) (or just default) gives the default value of T: null for reference types,
        // 0 for numbers, false for bool.
        #endregion
        #region Question 14
        class SafeList<T>
        {
            private List<T> list = new List<T>();
            public void Add(T item) => list.Add(item);
            public T Get(int index) =>
           index >= 0 && index < list.Count ? list[index] : default;
        }
        #endregion
        #region Question 18
        // Each closed generic type(like Counter< int > and Counter<string>)
        // has its own separate copy of the static members.
        class Counter<T> { public static int Count; }

        #endregion
        #region Question 19
        class Base<T> { }
        class A : Base<int> { }          
        class B<T> : Base<T> { }         
        class C<T> : Base<T> where T : class { }
        #endregion
        #region Question 20
        class Cache<TKey, TValue> where TKey : notnull
        {
            private class Entry
            {
                public TValue Value;
                public DateTime Expiry;
            }

            private Dictionary<TKey, Entry> store = new Dictionary<TKey, Entry>();

            public void Add(TKey key, TValue value, TimeSpan ttl)
            {
                store[key] = new Entry { Value = value, Expiry = DateTime.Now.Add(ttl) };
            }

            public TValue Get(TKey key)
            {
                if (Contains(key)) return store[key].Value;
                return default;
            }

            public bool Remove(TKey key) => store.Remove(key);

            public bool Contains(TKey key)
            {
                if (!store.TryGetValue(key, out var entry)) return false;
                if (entry.Expiry < DateTime.Now)
                {
                    store.Remove(key);
                    return false;
                }
                return true;
            }
        }
        #endregion
        static void Main(string[] args)
        {
            #region Queston 1
            // What is a generic class? Why use generics?
            // A generic class is a class that can work with different data types
            // using a type parameter such as T
            // We use generics to:Reuse code Provide type safety.
            //Avoid type casting,Reduce code duplication.
            #endregion
            #region Question 15
            //Covariance lets you use a more derived type than the one specified.
            // The out keyword marks T as output only (used as a return type).
            IEnumerable<string> strings = new List<string>();
            IEnumerable<object> objects = strings;
            #endregion
            #region Question 16
           // Contravariance lets you use a less derived(more general) type than the one specified.The in keyword marks T as input only(used as a parameter).
            Action<object> a = o => Console.WriteLine(o);
            Action<string> b = a;
            #endregion
            #region Question 17
            // Covariance(out) goes from derived to base and is used for outputs,
            //e.g.IEnumerable<string> → IEnumerable<object>.Contravariance(in) goes from base to derived and is used for inputs, e.g.Action<object> → Action<string>

            #endregion
            #region Question 18
            Counter<int>.Count = 5;
            Console.WriteLine(Counter<string>.Count);
            #endregion

        }
    }
}
