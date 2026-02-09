using System;

namespace System.Transactions
{
	// Token: 0x02000011 RID: 17
	internal class ContextData
	{
		// Token: 0x06000046 RID: 70 RVA: 0x00007088 File Offset: 0x00006488
		internal ContextData(bool asyncFlow)
		{
			this.asyncFlow = asyncFlow;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000070A4 File Offset: 0x000064A4
		// (set) Token: 0x06000048 RID: 72 RVA: 0x000070C8 File Offset: 0x000064C8
		internal static ContextData TLSCurrentData
		{
			get
			{
				ContextData contextData = ContextData.staticData;
				if (contextData == null)
				{
					contextData = new ContextData(false);
					ContextData.staticData = contextData;
				}
				return contextData;
			}
			set
			{
				if (value == null && ContextData.staticData != null)
				{
					ContextData.staticData.CurrentScope = null;
					ContextData.staticData.CurrentTransaction = null;
					ContextData.staticData.DefaultComContextState = DefaultComContextState.Unknown;
					ContextData.staticData.WeakDefaultComContext = null;
					return;
				}
				ContextData.staticData = value;
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00007114 File Offset: 0x00006514
		internal static ContextData LookupContextData(TxLookup defaultLookup)
		{
			ContextData contextData = null;
			if (!CallContextCurrentData.TryGetCurrentData(out contextData))
			{
				return ContextData.TLSCurrentData;
			}
			if (contextData.CurrentScope == null && contextData.CurrentTransaction == null && defaultLookup != TxLookup.DefaultCallContext)
			{
				CallContextCurrentData.ClearCurrentData(null, true);
				return ContextData.TLSCurrentData;
			}
			return contextData;
		}

		// Token: 0x0400003D RID: 61
		internal TransactionScope CurrentScope;

		// Token: 0x0400003E RID: 62
		internal Transaction CurrentTransaction;

		// Token: 0x0400003F RID: 63
		internal DefaultComContextState DefaultComContextState;

		// Token: 0x04000040 RID: 64
		internal WeakReference WeakDefaultComContext;

		// Token: 0x04000041 RID: 65
		internal bool asyncFlow;

		// Token: 0x04000042 RID: 66
		[ThreadStatic]
		private static ContextData staticData;
	}
}
