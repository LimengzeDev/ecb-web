using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000187 RID: 391
	[TypeLibType(4112)]
	[Guid("00024440-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IControlFormat
	{
		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06001BCF RID: 7119
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06001BD0 RID: 7120
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06001BD1 RID: 7121
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001BD2 RID: 7122
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddItem([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001BD3 RID: 7123
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveAllItems();

		// Token: 0x06001BD4 RID: 7124
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveItem([In] int Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Count);

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06001BD5 RID: 7125
		// (set) Token: 0x06001BD6 RID: 7126
		[DispId(848)]
		int DropDownLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06001BD7 RID: 7127
		// (set) Token: 0x06001BD8 RID: 7128
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06001BD9 RID: 7129
		// (set) Token: 0x06001BDA RID: 7130
		[DispId(845)]
		int LargeChange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06001BDB RID: 7131
		// (set) Token: 0x06001BDC RID: 7132
		[DispId(1058)]
		string LinkedCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06001BDD RID: 7133
		[DispId(861)]
		object List { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06001BDE RID: 7134
		// (set) Token: 0x06001BDF RID: 7135
		[DispId(849)]
		int ListCount { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06001BE0 RID: 7136
		// (set) Token: 0x06001BE1 RID: 7137
		[DispId(847)]
		string ListFillRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06001BE2 RID: 7138
		// (set) Token: 0x06001BE3 RID: 7139
		[DispId(850)]
		int ListIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06001BE4 RID: 7140
		// (set) Token: 0x06001BE5 RID: 7141
		[DispId(616)]
		bool LockedText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06001BE6 RID: 7142
		// (set) Token: 0x06001BE7 RID: 7143
		[DispId(842)]
		int Max { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06001BE8 RID: 7144
		// (set) Token: 0x06001BE9 RID: 7145
		[DispId(843)]
		int Min { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06001BEA RID: 7146
		// (set) Token: 0x06001BEB RID: 7147
		[DispId(32)]
		int MultiSelect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06001BEC RID: 7148
		// (set) Token: 0x06001BED RID: 7149
		[DispId(618)]
		bool PrintObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06001BEE RID: 7150
		// (set) Token: 0x06001BEF RID: 7151
		[DispId(844)]
		int SmallChange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06001BF0 RID: 7152
		// (set) Token: 0x06001BF1 RID: 7153
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06001BF2 RID: 7154
		// (set) Token: 0x06001BF3 RID: 7155
		[DispId(6)]
		int Value { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
