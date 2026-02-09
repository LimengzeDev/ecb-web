using System;

namespace System.Net
{
	// Token: 0x020001C1 RID: 449
	internal class BaseLoggingObject
	{
		// Token: 0x060011A1 RID: 4513 RVA: 0x0005FECC File Offset: 0x0005E0CC
		internal BaseLoggingObject()
		{
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x0005FED4 File Offset: 0x0005E0D4
		internal virtual void EnterFunc(string funcname)
		{
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x0005FED6 File Offset: 0x0005E0D6
		internal virtual void LeaveFunc(string funcname)
		{
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x0005FED8 File Offset: 0x0005E0D8
		internal virtual void DumpArrayToConsole()
		{
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x0005FEDA File Offset: 0x0005E0DA
		internal virtual void PrintLine(string msg)
		{
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x0005FEDC File Offset: 0x0005E0DC
		internal virtual void DumpArray(bool shouldClose)
		{
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x0005FEDE File Offset: 0x0005E0DE
		internal virtual void DumpArrayToFile(bool shouldClose)
		{
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x0005FEE0 File Offset: 0x0005E0E0
		internal virtual void Flush()
		{
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x0005FEE2 File Offset: 0x0005E0E2
		internal virtual void Flush(bool close)
		{
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x0005FEE4 File Offset: 0x0005E0E4
		internal virtual void LoggingMonitorTick()
		{
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x0005FEE6 File Offset: 0x0005E0E6
		internal virtual void Dump(byte[] buffer)
		{
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x0005FEE8 File Offset: 0x0005E0E8
		internal virtual void Dump(byte[] buffer, int length)
		{
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0005FEEA File Offset: 0x0005E0EA
		internal virtual void Dump(byte[] buffer, int offset, int length)
		{
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x0005FEEC File Offset: 0x0005E0EC
		internal virtual void Dump(IntPtr pBuffer, int offset, int length)
		{
		}
	}
}
