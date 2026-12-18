Item order=new Box(new Product("Телефон",1000,1.2m),new Box(new Product("Чехол",150,0.2m)),new Discount(50),new Tax(0.20m));
var delivery=new DeliveryCostCalculator();order.Accept(delivery);
var tax=new TaxCalculator();order.Accept(tax);
Console.WriteLine($"Доставка: {delivery.Total:F2}; налог: {tax.Total:F2}");
// Новый расчёт: добавляем посетителя, реализующего существующие Visit-методы. Новый тип элемента, в отличие от нового расчёта, требует нового Visit-метода во всех посетителях.
abstract class Item { public abstract void Accept(Visitor visitor); }
class Product(string name,decimal price,decimal mass):Item {
 public string Name=>name;public decimal Price=>price;public decimal Mass=>mass;
 public override void Accept(Visitor visitor)=>visitor.VisitProduct(this);
}
class Box(params Item[] items):Item {
 public IReadOnlyList<Item> Items=>items;
 public override void Accept(Visitor visitor)=>visitor.VisitBox(this);
}
class Discount(decimal amount):Item {public decimal Amount=>amount;public override void Accept(Visitor visitor)=>visitor.VisitDiscount(this);}
class Tax(decimal rate):Item {public decimal Rate=>rate;public override void Accept(Visitor visitor)=>visitor.VisitTax(this);}
abstract class Visitor {
 public abstract void VisitProduct(Product p);
 public virtual void VisitBox(Box b){foreach(var item in b.Items)item.Accept(this);}
 public abstract void VisitDiscount(Discount discount);
 public abstract void VisitTax(Tax tax);
}
class DeliveryCostCalculator:Visitor {
 public decimal Total{get;private set;}
 public override void VisitProduct(Product p)=>Total+=p.Mass*60;
 public override void VisitBox(Box b){Total+=40;base.VisitBox(b);}
 public override void VisitDiscount(Discount discount){}
 public override void VisitTax(Tax tax){}
}
class TaxCalculator:Visitor {
 private decimal subtotal,discount,rate;
 public decimal Total=>decimal.Round(Math.Max(0,subtotal-discount)*rate,2);
 public override void VisitProduct(Product p)=>subtotal+=p.Price;
 public override void VisitDiscount(Discount d)=>discount+=d.Amount;
 public override void VisitTax(Tax t)=>rate=t.Rate;
}