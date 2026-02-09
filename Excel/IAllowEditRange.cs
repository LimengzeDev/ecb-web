using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001B1 RID: 433
	[Guid("0002446B-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAllowEditRange
	{
		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06001E11 RID: 7697
		// (set) Token: 0x06001E12 RID: 7698
		[DispId(199)]
		string Title { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06001E13 RID: 7699
		// (set) Token: 0x06001E14 RID: 7700
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x06001E15 RID: 7701
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangePassword([MarshalAs(UnmanagedType.BStr)] [In] string Password);

		// Token: 0x06001E16 RID: 7702
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001E17 RID: 7703
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06001E18 RID: 7704
		[DispId(2238)]
		UserAccessList Users { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
