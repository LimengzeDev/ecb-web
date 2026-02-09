using System;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Messaging;

namespace System.Transactions
{
	// Token: 0x0200000F RID: 15
	internal static class CallContextCurrentData
	{
		// Token: 0x06000040 RID: 64 RVA: 0x00006F2C File Offset: 0x0000632C
		public static ContextData CreateOrGetCurrentData(ContextKey contextKey)
		{
			CallContext.LogicalSetData(CallContextCurrentData.CurrentTransactionProperty, contextKey);
			return CallContextCurrentData.ContextDataTable.GetValue(contextKey, (ContextKey env) => new ContextData(true));
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00006F70 File Offset: 0x00006370
		public static void ClearCurrentData(ContextKey contextKey, bool removeContextData)
		{
			ContextKey contextKey2 = (ContextKey)CallContext.LogicalGetData(CallContextCurrentData.CurrentTransactionProperty);
			if (contextKey != null || contextKey2 != null)
			{
				if (removeContextData)
				{
					CallContextCurrentData.ContextDataTable.Remove(contextKey ?? contextKey2);
				}
				if (contextKey2 != null)
				{
					CallContext.LogicalSetData(CallContextCurrentData.CurrentTransactionProperty, null);
				}
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00006FB8 File Offset: 0x000063B8
		public static bool TryGetCurrentData(out ContextData currentData)
		{
			currentData = null;
			ContextKey contextKey = (ContextKey)CallContext.LogicalGetData(CallContextCurrentData.CurrentTransactionProperty);
			return contextKey != null && CallContextCurrentData.ContextDataTable.TryGetValue(contextKey, out currentData);
		}

		// Token: 0x0400003B RID: 59
		private static string CurrentTransactionProperty = "TxCurrent_" + Guid.NewGuid().ToString();

		// Token: 0x0400003C RID: 60
		private static readonly ConditionalWeakTable<ContextKey, ContextData> ContextDataTable = new ConditionalWeakTable<ContextKey, ContextData>();
	}
}
