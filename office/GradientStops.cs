using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200013A RID: 314
	[TypeLibType(4288)]
	[Guid("000C03C0-0000-0000-C000-000000000046")]
	[ComImport]
	public interface GradientStops : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06000A93 RID: 2707
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06000A94 RID: 2708
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005BC RID: 1468
		[DispId(0)]
		GradientStop this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000A96 RID: 2710
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A97 RID: 2711
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000A98 RID: 2712
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([In] int Index = -1);

		// Token: 0x06000A99 RID: 2713
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert([ComAliasName("Microsoft.Office.Core.MsoRGBType")] [In] int RGB, [In] float Position, [In] float Transparency = 0f, [In] int Index = -1);

		// Token: 0x06000A9A RID: 2714
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert2([ComAliasName("Microsoft.Office.Core.MsoRGBType")] [In] int RGB, [In] float Position, [In] float Transparency = 0f, [In] int Index = -1, [In] float Brightness = 0f);
	}
}
