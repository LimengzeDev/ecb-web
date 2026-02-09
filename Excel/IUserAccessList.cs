using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001B2 RID: 434
	[Guid("0002446C-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IUserAccessList : IEnumerable
	{
		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06001E19 RID: 7705
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06001E1A RID: 7706
		[DispId(170)]
		UserAccess Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001E1B RID: 7707
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		UserAccess Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] bool AllowEdit);

		// Token: 0x06001E1C RID: 7708
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteAll();

		// Token: 0x17000F12 RID: 3858
		[DispId(0)]
		[IndexerName("_Default")]
		UserAccess this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001E1E RID: 7710
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
