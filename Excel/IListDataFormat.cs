using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001C3 RID: 451
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[Guid("0002447D-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IListDataFormat
	{
		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06001EC7 RID: 7879
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06001EC8 RID: 7880
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06001EC9 RID: 7881
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06001ECA RID: 7882
		[DispId(0)]
		[IndexerName("_Default")]
		XlListDataType _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06001ECB RID: 7883
		[DispId(2348)]
		object Choices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06001ECC RID: 7884
		[DispId(2349)]
		int DecimalPlaces { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06001ECD RID: 7885
		[DispId(2350)]
		object DefaultValue { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06001ECE RID: 7886
		[DispId(2351)]
		bool IsPercent { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06001ECF RID: 7887
		[DispId(2352)]
		int lcid { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06001ED0 RID: 7888
		[DispId(2353)]
		int MaxCharacters { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06001ED1 RID: 7889
		[DispId(2354)]
		object MaxNumber { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06001ED2 RID: 7890
		[DispId(2355)]
		object MinNumber { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06001ED3 RID: 7891
		[DispId(2356)]
		bool Required { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06001ED4 RID: 7892
		[DispId(108)]
		XlListDataType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06001ED5 RID: 7893
		[DispId(296)]
		bool ReadOnly { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06001ED6 RID: 7894
		[DispId(2357)]
		bool AllowFillIn { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
