using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200025E RID: 606
	[Guid("FE0971F0-5E60-4985-BCDA-95CB0B8E0308")]
	[TypeLibType(4288)]
	[ComImport]
	public interface XMLSchemaReference
	{
		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06001B78 RID: 7032
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06001B79 RID: 7033
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06001B7A RID: 7034
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06001B7B RID: 7035
		[DispId(2)]
		string NamespaceURI { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06001B7C RID: 7036
		[DispId(3)]
		string Location { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001B7D RID: 7037
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001B7E RID: 7038
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reload();
	}
}
