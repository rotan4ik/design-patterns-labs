var chain=new ManagerHandler(new SupervisorHandler(new SupportHandler()));
foreach(var request in new[]{new ReturnRequest(45,5,false),new ReturnRequest(15000,7,false),new ReturnRequest(320,25,true),new ReturnRequest(800,60,false)})Console.WriteLine(chain.HandleRequest(request));
// Если цепочка исчерпана, вернём явный результат, зафиксируем отказ и при необходимости добавим отдельный обработчик ручной проверки.
record ReturnRequest(decimal Amount,int Days,bool Defective);
abstract class Handler(Handler? next) {
 public string HandleRequest(ReturnRequest request){
  if(request.Amount<=0||request.Days<0)return "Некорректный запрос";
  return TryHandle(request)??next?.HandleRequest(request)??"Не обработано: требуется ручная проверка";
 }
 protected abstract string? TryHandle(ReturnRequest request);
}
class ManagerHandler(Handler next):Handler(next){protected override string? TryHandle(ReturnRequest r)=>!r.Defective&&r.Days<=14&&r.Amount<=5000?"Менеджер одобрил возврат":null;}
class SupervisorHandler(Handler next):Handler(next){protected override string? TryHandle(ReturnRequest r)=>!r.Defective&&r.Days<=14?"Руководитель одобрил возврат":null;}
class SupportHandler():Handler(null){protected override string? TryHandle(ReturnRequest r)=>r.Defective?"Служба поддержки начала проверку дефекта":null;}