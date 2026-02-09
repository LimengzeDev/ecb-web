using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000051 RID: 81
	[Guid("000C0308-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface CommandBarControl : _IMsoOleAccDispObj
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600009B RID: 155
		[DispId(-5000)]
		object accParent { [TypeLibFunc(1088)] [DispId(-5000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600009C RID: 156
		[DispId(-5001)]
		int accChildCount { [DispId(-5001)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600009D RID: 157
		[DispId(-5002)]
		object accChild { [TypeLibFunc(1088)] [DispId(-5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600009E RID: 158
		// (set) Token: 0x060000AE RID: 174
		[DispId(-5003)]
		string accName { [TypeLibFunc(1088)] [DispId(-5003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600009F RID: 159
		// (set) Token: 0x060000AF RID: 175
		[DispId(-5004)]
		string accValue { [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1088)] [DispId(-5004)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000A0 RID: 160
		[DispId(-5005)]
		string accDescription { [TypeLibFunc(1088)] [DispId(-5005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000A1 RID: 161
		[DispId(-5006)]
		object accRole { [TypeLibFunc(1088)] [DispId(-5006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000A2 RID: 162
		[DispId(-5007)]
		object accState { [TypeLibFunc(1088)] [DispId(-5007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000A3 RID: 163
		[DispId(-5008)]
		string accHelp { [TypeLibFunc(1088)] [DispId(-5008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000A4 RID: 164
		[DispId(-5009)]
		int accHelpTopic { [TypeLibFunc(1088)] [DispId(-5009)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000A5 RID: 165
		[DispId(-5010)]
		string accKeyboardShortcut { [TypeLibFunc(1088)] [DispId(-5010)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000A6 RID: 166
		[DispId(-5011)]
		object accFocus { [DispId(-5011)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000A7 RID: 167
		[DispId(-5012)]
		object accSelection { [TypeLibFunc(1088)] [DispId(-5012)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000A8 RID: 168
		[DispId(-5013)]
		string accDefaultAction { [TypeLibFunc(1088)] [DispId(-5013)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060000A9 RID: 169
		[DispId(-5014)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accSelect([In] int flagsSelect, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x060000AA RID: 170
		[DispId(-5015)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accLocation(out int pxLeft, out int pyTop, out int pcxWidth, out int pcyHeight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x060000AB RID: 171
		[TypeLibFunc(1088)]
		[DispId(-5016)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accNavigate([In] int navDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varStart);

		// Token: 0x060000AC RID: 172
		[TypeLibFunc(1088)]
		[DispId(-5017)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accHitTest([In] int xLeft, [In] int yTop);

		// Token: 0x060000AD RID: 173
		[DispId(-5018)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accDoDefaultAction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000B0 RID: 176
		[DispId(1610809344)]
		object Application { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000B1 RID: 177
		[DispId(1610809345)]
		int Creator { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000B2 RID: 178
		// (set) Token: 0x060000B3 RID: 179
		[DispId(1610874880)]
		bool BeginGroup { [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000B4 RID: 180
		[DispId(1610874882)]
		bool BuiltIn { [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000B5 RID: 181
		// (set) Token: 0x060000B6 RID: 182
		[DispId(1610874883)]
		string Caption { [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000B7 RID: 183
		[DispId(1610874885)]
		object Control { [TypeLibFunc(64)] [DispId(1610874885)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060000B8 RID: 184
		[DispId(1610874886)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x060000B9 RID: 185
		[DispId(1610874887)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000BA RID: 186
		// (set) Token: 0x060000BB RID: 187
		[DispId(1610874888)]
		string DescriptionText { [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000BC RID: 188
		// (set) Token: 0x060000BD RID: 189
		[DispId(1610874890)]
		bool Enabled { [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060000BE RID: 190
		[DispId(1610874892)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000BF RID: 191
		// (set) Token: 0x060000C0 RID: 192
		[DispId(1610874893)]
		int Height { [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000C1 RID: 193
		// (set) Token: 0x060000C2 RID: 194
		[DispId(1610874895)]
		int HelpContextId { [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000C3 RID: 195
		// (set) Token: 0x060000C4 RID: 196
		[DispId(1610874897)]
		string HelpFile { [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000C5 RID: 197
		[DispId(1610874899)]
		int Id { [DispId(1610874899)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000C6 RID: 198
		[DispId(1610874900)]
		int Index { [DispId(1610874900)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000C7 RID: 199
		[DispId(1610874901)]
		int InstanceId { [DispId(1610874901)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000C8 RID: 200
		[DispId(1610874902)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000C9 RID: 201
		[DispId(1610874903)]
		int Left { [DispId(1610874903)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000CA RID: 202
		// (set) Token: 0x060000CB RID: 203
		[DispId(1610874904)]
		MsoControlOLEUsage OLEUsage { [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000CC RID: 204
		// (set) Token: 0x060000CD RID: 205
		[DispId(1610874906)]
		string OnAction { [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000CE RID: 206
		[DispId(1610874908)]
		CommandBar Parent { [DispId(1610874908)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060000CF RID: 207
		// (set) Token: 0x060000D0 RID: 208
		[DispId(1610874909)]
		string Parameter { [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060000D1 RID: 209
		// (set) Token: 0x060000D2 RID: 210
		[DispId(1610874911)]
		int Priority { [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060000D3 RID: 211
		[DispId(1610874913)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x060000D4 RID: 212
		[DispId(1610874914)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFocus();

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060000D5 RID: 213
		// (set) Token: 0x060000D6 RID: 214
		[DispId(1610874915)]
		string Tag { [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060000D7 RID: 215
		// (set) Token: 0x060000D8 RID: 216
		[DispId(1610874917)]
		string TooltipText { [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060000D9 RID: 217
		[DispId(1610874919)]
		int Top { [DispId(1610874919)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060000DA RID: 218
		[DispId(1610874920)]
		MsoControlType Type { [DispId(1610874920)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060000DB RID: 219
		// (set) Token: 0x060000DC RID: 220
		[DispId(1610874921)]
		bool Visible { [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060000DD RID: 221
		// (set) Token: 0x060000DE RID: 222
		[DispId(1610874923)]
		int Width { [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060000DF RID: 223
		[DispId(1610874925)]
		bool IsPriorityDropped { [DispId(1610874925)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000E0 RID: 224
		[TypeLibFunc(64)]
		[DispId(1610874926)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved1();

		// Token: 0x060000E1 RID: 225
		[TypeLibFunc(64)]
		[DispId(1610874927)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved2();

		// Token: 0x060000E2 RID: 226
		[DispId(1610874928)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved3();

		// Token: 0x060000E3 RID: 227
		[DispId(1610874929)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved4();

		// Token: 0x060000E4 RID: 228
		[DispId(1610874930)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved5();

		// Token: 0x060000E5 RID: 229
		[TypeLibFunc(64)]
		[DispId(1610874931)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved6();

		// Token: 0x060000E6 RID: 230
		[TypeLibFunc(64)]
		[DispId(1610874932)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved7();
	}
}
