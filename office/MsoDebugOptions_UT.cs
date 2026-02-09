using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000FF RID: 255
	[DefaultMember("Name")]
	[Guid("000C038B-0000-0000-C000-000000000046")]
	[TypeLibType(4176)]
	[ComImport]
	public interface MsoDebugOptions_UT : _IMsoDispObj
	{
		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600092A RID: 2346
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600092B RID: 2347
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x0600092C RID: 2348
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x0600092D RID: 2349
		[DispId(1)]
		string CollectionName { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600092E RID: 2350
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MsoDebugOptions_UTRunResult Run();
	}
}
