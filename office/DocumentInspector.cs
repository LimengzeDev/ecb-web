using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000109 RID: 265
	[Guid("000C0393-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[ComImport]
	public interface DocumentInspector : _IMsoDispObj
	{
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000965 RID: 2405
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000966 RID: 2406
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000967 RID: 2407
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000968 RID: 2408
		[DispId(1)]
		string Description { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000969 RID: 2409
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Inspect(out MsoDocInspectorStatus Status, [MarshalAs(UnmanagedType.BStr)] out string Results);

		// Token: 0x0600096A RID: 2410
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Fix(out MsoDocInspectorStatus Status, [MarshalAs(UnmanagedType.BStr)] out string Results);

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x0600096B RID: 2411
		[DispId(4)]
		object Parent { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
