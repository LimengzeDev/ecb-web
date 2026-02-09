using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000054 RID: 84
	[Guid("0002E17E-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Reference
	{
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060001B8 RID: 440
		[DispId(1610743808)]
		References Collection { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060001B9 RID: 441
		[DispId(1610743809)]
		VBE VBE { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060001BA RID: 442
		[DispId(1610743810)]
		string Name { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060001BB RID: 443
		[DispId(1610743811)]
		string Guid { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060001BC RID: 444
		[DispId(1610743812)]
		int Major { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060001BD RID: 445
		[DispId(1610743813)]
		int Minor { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060001BE RID: 446
		[DispId(1610743814)]
		string FullPath { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060001BF RID: 447
		[DispId(1610743815)]
		bool BuiltIn { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060001C0 RID: 448
		[DispId(1610743816)]
		bool IsBroken { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060001C1 RID: 449
		[DispId(1610743817)]
		vbext_RefKind Type { [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060001C2 RID: 450
		[DispId(1610743818)]
		string Description { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
