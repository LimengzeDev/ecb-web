using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000CE RID: 206
	[Guid("000C0371-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[DefaultMember("Item")]
	[ComImport]
	public interface CanvasShapes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x0600076E RID: 1902
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x0600076F RID: 1903
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000770 RID: 1904
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000771 RID: 1905
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000772 RID: 1906
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000773 RID: 1907
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000774 RID: 1908
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCallout([In] MsoCalloutType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06000775 RID: 1909
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddConnector([In] MsoConnectorType Type, [In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY);

		// Token: 0x06000776 RID: 1910
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCurve([MarshalAs(UnmanagedType.Struct)] [In] object SafeArrayOfPoints);

		// Token: 0x06000777 RID: 1911
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLabel([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06000778 RID: 1912
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLine([In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY);

		// Token: 0x06000779 RID: 1913
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPicture([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [In] MsoTriState LinkToFile, [In] MsoTriState SaveWithDocument, [In] float Left, [In] float Top, [In] float Width = -1f, [In] float Height = -1f);

		// Token: 0x0600077A RID: 1914
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPolyline([MarshalAs(UnmanagedType.Struct)] [In] object SafeArrayOfPoints);

		// Token: 0x0600077B RID: 1915
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddShape([In] MsoAutoShapeType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x0600077C RID: 1916
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextEffect([In] MsoPresetTextEffect PresetTextEffect, [MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string FontName, [In] float FontSize, [In] MsoTriState FontBold, [In] MsoTriState FontItalic, [In] float Left, [In] float Top);

		// Token: 0x0600077D RID: 1917
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextbox([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x0600077E RID: 1918
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FreeformBuilder BuildFreeform([In] MsoEditingType EditingType, [In] float X1, [In] float Y1);

		// Token: 0x0600077F RID: 1919
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Range([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000780 RID: 1920
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000781 RID: 1921
		[DispId(100)]
		Shape Background { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
