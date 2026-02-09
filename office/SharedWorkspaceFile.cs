using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000EA RID: 234
	[DefaultMember("URL")]
	[Guid("000C037B-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SharedWorkspaceFile : _IMsoDispObj
	{
		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x060008A1 RID: 2209
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x060008A2 RID: 2210
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x060008A3 RID: 2211
		[DispId(0)]
		[IndexerName("URL")]
		string URL { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060008A4 RID: 2212
		[DispId(1)]
		string CreatedBy { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060008A5 RID: 2213
		[DispId(2)]
		object CreatedDate { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060008A6 RID: 2214
		[DispId(3)]
		string ModifiedBy { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060008A7 RID: 2215
		[DispId(4)]
		object ModifiedDate { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060008A8 RID: 2216
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060008A9 RID: 2217
		[DispId(6)]
		object Parent { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
