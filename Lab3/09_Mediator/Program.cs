var m=new OrderMediator();var client=new Client(m);var manager=new Manager(m);var warehouse=new Warehouse(m);
m.Link(client,manager,warehouse);client.Send(OrderEvent.New,42);
// В продуктивной системе нужны аутентификация, проверка ролей и права на конкретный заказ, журналирование и защита от повторной доставки.
enum OrderEvent { New, Pack, Packed, Confirmed }
abstract class Mediator { public abstract void Notify(Component sender,OrderEvent what,int id); }
abstract class Component(Mediator mediator) {
 public void Send(OrderEvent evt,int id)=>mediator.Notify(this,evt,id);
 public abstract void Receive(OrderEvent evt,int id);
}
class Client(Mediator m):Component(m){public override void Receive(OrderEvent evt,int id)=>Console.WriteLine($"Клиент: заказ {id} подтверждён ({evt})");}
class Manager(Mediator m):Component(m){public override void Receive(OrderEvent evt,int id){Console.WriteLine($"Менеджер: {evt} заказа {id}"); if(evt==OrderEvent.New)Send(OrderEvent.Pack,id); if(evt==OrderEvent.Packed)Send(OrderEvent.Confirmed,id);}}
class Warehouse(Mediator m):Component(m){public override void Receive(OrderEvent evt,int id){Console.WriteLine($"Склад: заказ {id} собран");Send(OrderEvent.Packed,id);}}
class OrderMediator:Mediator {
 private Client? client;private Manager? manager;private Warehouse? warehouse;
 private readonly Dictionary<int,OrderEvent> progress=[];
 public void Link(Client c,Manager m,Warehouse w){client=c;manager=m;warehouse=w;}
 public override void Notify(Component sender,OrderEvent what,int id){
  if(id<=0||client is null||manager is null||warehouse is null)throw new InvalidOperationException("Не настроен маршрут");
  if(sender==client&&what==OrderEvent.New&&progress.TryAdd(id,what)){manager.Receive(what,id);return;}
  if(progress.TryGetValue(id,out var step)){
   if(sender==manager&&what==OrderEvent.Pack&&step==OrderEvent.New){progress[id]=what;warehouse.Receive(what,id);return;}
   if(sender==warehouse&&what==OrderEvent.Packed&&step==OrderEvent.Pack){progress[id]=what;manager.Receive(what,id);return;}
   if(sender==manager&&what==OrderEvent.Confirmed&&step==OrderEvent.Packed){progress[id]=what;client.Receive(what,id);return;}
  }
  throw new InvalidOperationException("Сообщение не допускается для этой роли или состояния заказа");
 }
}