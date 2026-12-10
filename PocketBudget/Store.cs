namespace PocketBudget;
public class Store<T>{
    private List<T> _items = new List<T>();
    public void Add(T item)
    {
        _items.Add(item);
    }
    public void Remove(T item)
    {
        _items.Remove(item);
    }
    public List<T> GetAll()
    {
        return _items;
    }

    public int Count=>_items.Count;

   }