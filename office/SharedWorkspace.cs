using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000F0 RID: 240
	[DefaultMember("Name")]
	[Guid("000C0385-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SharedWorkspace : _IMsoDispObj
	{
		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060008D6 RID: 2262
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060008D7 RID: 2263
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060008D8 RID: 2264
		// (set) Token: 0x060008D9 RID: 2265
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060008DA RID: 2266
		[DispId(1)]
		SharedWorkspaceMembers Members { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060008DB RID: 2267
		[DispId(2)]
		SharedWorkspaceTasks Tasks { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060008DC RID: 2268
		[DispId(3)]
		SharedWorkspaceFiles Files { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060008DD RID: 2269
		[DispId(4)]
		SharedWorkspaceFolders Folders { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060008DE RID: 2270
		[DispId(5)]
		SharedWorkspaceLinks Links { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060008DF RID: 2271
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x060008E0 RID: 2272
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateNew([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object URL, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x060008E1 RID: 2273
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060008E2 RID: 2274
		[DispId(9)]
		object Parent { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060008E3 RID: 2275
		[DispId(10)]
		string URL { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060008E4 RID: 2276
		[DispId(11)]
		bool Connected { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x060008E5 RID: 2277
		[DispId(12)]
		object LastRefreshed { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060008E6 RID: 2278
		// (set) Token: 0x060008E7 RID: 2279
		[DispId(13)]
		string SourceURL { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060008E8 RID: 2280
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveDocument();

		// Token: 0x060008E9 RID: 2281
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Disconnect();
	}
}
