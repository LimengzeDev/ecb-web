using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000174 RID: 372
	[TypeLibType(4112)]
	[Guid("00024437-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ILeaderLines
	{
		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06001A22 RID: 6690
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06001A23 RID: 6691
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06001A24 RID: 6692
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06001A25 RID: 6693
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A26 RID: 6694
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001A27 RID: 6695
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();
	}
}
