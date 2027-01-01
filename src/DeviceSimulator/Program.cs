using System.IO.Ports;
using System.Xml;

// 실행 인자로 포트를 바꿀 수 있게 설정(기본 COM5)
var portName = args.Length > 0 ? args[0] : "COM5";

using var port = new SerialPort(portName, 9600, Parity.None, 8, StopBits.One)
{
    NewLine = "\r\n",   // 한 줄의 끝을 CR LF 로 약속
    WriteTimeout = 1000,        // 상대가 안받아줬을 때 무한대기 방지
};

port.Open();
Console.WriteLine($"[Simulator] {portName} 열림 (9600, 8, N, 1). Ctrl+C 로 종료");

// Ctrl+C 를 누르면 프로세스를 바로 죽이지 않고, 루프를 정상 종료시킴
using var cts = new  CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

var random = new Random();
using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

try
{
    while (await timer.WaitForNextTickAsync(cts.Token))
    {
        var value = random.Next(70, 141);
        var line = $"GLU, {value},mg/dL";
        port.WriteLine(line);
        Console.WriteLine($"[Simulator] {DateTime.Now:HH:mm:ss} 송신: {line}");
    }
}
catch (OperationCanceledException)
{
    // Ctrl+C로 취소된 정상 종료
}

Console.WriteLine("[Simulator] 종료");