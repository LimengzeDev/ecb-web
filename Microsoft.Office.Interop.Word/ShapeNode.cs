using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000178 RID: 376
	[Guid("000209CD-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ShapeNode
	{
		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x0600131C RID: 4892
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x0600131D RID: 4893
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x0600131E RID: 4894
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x0600131F RID: 4895
		[DispId(100)]
		MsoEditingType EditingType { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06001320 RID: 4896
		[DispId(101)]
		object Points { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06001321 RID: 4897
		[DispId(102)]
		MsoSegmentType SegmentType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
