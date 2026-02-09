using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000056 RID: 86
	[ComSourceInterfaces("Microsoft.Vbe.Interop._dispReferences_Events\0\0")]
	[TypeLibType(2)]
	[DefaultMember("Item")]
	[Guid("0002E17C-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[ComImport]
	public class ReferencesClass : _References, References, _dispReferences_Events_Event, IEnumerable
	{
		// Token: 0x060001C5 RID: 453
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ReferencesClass();

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060001C6 RID: 454
		[DispId(1610743808)]
		public virtual extern VBProject Parent { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060001C7 RID: 455
		[DispId(1610743809)]
		public virtual extern VBE VBE { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060001C8 RID: 456
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Reference Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060001C9 RID: 457
		[DispId(1610743811)]
		public virtual extern int Count { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060001CA RID: 458
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x060001CB RID: 459
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Reference AddFromGuid([MarshalAs(UnmanagedType.BStr)] [In] string Guid, [In] int Major, [In] int Minor);

		// Token: 0x060001CC RID: 460
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Reference AddFromFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x060001CD RID: 461
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove([MarshalAs(UnmanagedType.Interface)] [In] Reference Reference);

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060001CE RID: 462
		// (remove) Token: 0x060001CF RID: 463
		public virtual extern event _dispReferences_Events_ItemAddedEventHandler ItemAdded;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060001D0 RID: 464
		// (remove) Token: 0x060001D1 RID: 465
		public virtual extern event _dispReferences_Events_ItemRemovedEventHandler ItemRemoved;
	}
}
