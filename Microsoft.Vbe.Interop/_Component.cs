using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000038 RID: 56
	[Guid("0002E163-0000-0000-C000-000000000046")]
	[TypeLibType(4176)]
	[ComImport]
	public interface _Component
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000FC RID: 252
		[DispId(1)]
		Application Application { [TypeLibFunc(64)] [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000FD RID: 253
		[DispId(2)]
		Components Parent { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060000FE RID: 254
		// (set) Token: 0x060000FF RID: 255
		[DispId(10)]
		bool IsDirty { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000100 RID: 256
		// (set) Token: 0x06000101 RID: 257
		[DispId(48)]
		string Name { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
