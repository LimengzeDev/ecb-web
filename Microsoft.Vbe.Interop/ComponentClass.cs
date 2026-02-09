using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000039 RID: 57
	[ClassInterface(0)]
	[Guid("BE39F3D8-1B13-11D0-887F-00A0C90F2744")]
	[TypeLibType(18)]
	[ComImport]
	public class ComponentClass : _Component, Component
	{
		// Token: 0x06000102 RID: 258
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ComponentClass();

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000103 RID: 259
		[DispId(1)]
		public virtual extern Application Application { [TypeLibFunc(64)] [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000104 RID: 260
		[DispId(2)]
		public virtual extern Components Parent { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000105 RID: 261
		// (set) Token: 0x06000106 RID: 262
		[DispId(10)]
		public virtual extern bool IsDirty { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000107 RID: 263
		// (set) Token: 0x06000108 RID: 264
		[DispId(48)]
		public virtual extern string Name { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
