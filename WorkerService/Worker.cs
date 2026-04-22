using Microsoft.Extensions.Hosting;

namespace WorkerService
{
    public class Worker : IHostedService
    {
        private Timer _timer;

        public Task StartAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine($"-> Iniciando Processo {nameof(Worker)}\n");

            _timer = new Timer(DoWork, null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(1));

            Console.WriteLine($"-> Processo Iniciado {nameof(Worker)}\n");

            return Task.CompletedTask;
        }

        private void DoWork(object state)
        {
            Console.WriteLine($"{DateTime.Now:o} -> Processando...");
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine($"\n-> Finalizando Processo {nameof(Worker)}");

            _timer.Change(Timeout.Infinite, Timeout.Infinite);
            _timer.Dispose();

            Console.WriteLine($"\n-> Processo Finalizado {nameof(Worker)}");

            return Task.CompletedTask;
        }
    }
}
