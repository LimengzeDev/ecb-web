using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000071 RID: 113
	[DefaultMember("Item")]
	[Guid("000C0330-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface BalloonLabel : _IMsoDispObj
	{
		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060004AB RID: 1195
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060004AC RID: 1196
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060004AD RID: 1197
		[DispId(0)]
		string Item { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060004AE RID: 1198
		[DispId(1610809345)]
		string Name { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060004AF RID: 1199
		[DispId(1610809346)]
		object Parent { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060004B1 RID: 1201
		// (set) Token: 0x060004B0 RID: 1200
		[DispId(1610809347)]
		string Text { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
