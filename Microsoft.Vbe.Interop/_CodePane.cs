using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200004F RID: 79
	[Guid("0002E176-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _CodePane
	{
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000199 RID: 409
		[DispId(1610743808)]
		CodePanes Collection { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600019A RID: 410
		[DispId(1610743809)]
		VBE VBE { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600019B RID: 411
		[DispId(1610743810)]
		Window Window { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600019C RID: 412
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetSelection(out int StartLine, out int StartColumn, out int EndLine, out int EndColumn);

		// Token: 0x0600019D RID: 413
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSelection([In] int StartLine, [In] int StartColumn, [In] int EndLine, [In] int EndColumn);

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600019E RID: 414
		// (set) Token: 0x0600019F RID: 415
		[DispId(1610743813)]
		int TopLine { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001A0 RID: 416
		[DispId(1610743815)]
		int CountOfVisibleLines { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001A1 RID: 417
		[DispId(1610743816)]
		CodeModule CodeModule { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060001A2 RID: 418
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Show();

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001A3 RID: 419
		[DispId(1610743818)]
		vbext_CodePaneview CodePaneView { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
