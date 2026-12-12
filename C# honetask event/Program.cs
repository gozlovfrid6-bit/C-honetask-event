namespace C__honetask_event
{
        internal class Program
        {
            public delegate void AlarmHandler(string message);

            public class Service
            {
                public Service(string? name)
                {
                    Name = name;
                }

                public string? Name { get; set; }
                public bool IsSubscribed { get; set; } = false;

                public void OnAlarmTriggered(string message)
                {
                    Console.WriteLine($"[{Name}]: {message}");
                }
            }

            public class AlarmSystem
            {
                public event AlarmHandler? AlarmStarted;

                public void StartAlarm()
                {
                    Console.WriteLine("ALARM AKTİVLESDİ!");

                    if (AlarmStarted != null)
                    {
                        AlarmStarted("heyecan siqnalı işe düşdü!");
                    }
                    else
                    {
                        Console.WriteLine("Heç bir xidmət abunə deyil.");
                    }
                }
            }

            static void Main(string[] args)
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;

                var smsService = new Service("SMS Service");
                var securityService = new Service("Security Service");
                var fireDepartment = new Service("Fire Department");

                AlarmSystem alarmSystem = new AlarmSystem();

                while (true)
                {
                    Console.WriteLine("\n1. SMS Service");
                    Console.WriteLine("2. Security Service");
                    Console.WriteLine("3. Fire Department");
                    Console.WriteLine("4. Alarmı ise sal");
                    Console.WriteLine("0. Exit");
                    Console.Write("Choose: ");

                    var choice = Console.ReadLine();
                    Console.Clear();

                    switch (choice)
                    {
                        case "1":
                            ToggleSubscribe(smsService, alarmSystem);
                            break;
                        case "2":
                            ToggleSubscribe(securityService, alarmSystem);
                            break;
                        case "3":
                            ToggleSubscribe(fireDepartment, alarmSystem);
                            break;
                        case "4":
                            alarmSystem.StartAlarm();
                            break;
                        case "0":
                            Console.WriteLine("Exiting...");
                            return;
                        default:
                            Console.WriteLine("wrong input");
                            break;
                    }
                }
            }

            static void ToggleSubscribe(Service service, AlarmSystem alarmSystem)
            {
                if (service.IsSubscribed)
                {
                    service.IsSubscribed = false;
                    alarmSystem.AlarmStarted -= service.OnAlarmTriggered;
                    Console.WriteLine($"{service.Name} unsubscribed");
                }
                else
                {
                    service.IsSubscribed = true;
                    alarmSystem.AlarmStarted += service.OnAlarmTriggered;
                    Console.WriteLine($"{service.Name} subscribed");
                }
            }
        }
}
