

var t = new Task(() => {
    Console.WriteLine("Oi");
    Task.Delay(1000).Wait();
} );
TaskStatus status = t.Status;
Console.WriteLine(status.ToString());
t.Start();
 status = t.Status;
Console.WriteLine(status.ToString());