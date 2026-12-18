foreach(var method in new OrderProcessing[]{new StandardOrderProcessing(),new ExpressOrderProcessing(),new PrepaidProcessing()}) new Order("Кофе",method).Process();
// Для предоплаты достаточно подкласса, переопределяющего оплату. ProcessOrder не меняется: его шаг оплаты остаётся перед доставкой.
abstract class OrderProcessing {
 public void ProcessOrder(string product){SelectProduct(product);PlaceOrder();Pay();Deliver();}
 private static void SelectProduct(string product)=>Console.WriteLine($"Выбран товар: {product}");
 private static void PlaceOrder()=>Console.WriteLine("Заказ оформлен");
 protected virtual void Pay()=>Console.WriteLine("Обычная оплата");
 protected abstract void Deliver();
}
class StandardOrderProcessing:OrderProcessing {protected override void Deliver()=>Console.WriteLine("Стандартная доставка");}
class ExpressOrderProcessing:OrderProcessing {protected override void Deliver()=>Console.WriteLine("Экспресс-доставка");}
class PrepaidProcessing:OrderProcessing {protected override void Pay()=>Console.WriteLine("Предоплата подтверждена");protected override void Deliver()=>Console.WriteLine("Стандартная доставка после подтверждения");}
record Order(string Product,OrderProcessing Method){public void Process()=>Method.ProcessOrder(Product);}