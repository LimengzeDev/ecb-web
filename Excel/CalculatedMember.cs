using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200027E RID: 638
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("00024455-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface CalculatedMember
	{
		// Token: 0x17001B4A RID: 6986
		// (get) Token: 0x060036B4 RID: 14004
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B4B RID: 6987
		// (get) Token: 0x060036B5 RID: 14005
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B4C RID: 6988
		// (get) Token: 0x060036B6 RID: 14006
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B4D RID: 6989
		// (get) Token: 0x060036B7 RID: 14007
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001B4E RID: 6990
		// (get) Token: 0x060036B8 RID: 14008
		[DispId(261)]
		string Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001B4F RID: 6991
		// (get) Token: 0x060036B9 RID: 14009
		[DispId(721)]
		string SourceName { [DispId(721)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001B50 RID: 6992
		// (get) Token: 0x060036BA RID: 14010
		[DispId(2187)]
		int SolveOrder { [DispId(2187)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B51 RID: 6993
		// (get) Token: 0x060036BB RID: 14011
		[DispId(2188)]
		bool IsValid { [DispId(2188)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B52 RID: 6994
		// (get) Token: 0x060036BC RID: 14012
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060036BD RID: 14013
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001B53 RID: 6995
		// (get) Token: 0x060036BE RID: 14014
		[DispId(108)]
		XlCalculatedMemberType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
