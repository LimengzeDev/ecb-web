using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200006F RID: 111
	[Guid("000C0328-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[TypeLibType(4304)]
	[ComImport]
	public interface BalloonCheckbox : _IMsoDispObj
	{
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600049A RID: 1178
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600049B RID: 1179
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x0600049C RID: 1180
		[DispId(0)]
		string Item { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600049D RID: 1181
		[DispId(1610809345)]
		string Name { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600049E RID: 1182
		[DispId(1610809346)]
		object Parent { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060004A0 RID: 1184
		// (set) Token: 0x0600049F RID: 1183
		[DispId(1610809347)]
		bool Checked { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060004A2 RID: 1186
		// (set) Token: 0x060004A1 RID: 1185
		[DispId(1610809349)]
		string Text { [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
