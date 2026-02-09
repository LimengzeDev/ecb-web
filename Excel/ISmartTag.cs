using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001A6 RID: 422
	[DefaultMember("_Default")]
	[Guid("00024460-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISmartTag
	{
		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06001DAB RID: 7595
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06001DAC RID: 7596
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06001DAD RID: 7597
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06001DAE RID: 7598
		[DispId(2212)]
		string DownloadURL { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06001DAF RID: 7599
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x06001DB0 RID: 7600
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x06001DB1 RID: 7601
		[DispId(2213)]
		string XML { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x06001DB2 RID: 7602
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001DB3 RID: 7603
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06001DB4 RID: 7604
		[DispId(2214)]
		SmartTagActions SmartTagActions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06001DB5 RID: 7605
		[DispId(2135)]
		CustomProperties Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
