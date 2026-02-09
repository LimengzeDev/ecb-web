using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200019B RID: 411
	[Guid("00024455-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface ICalculatedMember
	{
		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06001D27 RID: 7463
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06001D28 RID: 7464
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06001D29 RID: 7465
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06001D2A RID: 7466
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06001D2B RID: 7467
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06001D2C RID: 7468
		[DispId(721)]
		string SourceName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06001D2D RID: 7469
		[DispId(2187)]
		int SolveOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06001D2E RID: 7470
		[DispId(2188)]
		bool IsValid { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06001D2F RID: 7471
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001D30 RID: 7472
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06001D31 RID: 7473
		[DispId(108)]
		XlCalculatedMemberType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
