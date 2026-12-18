var cart=new ShoppingCart(); var history=new Caretaker();
history.Save(cart); cart.Add("Чай"); history.Save(cart); cart.Add("Кофе");
history.Save(cart);cart.Remove("Чай");history.Restore(cart);Console.WriteLine(cart);
history.Restore(cart);Console.WriteLine(cart);
// Снимки хранятся в стеке. Для большой корзины копии потребляют память; можно ограничить глубину или хранить изменения.
class Memento(IEnumerable<string> source){
 private readonly string[] saved=source.ToArray();
 internal IEnumerable<string> Copy()=>saved.ToArray();
}
class ShoppingCart {
 private List<string> items=[];
 public void Add(string name)=>items.Add(name);
 public bool Remove(string name)=>items.Remove(name);
 public Memento Save()=>new(items);
 public void Restore(Memento snapshot)=>items=snapshot.Copy().ToList();
 public override string ToString()=>string.Join(", ",items);
}
class Caretaker {
 private readonly Stack<Memento> changes=new();
 public void Save(ShoppingCart cart)=>changes.Push(cart.Save());
 public bool Restore(ShoppingCart cart){if(!changes.TryPop(out var previous))return false;cart.Restore(previous);return true;}
}