var lift=new Lift("Корпус А","Лифт 1",1,10);
Console.WriteLine($"{lift.Building}, {lift.Elevator}: {lift.Status}"); var control=new LiftControl();
foreach(var cmd in new Command[]{new MoveUpCommand(lift),new OpenDoorCommand(lift),new CloseDoorCommand(lift),new MoveDownCommand(lift)}) control.Execute(cmd);
control.Undo();control.Undo();Console.WriteLine(lift.Status);
try { control.Execute(new MoveUpCommand(lift)); } catch(InvalidOperationException e) { Console.WriteLine(e.Message); }
control.Undo(); control.Undo(); Console.WriteLine(lift.Status);
try { control.Execute(new MoveDownCommand(lift)); } catch(InvalidOperationException e) { Console.WriteLine(e.Message); }
// Несколько отмен выполняем последовательно по LIFO. В физическом лифте проверяют блокировки и фактическое состояние: автоматическое восстановление снимка допустимо только в симуляции.
record struct Snapshot(int Floor,bool Open);
class Lift {
 public string Building {get;}
 public string Elevator {get;}
 public Snapshot Status {get;private set;}
 private readonly int min,max;
 public Lift(string building,string elevator,int minFloor,int maxFloor){
  if(minFloor>maxFloor)throw new ArgumentException("Неверный диапазон");
  Building=building;Elevator=elevator;min=minFloor;max=maxFloor;Status=new(min,false);
 }
 public void Move(int step){var next=Status.Floor+step;if(Status.Open)throw new InvalidOperationException("Движение запрещено: дверь открыта.");if(next<min||next>max)throw new InvalidOperationException("Движение запрещено: достигнута граница этажей.");Status=Status with {Floor=next};}
 public void Door(bool open)=>Status=Status with {Open=open};
 public void Restore(Snapshot s)=>Status=s;
}
abstract class Command(Lift lift){
 protected Lift Target { get; } = lift; private Snapshot before; private bool ready;
 public void Execute(){if(ready)throw new InvalidOperationException("Команда уже сохранена");before=Target.Status;Apply();ready=true;}
 protected abstract void Apply();
 public void Undo(){if(!ready)throw new InvalidOperationException();Target.Restore(before);ready=false;}
}
class MoveUpCommand(Lift lift):Command(lift){protected override void Apply()=>Target.Move(1);}
class MoveDownCommand(Lift lift):Command(lift){protected override void Apply()=>Target.Move(-1);}
class OpenDoorCommand(Lift lift):Command(lift){protected override void Apply()=>Target.Door(true);}
class CloseDoorCommand(Lift lift):Command(lift){protected override void Apply()=>Target.Door(false);}
class CommandHistory {
 private readonly List<Command> entries=[];
 public void SaveCommand(Command cmd)=>entries.Add(cmd);
 public Command GetCommand(int index)=>entries[index];
 public void ClearHistory()=>entries.Clear();
 public bool UndoLast(){if(entries.Count==0)return false;entries[^1].Undo();entries.RemoveAt(entries.Count-1);return true;}
}
class LiftControl {
 public CommandHistory History {get;}=new();
 public void Execute(Command cmd){cmd.Execute();History.SaveCommand(cmd);}
 public bool Undo()=>History.UndoLast();
}