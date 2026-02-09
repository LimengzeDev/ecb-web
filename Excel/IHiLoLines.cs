using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000171 RID: 369
	[TypeLibType(4112)]
	[Guid("000208C2-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IHiLoLines
	{
		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06001A0D RID: 6669
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06001A0E RID: 6670
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06001A0F RID: 6671
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06001A10 RID: 6672
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001A11 RID: 6673
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06001A12 RID: 6674
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A13 RID: 6675
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();
	}
}
