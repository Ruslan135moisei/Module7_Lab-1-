using System;
using System.Collections.Generic;
namespace SmartHomeCommand
{
    interface ICommand
    {
        void Execute();
        void Undo();
        string Name { get; }
    }
    class Light
    {
        public string Name;
        public bool IsOn;
        public Light(string name) => Name = name;
        public void On() { IsOn = true; Console.WriteLine($"[Свет] {Name}: ВКЛЮЧЕН"); }
        public void Off() { IsOn = false; Console.WriteLine($"[Свет] {Name}: ВЫКЛЮЧЕН"); }
    }
    class Television
    {
        public string Name;
        public bool IsOn;
        public Television(string name) => Name = name;
        public void On() { IsOn = true; Console.WriteLine($"[Телевизор] {Name}: ВКЛЮЧЕН"); }
        public void Off() { IsOn = false; Console.WriteLine($"[Телевизор] {Name}: ВЫКЛЮЧЕН"); }
    }
    class AirConditioner
    {
        public string Name;
        public bool IsOn;
        public int Temperature;
        public AirConditioner(string name, int temp = 24) { Name = name; Temperature = temp; }
        public void On() { IsOn = true; Console.WriteLine($"[Кондиционер] {Name}: ВКЛЮЧЕН, {Temperature}°C"); }
        public void Off() { IsOn = false; Console.WriteLine($"[Кондиционер] {Name}: ВЫКЛЮЧЕН"); }
        public void SetEcoMode() { Console.WriteLine($"[Кондиционер] {Name}: Включён режим экономии энергии"); }
    }
    class LightOnCommand : ICommand
    {
        private Light _light;
        public string Name => $"Включить свет ({_light.Name})";
        public LightOnCommand(Light light) => _light = light;
        public void Execute() => _light.On();
        public void Undo() => _light.Off();
    }
    class LightOffCommand : ICommand
    {
        private Light _light;
        public string Name => $"Выключить свет ({_light.Name})";
        public LightOffCommand(Light light) => _light = light;
        public void Execute() => _light.Off();
        public void Undo() => _light.On();
    }
    class TvOnCommand : ICommand
    {
        private Television _tv;
        public string Name => $"Включить ТВ ({_tv.Name})";
        public TvOnCommand(Television tv) => _tv = tv;
        public void Execute() => _tv.On();
        public void Undo() => _tv.Off();
    }
    class TvOffCommand : ICommand
    {
        private Television _tv;
        public string Name => $"Выключить ТВ ({_tv.Name})";
        public TvOffCommand(Television tv) => _tv = tv;
        public void Execute() => _tv.Off();
        public void Undo() => _tv.On();
    }
    class AcOnCommand : ICommand
    {
        private AirConditioner _ac;
        public string Name => $"Включить кондиционер ({_ac.Name})";
        public AcOnCommand(AirConditioner ac) => _ac = ac;
        public void Execute() => _ac.On();
        public void Undo() => _ac.Off();
    }
    class AcEcoCommand : ICommand
    {
        private AirConditioner _ac;
        public string Name => $"Режим экономии ({_ac.Name})";
        public AcEcoCommand(AirConditioner ac) => _ac = ac;
        public void Execute() => _ac.SetEcoMode();
        public void Undo() => Console.WriteLine($"Отмена: режим экономии для {_ac.Name} не отменяется программно");
    }
    class MacroCommand : ICommand
    {
        private readonly List<ICommand> _commands;
        public string Name { get; }
        public MacroCommand(string name, List<ICommand> commands) { Name = name; _commands = commands; }
        public void Execute()
        {
            Console.WriteLine($"[Macro] Выполнение макрокоманды: {Name}");
            foreach (var c in _commands) c.Execute();
        }
        public void Undo()
        {
            Console.WriteLine($"[Macro] Отмена макрокоманды: {Name}");
            for (int i = _commands.Count - 1; i >= 0; i--) _commands[i].Undo();
        }
    }
    class RemoteControl
    {
        private Dictionary<int, ICommand> onButtons = new();
        private Dictionary<int, ICommand> offButtons = new();
        private Stack<ICommand> history = new();
        public void SetCommands(int slot, ICommand onCommand, ICommand offCommand)
        {
            if (onCommand != null) onButtons[slot] = onCommand;
            if (offCommand != null) offButtons[slot] = offCommand;
        }
        public void PressOnButton(int slot)
        {
            if (!onButtons.ContainsKey(slot)) { Console.WriteLine($"Кнопка {slot} (ON) не назначена"); return; }
            var cmd = onButtons[slot];
            try { cmd.Execute(); history.Push(cmd); Logger.Log(cmd.Name); } catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }
        }
        public void PressOffButton(int slot)
        {
            if (!offButtons.ContainsKey(slot)) { Console.WriteLine($"Кнопка {slot} (OFF) не назначена"); return; }
            var cmd = offButtons[slot];
            try { cmd.Execute(); history.Push(cmd); Logger.Log(cmd.Name); } catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }
        }
        public void PressUndo()
        {
            if (history.Count == 0) { Console.WriteLine("Нет команд для отмены"); return; }
            var cmd = history.Pop();
            try { cmd.Undo(); Console.WriteLine($"Отмена команды: {cmd.Name}"); } catch (Exception ex) { Console.WriteLine("Ошибка при отмене: " + ex.Message); }
        }
        public void ShowHistoryCount() => Console.WriteLine($"В истории выполнено команд: {history.Count}");
    }
    static class Logger
    {
        private static List<string> log = new();
        public static void Log(string entry)
        {
            var message = $"[{DateTime.Now:HH:mm:ss}] Выполнена команда: {entry}";
            log.Add(message);
        }
        public static void ShowLog()
        {
            foreach (var entry in log) Console.WriteLine(entry);
            if (log.Count == 0) Console.WriteLine("(пусто)");
        }
    }
    class Program
    {
        static void Main()
        {
            var light = new Light("Гостиная");
            var tv = new Television("LG");
            var ac = new AirConditioner("Холл");
            var remote = new RemoteControl();
            remote.SetCommands(1, new LightOnCommand(light), new LightOffCommand(light));
            remote.SetCommands(2, new TvOnCommand(tv), new TvOffCommand(tv));
            remote.SetCommands(3, new AcOnCommand(ac), null);
            var evening = new MacroCommand("Вечерний режим", new List<ICommand> {
                new LightOnCommand(light),
                new TvOnCommand(tv),
                new AcOnCommand(ac)
            });
            remote.SetCommands(9, evening, null);
            Console.WriteLine("=== Управление пультом ===");
            Console.WriteLine("Нажимаем ON 1 (свет):");
            remote.PressOnButton(1);
            Console.WriteLine("\nНажимаем ON 2 (тв):");
            remote.PressOnButton(2);
            Console.WriteLine("\nНажимаем ON 9 (макро):");
            remote.PressOnButton(9);
            Console.WriteLine("\nПоказать журнал:");
            Logger.ShowLog();
            Console.WriteLine("\nОтмена последней команды:");
            remote.PressUndo();
            Console.WriteLine("\nОтмена ещё одной команды:");
            remote.PressUndo();
            Console.WriteLine("\nПроверка не назначенной кнопки (OFF 5):");
            remote.PressOffButton(5);
            Console.WriteLine("\nКонец демонстрации Command.");
        }
    }
}