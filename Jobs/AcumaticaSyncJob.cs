using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Suppliers.API.Features.AcumaticaSync.Commands;
using System;
using System.Threading.Tasks;

namespace Suppliers.API.Jobs
{
    public class AcumaticaSyncJob : IJob
    {
        //private static int _executionCount = 0;
        private readonly IServiceProvider _serviceProvider;

        public AcumaticaSyncJob(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        //public Task Execute(IJobExecutionContext context)
        //{
        //    // Add your sync logic here
        //    Console.WriteLine("Acumatica sync job executed at: " + DateTime.Now);
        //    return Task.CompletedTask;
        //}

        public async Task Execute(IJobExecutionContext context)
        {
            //_executionCount++;

            using (var scope = _serviceProvider.CreateScope())
            {
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                var command = new AcumaticaSyncCommand
                {
                    //ExecutionCount = _executionCount
                };

                await mediator.Send(command);
            }

            // Reset the counter if it gets too large to avoid overflow
            //if (_executionCount >= int.MaxValue)
            //{
                //_executionCount = 0;
            //}

            Console.WriteLine("Acumatica sync job executed at: " + DateTime.Now);
        }
    }
}

