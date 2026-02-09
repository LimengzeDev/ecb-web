using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E8 RID: 232
	[TypeLibType(4288)]
	[DefaultMember("Title")]
	[Guid("000C0379-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SharedWorkspaceTask : _IMsoDispObj
	{
		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000884 RID: 2180
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000885 RID: 2181
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000886 RID: 2182
		// (set) Token: 0x06000887 RID: 2183
		[DispId(0)]
		[IndexerName("Title")]
		string Title { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000888 RID: 2184
		// (set) Token: 0x06000889 RID: 2185
		[DispId(1)]
		string AssignedTo { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x0600088A RID: 2186
		// (set) Token: 0x0600088B RID: 2187
		[DispId(2)]
		MsoSharedWorkspaceTaskStatus Status { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x0600088C RID: 2188
		// (set) Token: 0x0600088D RID: 2189
		[DispId(3)]
		MsoSharedWorkspaceTaskPriority Priority { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600088E RID: 2190
		// (set) Token: 0x0600088F RID: 2191
		[DispId(4)]
		string Description { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000890 RID: 2192
		// (set) Token: 0x06000891 RID: 2193
		[DispId(5)]
		object DueDate { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000892 RID: 2194
		[DispId(6)]
		string CreatedBy { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000893 RID: 2195
		[DispId(7)]
		object CreatedDate { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000894 RID: 2196
		[DispId(8)]
		string ModifiedBy { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000895 RID: 2197
		[DispId(9)]
		object ModifiedDate { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000896 RID: 2198
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save();

		// Token: 0x06000897 RID: 2199
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000898 RID: 2200
		[DispId(12)]
		object Parent { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
