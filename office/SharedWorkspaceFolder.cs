using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000EC RID: 236
	[DefaultMember("FolderName")]
	[Guid("000C037D-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SharedWorkspaceFolder : _IMsoDispObj
	{
		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060008B2 RID: 2226
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060008B3 RID: 2227
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060008B4 RID: 2228
		[DispId(0)]
		[IndexerName("FolderName")]
		string FolderName { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060008B5 RID: 2229
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DeleteEventIfFolderContainsFiles);

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060008B6 RID: 2230
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
