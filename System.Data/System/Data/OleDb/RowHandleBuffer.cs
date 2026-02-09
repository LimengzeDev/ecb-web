using System;
using System.Data.Common;
using System.Data.ProviderBase;

namespace System.Data.OleDb
{
	// Token: 0x02000285 RID: 645
	internal sealed class RowHandleBuffer : DbBuffer
	{
		// Token: 0x0600270B RID: 9995 RVA: 0x00109994 File Offset: 0x00108D94
		internal RowHandleBuffer(IntPtr rowHandleFetchCount) : base((int)rowHandleFetchCount * ADP.PtrSize)
		{
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x001099B4 File Offset: 0x00108DB4
		internal IntPtr GetRowHandle(int index)
		{
			return base.ReadIntPtr(index * ADP.PtrSize);
		}
	}
}
