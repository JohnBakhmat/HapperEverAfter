using System;
using System.Collections.Generic;

[Serializable]
public class SerializableDictionary<T, U>
{
    public List<KeyValue<T, U>> items = new List<KeyValue<T, U>>();

    public U this[T key]
    {
        get
        {
            var item = items.Find(i => i.key.Equals(key));
            return item.value;
        }
        set
        {
            var item = items.Find(i => i.key.Equals(key));
            item.value = value;
        }
    }
}

[Serializable]
public class KeyValue<T, U>
{
    public T key;
    public U value;
}
