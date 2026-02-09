using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200017C RID: 380
	[TypeLibType(4112)]
	[Guid("000208CD-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ILegend
	{
		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06001A9A RID: 6810
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06001A9B RID: 6811
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06001A9C RID: 6812
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06001A9D RID: 6813
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001A9E RID: 6814
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06001A9F RID: 6815
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001AA0 RID: 6816
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x06001AA1 RID: 6817
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001AA2 RID: 6818
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object LegendEntries([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x06001AA3 RID: 6819
		// (set) Token: 0x06001AA4 RID: 6820
		[DispId(133)]
		XlLegendPosition Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06001AA5 RID: 6821
		// (set) Token: 0x06001AA6 RID: 6822
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001AA7 RID: 6823
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06001AA8 RID: 6824
		// (set) Token: 0x06001AA9 RID: 6825
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06001AAA RID: 6826
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06001AAB RID: 6827
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06001AAC RID: 6828
		// (set) Token: 0x06001AAD RID: 6829
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06001AAE RID: 6830
		// (set) Token: 0x06001AAF RID: 6831
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06001AB0 RID: 6832
		// (set) Token: 0x06001AB1 RID: 6833
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06001AB2 RID: 6834
		// (set) Token: 0x06001AB3 RID: 6835
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
