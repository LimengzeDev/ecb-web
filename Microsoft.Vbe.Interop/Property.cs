using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200003F RID: 63
	[Guid("0002E18C-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[DefaultMember("Value")]
	[ComImport]
	public interface Property
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000133 RID: 307
		// (set) Token: 0x06000134 RID: 308
		[DispId(0)]
		[IndexerName("Value")]
		object Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000135 RID: 309
		// (set) Token: 0x06000136 RID: 310
		[DispId(3)]
		object IndexedValue { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000137 RID: 311
		[DispId(4)]
		short NumIndices { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000138 RID: 312
		[DispId(1)]
		Application Application { [DispId(1)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000139 RID: 313
		[DispId(2)]
		Properties Parent { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600013A RID: 314
		[DispId(40)]
		string Name { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600013B RID: 315
		[DispId(41)]
		VBE VBE { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600013C RID: 316
		[DispId(42)]
		Properties Collection { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600013D RID: 317
		// (set) Token: 0x0600013E RID: 318
		[DispId(45)]
		object Object { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IUnknown)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IUnknown)] [param: In] set; }
	}
}
