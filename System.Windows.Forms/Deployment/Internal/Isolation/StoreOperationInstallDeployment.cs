using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Deployment.Internal.Isolation
{
	// Token: 0x02000054 RID: 84
	internal struct StoreOperationInstallDeployment
	{
		// Token: 0x0600018B RID: 395 RVA: 0x000071FD File Offset: 0x000053FD
		public StoreOperationInstallDeployment(IDefinitionAppId App, StoreApplicationReference reference)
		{
			this = new StoreOperationInstallDeployment(App, true, reference);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00007208 File Offset: 0x00005408
		[SecuritySafeCritical]
		public StoreOperationInstallDeployment(IDefinitionAppId App, bool UninstallOthers, StoreApplicationReference reference)
		{
			this.Size = (uint)Marshal.SizeOf(typeof(StoreOperationInstallDeployment));
			this.Flags = StoreOperationInstallDeployment.OpFlags.Nothing;
			this.Application = App;
			if (UninstallOthers)
			{
				this.Flags |= StoreOperationInstallDeployment.OpFlags.UninstallOthers;
			}
			this.Reference = reference.ToIntPtr();
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00007256 File Offset: 0x00005456
		[SecurityCritical]
		public void Destroy()
		{
			StoreApplicationReference.Destroy(this.Reference);
		}

		// Token: 0x04000162 RID: 354
		[MarshalAs(UnmanagedType.U4)]
		public uint Size;

		// Token: 0x04000163 RID: 355
		[MarshalAs(UnmanagedType.U4)]
		public StoreOperationInstallDeployment.OpFlags Flags;

		// Token: 0x04000164 RID: 356
		[MarshalAs(UnmanagedType.Interface)]
		public IDefinitionAppId Application;

		// Token: 0x04000165 RID: 357
		public IntPtr Reference;

		// Token: 0x02000520 RID: 1312
		[Flags]
		public enum OpFlags
		{
			// Token: 0x04003707 RID: 14087
			Nothing = 0,
			// Token: 0x04003708 RID: 14088
			UninstallOthers = 1
		}

		// Token: 0x02000521 RID: 1313
		public enum Disposition
		{
			// Token: 0x0400370A RID: 14090
			Failed,
			// Token: 0x0400370B RID: 14091
			AlreadyInstalled,
			// Token: 0x0400370C RID: 14092
			Installed
		}
	}
}
