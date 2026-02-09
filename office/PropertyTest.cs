using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000084 RID: 132
	[DefaultMember("Name")]
	[Guid("000C0333-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface PropertyTest : _IMsoDispObj
	{
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000540 RID: 1344
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000541 RID: 1345
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000542 RID: 1346
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000543 RID: 1347
		[DispId(2)]
		MsoCondition Condition { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000544 RID: 1348
		[DispId(3)]
		object Value { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000545 RID: 1349
		[DispId(4)]
		object SecondValue { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000546 RID: 1350
		[DispId(5)]
		MsoConnector Connector { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
