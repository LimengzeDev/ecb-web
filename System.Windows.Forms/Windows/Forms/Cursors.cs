using System;

namespace System.Windows.Forms
{
	// Token: 0x02000168 RID: 360
	public sealed class Cursors
	{
		// Token: 0x060010BE RID: 4286 RVA: 0x000027DB File Offset: 0x000009DB
		private Cursors()
		{
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0003B836 File Offset: 0x00039A36
		internal static Cursor KnownCursorFromHCursor(IntPtr handle)
		{
			if (handle == IntPtr.Zero)
			{
				return null;
			}
			return new Cursor(handle);
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0003B84D File Offset: 0x00039A4D
		public static Cursor AppStarting
		{
			get
			{
				if (Cursors.appStarting == null)
				{
					Cursors.appStarting = new Cursor(32650, 0);
				}
				return Cursors.appStarting;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x0003B871 File Offset: 0x00039A71
		public static Cursor Arrow
		{
			get
			{
				if (Cursors.arrow == null)
				{
					Cursors.arrow = new Cursor(32512, 0);
				}
				return Cursors.arrow;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0003B895 File Offset: 0x00039A95
		public static Cursor Cross
		{
			get
			{
				if (Cursors.cross == null)
				{
					Cursors.cross = new Cursor(32515, 0);
				}
				return Cursors.cross;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0003B8B9 File Offset: 0x00039AB9
		public static Cursor Default
		{
			get
			{
				if (Cursors.defaultCursor == null)
				{
					Cursors.defaultCursor = new Cursor(32512, 0);
				}
				return Cursors.defaultCursor;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x060010C4 RID: 4292 RVA: 0x0003B8DD File Offset: 0x00039ADD
		public static Cursor IBeam
		{
			get
			{
				if (Cursors.iBeam == null)
				{
					Cursors.iBeam = new Cursor(32513, 0);
				}
				return Cursors.iBeam;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0003B901 File Offset: 0x00039B01
		public static Cursor No
		{
			get
			{
				if (Cursors.no == null)
				{
					Cursors.no = new Cursor(32648, 0);
				}
				return Cursors.no;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060010C6 RID: 4294 RVA: 0x0003B925 File Offset: 0x00039B25
		public static Cursor SizeAll
		{
			get
			{
				if (Cursors.sizeAll == null)
				{
					Cursors.sizeAll = new Cursor(32646, 0);
				}
				return Cursors.sizeAll;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x0003B949 File Offset: 0x00039B49
		public static Cursor SizeNESW
		{
			get
			{
				if (Cursors.sizeNESW == null)
				{
					Cursors.sizeNESW = new Cursor(32643, 0);
				}
				return Cursors.sizeNESW;
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x0003B96D File Offset: 0x00039B6D
		public static Cursor SizeNS
		{
			get
			{
				if (Cursors.sizeNS == null)
				{
					Cursors.sizeNS = new Cursor(32645, 0);
				}
				return Cursors.sizeNS;
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x0003B991 File Offset: 0x00039B91
		public static Cursor SizeNWSE
		{
			get
			{
				if (Cursors.sizeNWSE == null)
				{
					Cursors.sizeNWSE = new Cursor(32642, 0);
				}
				return Cursors.sizeNWSE;
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x0003B9B5 File Offset: 0x00039BB5
		public static Cursor SizeWE
		{
			get
			{
				if (Cursors.sizeWE == null)
				{
					Cursors.sizeWE = new Cursor(32644, 0);
				}
				return Cursors.sizeWE;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x0003B9D9 File Offset: 0x00039BD9
		public static Cursor UpArrow
		{
			get
			{
				if (Cursors.upArrow == null)
				{
					Cursors.upArrow = new Cursor(32516, 0);
				}
				return Cursors.upArrow;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x0003B9FD File Offset: 0x00039BFD
		public static Cursor WaitCursor
		{
			get
			{
				if (Cursors.wait == null)
				{
					Cursors.wait = new Cursor(32514, 0);
				}
				return Cursors.wait;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x0003BA21 File Offset: 0x00039C21
		public static Cursor Help
		{
			get
			{
				if (Cursors.help == null)
				{
					Cursors.help = new Cursor(32651, 0);
				}
				return Cursors.help;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x0003BA45 File Offset: 0x00039C45
		public static Cursor HSplit
		{
			get
			{
				if (Cursors.hSplit == null)
				{
					Cursors.hSplit = new Cursor("hsplit.cur", 0);
				}
				return Cursors.hSplit;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x0003BA69 File Offset: 0x00039C69
		public static Cursor VSplit
		{
			get
			{
				if (Cursors.vSplit == null)
				{
					Cursors.vSplit = new Cursor("vsplit.cur", 0);
				}
				return Cursors.vSplit;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x0003BA8D File Offset: 0x00039C8D
		public static Cursor NoMove2D
		{
			get
			{
				if (Cursors.noMove2D == null)
				{
					Cursors.noMove2D = new Cursor("nomove2d.cur", 0);
				}
				return Cursors.noMove2D;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x0003BAB1 File Offset: 0x00039CB1
		public static Cursor NoMoveHoriz
		{
			get
			{
				if (Cursors.noMoveHoriz == null)
				{
					Cursors.noMoveHoriz = new Cursor("nomoveh.cur", 0);
				}
				return Cursors.noMoveHoriz;
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060010D2 RID: 4306 RVA: 0x0003BAD5 File Offset: 0x00039CD5
		public static Cursor NoMoveVert
		{
			get
			{
				if (Cursors.noMoveVert == null)
				{
					Cursors.noMoveVert = new Cursor("nomovev.cur", 0);
				}
				return Cursors.noMoveVert;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x0003BAF9 File Offset: 0x00039CF9
		public static Cursor PanEast
		{
			get
			{
				if (Cursors.panEast == null)
				{
					Cursors.panEast = new Cursor("east.cur", 0);
				}
				return Cursors.panEast;
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060010D4 RID: 4308 RVA: 0x0003BB1D File Offset: 0x00039D1D
		public static Cursor PanNE
		{
			get
			{
				if (Cursors.panNE == null)
				{
					Cursors.panNE = new Cursor("ne.cur", 0);
				}
				return Cursors.panNE;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x0003BB41 File Offset: 0x00039D41
		public static Cursor PanNorth
		{
			get
			{
				if (Cursors.panNorth == null)
				{
					Cursors.panNorth = new Cursor("north.cur", 0);
				}
				return Cursors.panNorth;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x060010D6 RID: 4310 RVA: 0x0003BB65 File Offset: 0x00039D65
		public static Cursor PanNW
		{
			get
			{
				if (Cursors.panNW == null)
				{
					Cursors.panNW = new Cursor("nw.cur", 0);
				}
				return Cursors.panNW;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x060010D7 RID: 4311 RVA: 0x0003BB89 File Offset: 0x00039D89
		public static Cursor PanSE
		{
			get
			{
				if (Cursors.panSE == null)
				{
					Cursors.panSE = new Cursor("se.cur", 0);
				}
				return Cursors.panSE;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060010D8 RID: 4312 RVA: 0x0003BBAD File Offset: 0x00039DAD
		public static Cursor PanSouth
		{
			get
			{
				if (Cursors.panSouth == null)
				{
					Cursors.panSouth = new Cursor("south.cur", 0);
				}
				return Cursors.panSouth;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x0003BBD1 File Offset: 0x00039DD1
		public static Cursor PanSW
		{
			get
			{
				if (Cursors.panSW == null)
				{
					Cursors.panSW = new Cursor("sw.cur", 0);
				}
				return Cursors.panSW;
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060010DA RID: 4314 RVA: 0x0003BBF5 File Offset: 0x00039DF5
		public static Cursor PanWest
		{
			get
			{
				if (Cursors.panWest == null)
				{
					Cursors.panWest = new Cursor("west.cur", 0);
				}
				return Cursors.panWest;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x0003BC19 File Offset: 0x00039E19
		public static Cursor Hand
		{
			get
			{
				if (Cursors.hand == null)
				{
					Cursors.hand = new Cursor("hand.cur", 0);
				}
				return Cursors.hand;
			}
		}

		// Token: 0x040008A2 RID: 2210
		private static Cursor appStarting;

		// Token: 0x040008A3 RID: 2211
		private static Cursor arrow;

		// Token: 0x040008A4 RID: 2212
		private static Cursor cross;

		// Token: 0x040008A5 RID: 2213
		private static Cursor defaultCursor;

		// Token: 0x040008A6 RID: 2214
		private static Cursor iBeam;

		// Token: 0x040008A7 RID: 2215
		private static Cursor no;

		// Token: 0x040008A8 RID: 2216
		private static Cursor sizeAll;

		// Token: 0x040008A9 RID: 2217
		private static Cursor sizeNESW;

		// Token: 0x040008AA RID: 2218
		private static Cursor sizeNS;

		// Token: 0x040008AB RID: 2219
		private static Cursor sizeNWSE;

		// Token: 0x040008AC RID: 2220
		private static Cursor sizeWE;

		// Token: 0x040008AD RID: 2221
		private static Cursor upArrow;

		// Token: 0x040008AE RID: 2222
		private static Cursor wait;

		// Token: 0x040008AF RID: 2223
		private static Cursor help;

		// Token: 0x040008B0 RID: 2224
		private static Cursor hSplit;

		// Token: 0x040008B1 RID: 2225
		private static Cursor vSplit;

		// Token: 0x040008B2 RID: 2226
		private static Cursor noMove2D;

		// Token: 0x040008B3 RID: 2227
		private static Cursor noMoveHoriz;

		// Token: 0x040008B4 RID: 2228
		private static Cursor noMoveVert;

		// Token: 0x040008B5 RID: 2229
		private static Cursor panEast;

		// Token: 0x040008B6 RID: 2230
		private static Cursor panNE;

		// Token: 0x040008B7 RID: 2231
		private static Cursor panNorth;

		// Token: 0x040008B8 RID: 2232
		private static Cursor panNW;

		// Token: 0x040008B9 RID: 2233
		private static Cursor panSE;

		// Token: 0x040008BA RID: 2234
		private static Cursor panSouth;

		// Token: 0x040008BB RID: 2235
		private static Cursor panSW;

		// Token: 0x040008BC RID: 2236
		private static Cursor panWest;

		// Token: 0x040008BD RID: 2237
		private static Cursor hand;
	}
}
