using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	// Token: 0x020005E7 RID: 1511
	[ComVisible(true)]
	public interface IDesignerHost : IServiceContainer, IServiceProvider
	{
		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x060037F0 RID: 14320
		bool Loading { get; }

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x060037F1 RID: 14321
		bool InTransaction { get; }

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x060037F2 RID: 14322
		IContainer Container { get; }

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x060037F3 RID: 14323
		IComponent RootComponent { get; }

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x060037F4 RID: 14324
		string RootComponentClassName { get; }

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x060037F5 RID: 14325
		string TransactionDescription { get; }

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x060037F6 RID: 14326
		// (remove) Token: 0x060037F7 RID: 14327
		event EventHandler Activated;

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x060037F8 RID: 14328
		// (remove) Token: 0x060037F9 RID: 14329
		event EventHandler Deactivated;

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x060037FA RID: 14330
		// (remove) Token: 0x060037FB RID: 14331
		event EventHandler LoadComplete;

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x060037FC RID: 14332
		// (remove) Token: 0x060037FD RID: 14333
		event DesignerTransactionCloseEventHandler TransactionClosed;

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x060037FE RID: 14334
		// (remove) Token: 0x060037FF RID: 14335
		event DesignerTransactionCloseEventHandler TransactionClosing;

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x06003800 RID: 14336
		// (remove) Token: 0x06003801 RID: 14337
		event EventHandler TransactionOpened;

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x06003802 RID: 14338
		// (remove) Token: 0x06003803 RID: 14339
		event EventHandler TransactionOpening;

		// Token: 0x06003804 RID: 14340
		void Activate();

		// Token: 0x06003805 RID: 14341
		IComponent CreateComponent(Type componentClass);

		// Token: 0x06003806 RID: 14342
		IComponent CreateComponent(Type componentClass, string name);

		// Token: 0x06003807 RID: 14343
		DesignerTransaction CreateTransaction();

		// Token: 0x06003808 RID: 14344
		DesignerTransaction CreateTransaction(string description);

		// Token: 0x06003809 RID: 14345
		void DestroyComponent(IComponent component);

		// Token: 0x0600380A RID: 14346
		IDesigner GetDesigner(IComponent component);

		// Token: 0x0600380B RID: 14347
		Type GetType(string typeName);
	}
}
