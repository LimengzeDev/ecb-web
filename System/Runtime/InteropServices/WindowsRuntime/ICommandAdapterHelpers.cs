using System;
using System.Runtime.CompilerServices;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F6 RID: 1014
	internal static class ICommandAdapterHelpers
	{
		// Token: 0x06002641 RID: 9793 RVA: 0x000B065C File Offset: 0x000AE85C
		internal static EventHandler<object> CreateWrapperHandler(EventHandler handler)
		{
			return delegate(object sender, object e)
			{
				EventArgs eventArgs = e as EventArgs;
				handler(sender, (eventArgs == null) ? EventArgs.Empty : eventArgs);
			};
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x000B0684 File Offset: 0x000AE884
		internal static EventHandler CreateWrapperHandler(EventHandler<object> handler)
		{
			return delegate(object sender, EventArgs e)
			{
				handler(sender, e);
			};
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x000B06AC File Offset: 0x000AE8AC
		internal static EventHandler<object> GetValueFromEquivalentKey(ConditionalWeakTable<EventHandler, EventHandler<object>> table, EventHandler key, ConditionalWeakTable<EventHandler, EventHandler<object>>.CreateValueCallback callback)
		{
			EventHandler<object> eventHandler;
			if (table.FindEquivalentKeyUnsafe(key, out eventHandler) == null)
			{
				eventHandler = callback(key);
				table.Add(key, eventHandler);
			}
			return eventHandler;
		}
	}
}
