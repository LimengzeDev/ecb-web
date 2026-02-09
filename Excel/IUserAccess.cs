using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001B3 RID: 435
	[Guid("0002446D-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IUserAccess
	{
		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06001E1F RID: 7711
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06001E20 RID: 7712
		// (set) Token: 0x06001E21 RID: 7713
		[DispId(2020)]
		bool AllowEdit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001E22 RID: 7714
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
