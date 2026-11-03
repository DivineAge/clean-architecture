using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Quartz;

namespace Test.Modules.Users.Infrastructure.Inbox;

public class ProcessInboxJob : IJob
{
    public ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
