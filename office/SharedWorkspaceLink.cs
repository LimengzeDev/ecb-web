using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000EE RID: 238
	[DefaultMember("URL")]
	[Guid("000C037F-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SharedWorkspaceLink : _IMsoDispObj
	{
		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060008BF RID: 2239
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060008C0 RID: 2240
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060008C1 RID: 2241
		// (set) Token: 0x060008C2 RID: 2242
		[DispId(0)]
		[IndexerName("URL")]
		string URL { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060008C3 RID: 2243
		// (set) Token: 0x060008C4 RID: 2244
		[DispId(1)]
		string Description { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060008C5 RID: 2245
		// (set) Token: 0x060008C6 RID: 2246
		[DispId(2)]
		string Notes { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060008C7 RID: 2247
		[DispId(3)]
		string CreatedBy { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060008C8 RID: 2248
		[DispId(4)]
		object CreatedDate { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060008C9 RID: 2249
		[DispId(5)]
		string ModifiedBy { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060008CA RID: 2250
		[DispId(6)]
		object ModifiedDate { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060008CB RID: 2251
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save();

		// Token: 0x060008CC RID: 2252
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060008CD RID: 2253
		[DispId(9)]
		object Parent { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
