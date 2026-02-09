using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Deployment.Internal.Isolation
{
	// Token: 0x0200004F RID: 79
	internal struct StoreOperationStageComponent
	{
		// Token: 0x0600017D RID: 381 RVA: 0x0000704A File Offset: 0x0000524A
		public void Destroy()
		{
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000704C File Offset: 0x0000524C
		public StoreOperationStageComponent(IDefinitionAppId app, string Manifest)
		{
			this = new StoreOperationStageComponent(app, null, Manifest);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00007057 File Offset: 0x00005257
		[SecuritySafeCritical]
		public StoreOperationStageComponent(IDefinitionAppId app, IDefinitionIdentity comp, string Manifest)
		{
			this.Size = (uint)Marshal.SizeOf(typeof(StoreOperationStageComponent));
			this.Flags = StoreOperationStageComponent.OpFlags.Nothing;
			this.Application = app;
			this.Component = comp;
			this.ManifestPath = Manifest;
		}

		// Token: 0x04000149 RID: 329
		[MarshalAs(UnmanagedType.U4)]
		public uint Size;

		// Token: 0x0400014A RID: 330
		[MarshalAs(UnmanagedType.U4)]
		public StoreOperationStageComponent.OpFlags Flags;

		// Token: 0x0400014B RID: 331
		[MarshalAs(UnmanagedType.Interface)]
		public IDefinitionAppId Application;

		// Token: 0x0400014C RID: 332
		[MarshalAs(UnmanagedType.Interface)]
		public IDefinitionIdentity Component;

		// Token: 0x0400014D RID: 333
		[MarshalAs(UnmanagedType.LPWStr)]
		public string ManifestPath;

		// Token: 0x02000517 RID: 1303
		[Flags]
		public enum OpFlags
		{
			// Token: 0x040036EC RID: 14060
			Nothing = 0
		}

		// Token: 0x02000518 RID: 1304
		public enum Disposition
		{
			// Token: 0x040036EE RID: 14062
			Failed,
			// Token: 0x040036EF RID: 14063
			Installed,
			// Token: 0x040036F0 RID: 14064
			Refreshed,
			// Token: 0x040036F1 RID: 14065
			AlreadyInstalled
		}
	}
}
