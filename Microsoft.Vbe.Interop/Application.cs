using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000002 RID: 2
	[TypeLibType(4176)]
	[Guid("0002E158-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Application
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1
		[DispId(100)]
		string Version { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
