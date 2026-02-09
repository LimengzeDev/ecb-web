using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	// Token: 0x020005F0 RID: 1520
	[ComVisible(true)]
	public interface IMenuCommandService
	{
		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06003826 RID: 14374
		DesignerVerbCollection Verbs { get; }

		// Token: 0x06003827 RID: 14375
		void AddCommand(MenuCommand command);

		// Token: 0x06003828 RID: 14376
		void AddVerb(DesignerVerb verb);

		// Token: 0x06003829 RID: 14377
		MenuCommand FindCommand(CommandID commandID);

		// Token: 0x0600382A RID: 14378
		bool GlobalInvoke(CommandID commandID);

		// Token: 0x0600382B RID: 14379
		void RemoveCommand(MenuCommand command);

		// Token: 0x0600382C RID: 14380
		void RemoveVerb(DesignerVerb verb);

		// Token: 0x0600382D RID: 14381
		void ShowContextMenu(CommandID menuID, int x, int y);
	}
}
