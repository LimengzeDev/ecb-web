using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x02000492 RID: 1170
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public class ConsoleTraceListener : TextWriterTraceListener
	{
		// Token: 0x06002B4F RID: 11087 RVA: 0x000C49CC File Offset: 0x000C2BCC
		public ConsoleTraceListener() : base(Console.Out)
		{
		}

		// Token: 0x06002B50 RID: 11088 RVA: 0x000C49D9 File Offset: 0x000C2BD9
		public ConsoleTraceListener(bool useErrorStream) : base(useErrorStream ? Console.Error : Console.Out)
		{
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x000C49F0 File Offset: 0x000C2BF0
		public override void Close()
		{
		}
	}
}
