using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x02000133 RID: 307
	[StructLayout(LayoutKind.Sequential)]
	internal class SecurityBufferDescriptor
	{
		// Token: 0x06000B41 RID: 2881 RVA: 0x0003DD1E File Offset: 0x0003BF1E
		public SecurityBufferDescriptor(int count)
		{
			this.Version = 0;
			this.Count = count;
			this.UnmanagedPointer = null;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0003DD3C File Offset: 0x0003BF3C
		[Conditional("TRAVE")]
		internal void DebugDump()
		{
		}

		// Token: 0x04001038 RID: 4152
		public readonly int Version;

		// Token: 0x04001039 RID: 4153
		public readonly int Count;

		// Token: 0x0400103A RID: 4154
		public unsafe void* UnmanagedPointer;
	}
}
