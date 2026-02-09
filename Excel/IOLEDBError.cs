using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200018C RID: 396
	[Guid("00024445-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IOLEDBError
	{
		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06001C1E RID: 7198
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06001C1F RID: 7199
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06001C20 RID: 7200
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06001C21 RID: 7201
		[DispId(1603)]
		string SqlState { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06001C22 RID: 7202
		[DispId(1490)]
		string ErrorString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06001C23 RID: 7203
		[DispId(1897)]
		int Native { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06001C24 RID: 7204
		[DispId(451)]
		int Number { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06001C25 RID: 7205
		[DispId(1898)]
		int Stage { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
