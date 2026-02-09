using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	// Token: 0x020005E1 RID: 1505
	[ComVisible(true)]
	public interface IComponentChangeService
	{
		// Token: 0x14000053 RID: 83
		// (add) Token: 0x060037C9 RID: 14281
		// (remove) Token: 0x060037CA RID: 14282
		event ComponentEventHandler ComponentAdded;

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x060037CB RID: 14283
		// (remove) Token: 0x060037CC RID: 14284
		event ComponentEventHandler ComponentAdding;

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x060037CD RID: 14285
		// (remove) Token: 0x060037CE RID: 14286
		event ComponentChangedEventHandler ComponentChanged;

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x060037CF RID: 14287
		// (remove) Token: 0x060037D0 RID: 14288
		event ComponentChangingEventHandler ComponentChanging;

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x060037D1 RID: 14289
		// (remove) Token: 0x060037D2 RID: 14290
		event ComponentEventHandler ComponentRemoved;

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x060037D3 RID: 14291
		// (remove) Token: 0x060037D4 RID: 14292
		event ComponentEventHandler ComponentRemoving;

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x060037D5 RID: 14293
		// (remove) Token: 0x060037D6 RID: 14294
		event ComponentRenameEventHandler ComponentRename;

		// Token: 0x060037D7 RID: 14295
		void OnComponentChanged(object component, MemberDescriptor member, object oldValue, object newValue);

		// Token: 0x060037D8 RID: 14296
		void OnComponentChanging(object component, MemberDescriptor member);
	}
}
