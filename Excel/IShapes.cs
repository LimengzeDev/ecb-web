using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000181 RID: 385
	[Guid("0002443A-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IShapes : IEnumerable
	{
		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06001B34 RID: 6964
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06001B35 RID: 6965
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06001B36 RID: 6966
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06001B37 RID: 6967
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001B38 RID: 6968
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001B39 RID: 6969
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001B3A RID: 6970
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001B3B RID: 6971
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCallout([In] MsoCalloutType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06001B3C RID: 6972
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddConnector([In] MsoConnectorType Type, [In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY);

		// Token: 0x06001B3D RID: 6973
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCurve([MarshalAs(UnmanagedType.Struct)] [In] object SafeArrayOfPoints);

		// Token: 0x06001B3E RID: 6974
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLabel([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06001B3F RID: 6975
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLine([In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY);

		// Token: 0x06001B40 RID: 6976
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPicture([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [In] MsoTriState LinkToFile, [In] MsoTriState SaveWithDocument, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06001B41 RID: 6977
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPolyline([MarshalAs(UnmanagedType.Struct)] [In] object SafeArrayOfPoints);

		// Token: 0x06001B42 RID: 6978
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddShape([In] MsoAutoShapeType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06001B43 RID: 6979
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextEffect([In] MsoPresetTextEffect PresetTextEffect, [MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string FontName, [In] float FontSize, [In] MsoTriState FontBold, [In] MsoTriState FontItalic, [In] float Left, [In] float Top);

		// Token: 0x06001B44 RID: 6980
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextbox([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06001B45 RID: 6981
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FreeformBuilder BuildFreeform([In] MsoEditingType EditingType, [In] float X1, [In] float Y1);

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06001B46 RID: 6982
		[DispId(197)]
		ShapeRange Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001B47 RID: 6983
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();

		// Token: 0x06001B48 RID: 6984
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddFormControl([In] XlFormControl Type, [In] int Left, [In] int Top, [In] int Width, [In] int Height);

		// Token: 0x06001B49 RID: 6985
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddOLEObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Height);

		// Token: 0x06001B4A RID: 6986
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddDiagram([In] MsoDiagramType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06001B4B RID: 6987
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCanvas([In] float Left, [In] float Top, [In] float Width, [In] float Height);
	}
}
