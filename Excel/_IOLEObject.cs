using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000131 RID: 305
	[Guid("000208A2-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface _IOLEObject
	{
		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001276 RID: 4726
		[DispId(-2147417964)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001277 RID: 4727
		[DispId(-2147417963)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001278 RID: 4728
		[DispId(-2147417962)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001279 RID: 4729
		[DispId(-2147417497)]
		Range BottomRightCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600127A RID: 4730
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x0600127B RID: 4731
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x0600127C RID: 4732
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x0600127D RID: 4733
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x0600127E RID: 4734
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x0600127F RID: 4735
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001280 RID: 4736
		// (set) Token: 0x06001281 RID: 4737
		[DispId(-2147417512)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001282 RID: 4738
		// (set) Token: 0x06001283 RID: 4739
		[DispId(-2147417989)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06001284 RID: 4740
		[DispId(-2147417626)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06001285 RID: 4741
		// (set) Token: 0x06001286 RID: 4742
		[DispId(-2147417985)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06001287 RID: 4743
		// (set) Token: 0x06001288 RID: 4744
		[DispId(-2147417843)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06001289 RID: 4745
		// (set) Token: 0x0600128A RID: 4746
		[DispId(-2147418002)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x0600128B RID: 4747
		// (set) Token: 0x0600128C RID: 4748
		[DispId(-2147417516)]
		string OnAction { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x0600128D RID: 4749
		// (set) Token: 0x0600128E RID: 4750
		[DispId(-2147417495)]
		object Placement { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x0600128F RID: 4751
		// (set) Token: 0x06001290 RID: 4752
		[DispId(-2147417494)]
		bool PrintObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001291 RID: 4753
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06001292 RID: 4754
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06001293 RID: 4755
		// (set) Token: 0x06001294 RID: 4756
		[DispId(-2147417986)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06001295 RID: 4757
		[DispId(-2147417492)]
		Range TopLeftCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06001296 RID: 4758
		// (set) Token: 0x06001297 RID: 4759
		[DispId(-2147417554)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06001298 RID: 4760
		// (set) Token: 0x06001299 RID: 4761
		[DispId(-2147417990)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x0600129A RID: 4762
		[DispId(-2147417490)]
		int ZOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x0600129B RID: 4763
		[DispId(-2147416584)]
		ShapeRange ShapeRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x0600129C RID: 4764
		[DispId(-2147417984)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x0600129D RID: 4765
		[DispId(-2147417983)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x0600129E RID: 4766
		// (set) Token: 0x0600129F RID: 4767
		[DispId(-2147418009)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012A0 RID: 4768
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x060012A1 RID: 4769
		// (set) Token: 0x060012A2 RID: 4770
		[DispId(-2147416926)]
		bool AutoLoad { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x060012A3 RID: 4771
		// (set) Token: 0x060012A4 RID: 4772
		[DispId(-2147417064)]
		bool AutoUpdate { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x060012A5 RID: 4773
		[DispId(-2147417063)]
		object Object { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x060012A6 RID: 4774
		[DispId(-2147417058)]
		object OLEType { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x060012A7 RID: 4775
		// (set) Token: 0x060012A8 RID: 4776
		[DispId(-2147417391)]
		string SourceName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060012A9 RID: 4777
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Update();

		// Token: 0x060012AA RID: 4778
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Verb([In] XlOLEVerb Verb = XlOLEVerb.xlVerbPrimary);

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x060012AB RID: 4779
		// (set) Token: 0x060012AC RID: 4780
		[DispId(-2147417054)]
		string LinkedCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x060012AD RID: 4781
		// (set) Token: 0x060012AE RID: 4782
		[DispId(-2147417265)]
		string ListFillRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x060012AF RID: 4783
		[DispId(-2147416589)]
		string progID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x060012B0 RID: 4784
		// (set) Token: 0x060012B1 RID: 4785
		[DispId(-2147416259)]
		string AltHTML { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
