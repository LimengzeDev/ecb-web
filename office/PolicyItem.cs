using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000106 RID: 262
	[Guid("000C0391-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Id")]
	[ComImport]
	public interface PolicyItem : _IMsoDispObj
	{
		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000954 RID: 2388
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000955 RID: 2389
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000956 RID: 2390
		[DispId(0)]
		[IndexerName("Id")]
		string Id { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000957 RID: 2391
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000958 RID: 2392
		[DispId(2)]
		string Description { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000959 RID: 2393
		[DispId(3)]
		string Data { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x0600095A RID: 2394
		[DispId(4)]
		object Parent { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
