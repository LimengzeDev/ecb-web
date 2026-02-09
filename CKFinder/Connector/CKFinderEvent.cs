using System;

namespace CKFinder.Connector
{
	// Token: 0x02000026 RID: 38
	public class CKFinderEvent
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000BB RID: 187 RVA: 0x00007844 File Offset: 0x00006844
		// (remove) Token: 0x060000BC RID: 188 RVA: 0x00007880 File Offset: 0x00006880
		public event CKFinderEvent.Hook BeforeExecuteCommand;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000BD RID: 189 RVA: 0x000078BC File Offset: 0x000068BC
		// (remove) Token: 0x060000BE RID: 190 RVA: 0x000078F8 File Offset: 0x000068F8
		public event CKFinderEvent.Hook AfterFileUpload;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060000BF RID: 191 RVA: 0x00007934 File Offset: 0x00006934
		// (remove) Token: 0x060000C0 RID: 192 RVA: 0x00007970 File Offset: 0x00006970
		public event CKFinderEvent.Hook InitCommand;

		// Token: 0x060000C1 RID: 193 RVA: 0x000079AC File Offset: 0x000069AC
		public void ActivateEvent(CKFinderEvent.Hooks hook, params object[] paramlist)
		{
			switch (hook)
			{
			case CKFinderEvent.Hooks.AfterFileUpload:
				if (this.AfterFileUpload != null)
				{
					this.AfterFileUpload(this, new CKFinderEventArgs(paramlist));
				}
				break;
			case CKFinderEvent.Hooks.BeforeExecuteCommand:
				if (this.BeforeExecuteCommand != null)
				{
					this.BeforeExecuteCommand(this, new CKFinderEventArgs(paramlist));
				}
				break;
			case CKFinderEvent.Hooks.InitCommand:
				if (this.InitCommand != null)
				{
					this.InitCommand(this, new CKFinderEventArgs(paramlist));
				}
				break;
			}
		}

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x060000C4 RID: 196
		public delegate void Hook(object sender, CKFinderEventArgs e);

		// Token: 0x02000028 RID: 40
		public enum Hooks
		{
			// Token: 0x0400007B RID: 123
			AfterFileUpload,
			// Token: 0x0400007C RID: 124
			BeforeExecuteCommand,
			// Token: 0x0400007D RID: 125
			InitCommand
		}
	}
}
