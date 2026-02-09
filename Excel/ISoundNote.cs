using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200010C RID: 268
	[Guid("0002087B-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISoundNote
	{
		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000A89 RID: 2697
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000A8A RID: 2698
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000A8B RID: 2699
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000A8C RID: 2700
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06000A8D RID: 2701
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Import([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x06000A8E RID: 2702
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Play();

		// Token: 0x06000A8F RID: 2703
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Record();
	}
}
