Product[] goods=[new("Чай","Напитки",150,70),new("Кофе","Напитки",480,90),new("Печенье","Еда",200,80)];
var catalog=new Catalog(new CategoryIterator(goods,"Напитки")); catalog.Print();
catalog.Use(new PriceIterator(goods));catalog.Print();catalog.Use(new PopularityIterator(goods));catalog.Print();
catalog.Use(new CategoryIterator(goods,"Нет в каталоге"));catalog.Print();
// Если критерий ничего не нашёл, HasNext возвращает false, пакет возвращает пустой список; интерфейс сообщает пользователю и предлагает изменить фильтр.
record Product(string Name,string Category,decimal Price,int Popularity);
interface CatalogIterator { bool HasNext(); Product Next(); IReadOnlyList<Product> Next(int count); IReadOnlyList<Product> GetNext(int count); void Reset(); }
abstract class BaseIterator(IEnumerable<Product> products):CatalogIterator {
 private readonly Product[] items=products.ToArray(); private int index;
 public bool HasNext()=>index<items.Length;
 public Product Next()=>HasNext()?items[index++]:throw new InvalidOperationException("Конец обхода");
 public IReadOnlyList<Product> Next(int count){ArgumentOutOfRangeException.ThrowIfNegative(count);var result=new List<Product>();while(result.Count<count&&HasNext())result.Add(Next());return result;}
 public IReadOnlyList<Product> GetNext(int count)=>Next(count);
 public void Reset()=>index=0;
}
class CategoryIterator(IEnumerable<Product> products,string? category=null):BaseIterator(products.Where(p=>category is null||p.Category==category).OrderBy(p=>p.Category).ThenBy(p=>p.Name)){}
class PriceIterator(IEnumerable<Product> products):BaseIterator(products.OrderBy(p=>p.Price)){}
class PopularityIterator(IEnumerable<Product> products):BaseIterator(products.OrderByDescending(p=>p.Popularity)){}
class Catalog(CatalogIterator iterator) {
 public void Use(CatalogIterator replacement)=>iterator=replacement;
 public void Print(){iterator.Reset();var names=iterator.GetNext(int.MaxValue).Select(p=>p.Name).ToArray();Console.WriteLine(names.Length>0?string.Join(", ",names):"Нет подходящих товаров");}
}