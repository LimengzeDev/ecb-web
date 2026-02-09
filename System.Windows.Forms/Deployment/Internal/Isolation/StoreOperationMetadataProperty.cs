using System;
using System.Runtime.InteropServices;

namespace System.Deployment.Internal.Isolation
{
	// Token: 0x02000056 RID: 86
	internal struct StoreOperationMetadataProperty
	{
		// Token: 0x06000190 RID: 400 RVA: 0x000072A2 File Offset: 0x000054A2
		public StoreOperationMetadataProperty(Guid PropertySet, string Name)
		{
			this = new StoreOperationMetadataProperty(PropertySet, Name, null);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000072AD File Offset: 0x000054AD
		public StoreOperationMetadataProperty(Guid PropertySet, string Name, string Value)
		{
			this.GuidPropertySet = PropertySet;
			this.Name = Name;
			this.Value = Value;
			this.ValueSize = ((Value != null) ? new IntPtr((Value.Length + 1) * 2) : IntPtr.Zero);
		}

		// Token: 0x0400016A RID: 362
		public Guid GuidPropertySet;

		// Token: 0x0400016B RID: 363
		[MarshalAs(UnmanagedType.LPWStr)]
		public string Name;

		// Token: 0x0400016C RID: 364
		[MarshalAs(UnmanagedType.SysUInt)]
		public IntPtr ValueSize;

		// Token: 0x0400016D RID: 365
		[MarshalAs(UnmanagedType.LPWStr)]
		public string Value;
	}
}
