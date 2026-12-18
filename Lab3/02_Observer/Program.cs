var order=new Order(); var client=new ClientNotification();
order.AddObserver(client); order.AddObserver(new ManagerNotification()); order.AddObserver(new AnalyticsSystem());
foreach(var status in Enum.GetValues<Status>()) { if(status==Status.Checked)order.RemoveObserver(client); order.ChangeStatus(status); }
// На сервере проверяют права при подписке и изменении заказа, скрывают персональные данные в аналитике и ведут аудит.
enum Status { Placed, Processing, Shipped, Delivered, Checked }
static class StatusText {
 public static string Ru(this Status status)=>status switch {
  Status.Placed=>"Оформлен",Status.Processing=>"В обработке",Status.Shipped=>"Отправлен",Status.Delivered=>"Доставлен",Status.Checked=>"Проверен",_=>throw new ArgumentOutOfRangeException(nameof(status))
 };
}
interface IObserver { void Update(Status s); }
class ClientNotification:IObserver { public void Update(Status s)=>Console.WriteLine($"Клиент: {s.Ru()}"); }
class ManagerNotification:IObserver { public void Update(Status s)=>Console.WriteLine($"Менеджер: {s.Ru()}"); }
class AnalyticsSystem:IObserver { public void Update(Status s)=>Console.WriteLine($"Аналитика: статус {s.Ru()}"); }
class Order {
 private readonly HashSet<IObserver> observers=[]; private Status? status;
 public void AddObserver(IObserver observer)=>observers.Add(observer);
 public void RemoveObserver(IObserver observer)=>observers.Remove(observer);
 public void NotifyObservers(){if(status is {} s)foreach(var o in observers.ToArray())o.Update(s);}
 public void ChangeStatus(Status next){if(!Enum.IsDefined(next))throw new ArgumentOutOfRangeException(nameof(next));if(next!=status){status=next;NotifyObservers();}}
}