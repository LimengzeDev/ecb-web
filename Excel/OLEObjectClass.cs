using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200030C RID: 780
	[ComSourceInterfaces("Excel.OLEObjectEvents\0\0")]
	[TypeLibType(2)]
	[Guid("00020818-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[ComImport]
	public class OLEObjectClass : _OLEObject, OLEObject, OLEObjectEvents_Event
	{
		// Token: 0x06003E77 RID: 15991
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern OLEObjectClass();

		// Token: 0x17001E91 RID: 7825
		// (get) Token: 0x06003E78 RID: 15992
		[DispId(-2147417964)]
		public virtual extern Application Application { [DispId(-2147417964)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E92 RID: 7826
		// (get) Token: 0x06003E79 RID: 15993
		[DispId(-2147417963)]
		public virtual extern XlCreator Creator { [DispId(-2147417963)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E93 RID: 7827
		// (get) Token: 0x06003E7A RID: 15994
		[DispId(-2147417962)]
		public virtual extern object Parent { [DispId(-2147417962)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E94 RID: 7828
		// (get) Token: 0x06003E7B RID: 15995
		[DispId(-2147417497)]
		public virtual extern Range BottomRightCell { [DispId(-2147417497)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003E7C RID: 15996
		[DispId(-2147417510)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object BringToFront();

		// Token: 0x06003E7D RID: 15997
		[DispId(-2147417561)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Copy();

		// Token: 0x06003E7E RID: 15998
		[DispId(-2147417899)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06003E7F RID: 15999
		[DispId(-2147417547)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Cut();

		// Token: 0x06003E80 RID: 16000
		[DispId(-2147417995)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Delete();

		// Token: 0x06003E81 RID: 16001
		[DispId(-2147417073)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Duplicate();

		// Token: 0x17001E95 RID: 7829
		// (get) Token: 0x06003E82 RID: 16002
		// (set) Token: 0x06003E83 RID: 16003
		[DispId(-2147417512)]
		public virtual extern bool Enabled { [DispId(-2147417512)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417512)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E96 RID: 7830
		// (get) Token: 0x06003E84 RID: 16004
		// (set) Token: 0x06003E85 RID: 16005
		[DispId(-2147417989)]
		public virtual extern double Height { [DispId(-2147417989)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417989)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E97 RID: 7831
		// (get) Token: 0x06003E86 RID: 16006
		[DispId(-2147417626)]
		public virtual extern int Index { [DispId(-2147417626)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E98 RID: 7832
		// (get) Token: 0x06003E87 RID: 16007
		// (set) Token: 0x06003E88 RID: 16008
		[DispId(-2147417985)]
		public virtual extern double Left { [DispId(-2147417985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E99 RID: 7833
		// (get) Token: 0x06003E89 RID: 16009
		// (set) Token: 0x06003E8A RID: 16010
		[DispId(-2147417843)]
		public virtual extern bool Locked { [DispId(-2147417843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E9A RID: 7834
		// (get) Token: 0x06003E8B RID: 16011
		// (set) Token: 0x06003E8C RID: 16012
		[DispId(-2147418002)]
		public virtual extern string Name { [DispId(-2147418002)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418002)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E9B RID: 7835
		// (get) Token: 0x06003E8D RID: 16013
		// (set) Token: 0x06003E8E RID: 16014
		[DispId(-2147417516)]
		public virtual extern string OnAction { [TypeLibFunc(64)] [DispId(-2147417516)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(-2147417516)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E9C RID: 7836
		// (get) Token: 0x06003E8F RID: 16015
		// (set) Token: 0x06003E90 RID: 16016
		[DispId(-2147417495)]
		public virtual extern object Placement { [DispId(-2147417495)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(-2147417495)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001E9D RID: 7837
		// (get) Token: 0x06003E91 RID: 16017
		// (set) Token: 0x06003E92 RID: 16018
		[DispId(-2147417494)]
		public virtual extern bool PrintObject { [DispId(-2147417494)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417494)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003E93 RID: 16019
		[DispId(-2147417877)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06003E94 RID: 16020
		[DispId(-2147417507)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object SendToBack();

		// Token: 0x17001E9E RID: 7838
		// (get) Token: 0x06003E95 RID: 16021
		// (set) Token: 0x06003E96 RID: 16022
		[DispId(-2147417986)]
		public virtual extern double Top { [DispId(-2147417986)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417986)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E9F RID: 7839
		// (get) Token: 0x06003E97 RID: 16023
		[DispId(-2147417492)]
		public virtual extern Range TopLeftCell { [DispId(-2147417492)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EA0 RID: 7840
		// (get) Token: 0x06003E98 RID: 16024
		// (set) Token: 0x06003E99 RID: 16025
		[DispId(-2147417554)]
		public virtual extern bool Visible { [DispId(-2147417554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EA1 RID: 7841
		// (get) Token: 0x06003E9A RID: 16026
		// (set) Token: 0x06003E9B RID: 16027
		[DispId(-2147417990)]
		public virtual extern double Width { [DispId(-2147417990)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417990)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EA2 RID: 7842
		// (get) Token: 0x06003E9C RID: 16028
		[DispId(-2147417490)]
		public virtual extern int ZOrder { [DispId(-2147417490)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001EA3 RID: 7843
		// (get) Token: 0x06003E9D RID: 16029
		[DispId(-2147416584)]
		public virtual extern ShapeRange ShapeRange { [DispId(-2147416584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EA4 RID: 7844
		// (get) Token: 0x06003E9E RID: 16030
		[DispId(-2147417984)]
		public virtual extern Border Border { [DispId(-2147417984)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EA5 RID: 7845
		// (get) Token: 0x06003E9F RID: 16031
		[DispId(-2147417983)]
		public virtual extern Interior Interior { [DispId(-2147417983)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EA6 RID: 7846
		// (get) Token: 0x06003EA0 RID: 16032
		// (set) Token: 0x06003EA1 RID: 16033
		[DispId(-2147418009)]
		public virtual extern bool Shadow { [DispId(-2147418009)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147418009)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003EA2 RID: 16034
		[DispId(-2147417808)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Activate();

		// Token: 0x17001EA7 RID: 7847
		// (get) Token: 0x06003EA3 RID: 16035
		// (set) Token: 0x06003EA4 RID: 16036
		[DispId(-2147416926)]
		public virtual extern bool AutoLoad { [DispId(-2147416926)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147416926)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EA8 RID: 7848
		// (get) Token: 0x06003EA5 RID: 16037
		// (set) Token: 0x06003EA6 RID: 16038
		[DispId(-2147417064)]
		public virtual extern bool AutoUpdate { [DispId(-2147417064)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417064)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EA9 RID: 7849
		// (get) Token: 0x06003EA7 RID: 16039
		[DispId(-2147417063)]
		public virtual extern object Object { [DispId(-2147417063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001EAA RID: 7850
		// (get) Token: 0x06003EA8 RID: 16040
		[DispId(-2147417058)]
		public virtual extern object OLEType { [DispId(-2147417058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001EAB RID: 7851
		// (get) Token: 0x06003EA9 RID: 16041
		// (set) Token: 0x06003EAA RID: 16042
		[DispId(-2147417391)]
		public virtual extern string SourceName { [DispId(-2147417391)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417391)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003EAB RID: 16043
		[DispId(-2147417432)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Update();

		// Token: 0x06003EAC RID: 16044
		[DispId(-2147417506)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Verb([In] XlOLEVerb Verb = XlOLEVerb.xlVerbPrimary);

		// Token: 0x17001EAC RID: 7852
		// (get) Token: 0x06003EAD RID: 16045
		// (set) Token: 0x06003EAE RID: 16046
		[DispId(-2147417054)]
		public virtual extern string LinkedCell { [DispId(-2147417054)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417054)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001EAD RID: 7853
		// (get) Token: 0x06003EAF RID: 16047
		// (set) Token: 0x06003EB0 RID: 16048
		[DispId(-2147417265)]
		public virtual extern string ListFillRange { [DispId(-2147417265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001EAE RID: 7854
		// (get) Token: 0x06003EB1 RID: 16049
		[DispId(-2147416589)]
		public virtual extern string progID { [DispId(-2147416589)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001EAF RID: 7855
		// (get) Token: 0x06003EB2 RID: 16050
		// (set) Token: 0x06003EB3 RID: 16051
		[DispId(-2147416259)]
		public virtual extern string AltHTML { [DispId(-2147416259)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147416259)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x140000A3 RID: 163
		// (add) Token: 0x06003EB4 RID: 16052
		// (remove) Token: 0x06003EB5 RID: 16053
		public virtual extern event OLEObjectEvents_GotFocusEventHandler GotFocus;

		// Token: 0x140000A4 RID: 164
		// (add) Token: 0x06003EB6 RID: 16054
		// (remove) Token: 0x06003EB7 RID: 16055
		public virtual extern event OLEObjectEvents_LostFocusEventHandler LostFocus;
	}
}
