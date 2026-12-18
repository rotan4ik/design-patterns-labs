var order=new Order();
for(int i=0;i<5;i++){Console.WriteLine(order.GetStatus());order.ProcessOrder();}
var cancelled=new Order();cancelled.ProcessOrder();cancelled.Cancel();Console.WriteLine(cancelled.GetStatus());
// Публичного setter у состояния нет. Переходы контролируются самими классами состояний: доставленный или отменённый заказ уже нельзя обработать или отменить повторно.
abstract class OrderState {
 public abstract OrderState ProcessOrder();
 public abstract string GetStatus();
 public virtual OrderState Cancel()=>this;
}
class New:OrderState {public override string GetStatus()=>"Новый";public override OrderState ProcessOrder()=>new Processing();public override OrderState Cancel()=>new Cancelled();}
class Processing:OrderState {public override string GetStatus()=>"В обработке";public override OrderState ProcessOrder()=>new Shipped();public override OrderState Cancel()=>new Cancelled();}
class Shipped:OrderState {public override string GetStatus()=>"Отправлен";public override OrderState ProcessOrder()=>new Delivered();}
class Delivered:OrderState {public override string GetStatus()=>"Доставлен";public override OrderState ProcessOrder()=>this;}
class Cancelled:OrderState {public override string GetStatus()=>"Отменен";public override OrderState ProcessOrder()=>this;}
class Order {
 private OrderState state=new New();
 public void ProcessOrder()=>state=state.ProcessOrder();
 public void Cancel()=>state=state.Cancel();
 public string GetStatus()=>state.GetStatus();
}