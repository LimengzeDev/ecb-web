using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002CB RID: 715
	public sealed class ListViewInsertionMark
	{
		// Token: 0x06002ADF RID: 10975 RVA: 0x000C96D3 File Offset: 0x000C78D3
		internal ListViewInsertionMark(ListView listView)
		{
			this.listView = listView;
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06002AE0 RID: 10976 RVA: 0x000C96ED File Offset: 0x000C78ED
		// (set) Token: 0x06002AE1 RID: 10977 RVA: 0x000C96F5 File Offset: 0x000C78F5
		public bool AppearsAfterItem
		{
			get
			{
				return this.appearsAfterItem;
			}
			set
			{
				if (this.appearsAfterItem != value)
				{
					this.appearsAfterItem = value;
					if (this.listView.IsHandleCreated)
					{
						this.UpdateListView();
					}
				}
			}
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06002AE2 RID: 10978 RVA: 0x000C971C File Offset: 0x000C791C
		public Rectangle Bounds
		{
			get
			{
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				this.listView.SendMessage(4265, 0, ref rect);
				return Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom);
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x000C9762 File Offset: 0x000C7962
		// (set) Token: 0x06002AE4 RID: 10980 RVA: 0x000C979C File Offset: 0x000C799C
		public Color Color
		{
			get
			{
				if (this.color.IsEmpty)
				{
					this.color = SafeNativeMethods.ColorFromCOLORREF((int)this.listView.SendMessage(4267, 0, 0));
				}
				return this.color;
			}
			set
			{
				if (this.color != value)
				{
					this.color = value;
					if (this.listView.IsHandleCreated)
					{
						this.listView.SendMessage(4266, 0, SafeNativeMethods.ColorToCOLORREF(this.color));
					}
				}
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x000C97E8 File Offset: 0x000C79E8
		// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x000C97F0 File Offset: 0x000C79F0
		public int Index
		{
			get
			{
				return this.index;
			}
			set
			{
				if (this.index != value)
				{
					this.index = value;
					if (this.listView.IsHandleCreated)
					{
						this.UpdateListView();
					}
				}
			}
		}

		// Token: 0x06002AE7 RID: 10983 RVA: 0x000C9818 File Offset: 0x000C7A18
		public int NearestIndex(Point pt)
		{
			NativeMethods.POINT point = new NativeMethods.POINT();
			point.x = pt.X;
			point.y = pt.Y;
			NativeMethods.LVINSERTMARK lvinsertmark = new NativeMethods.LVINSERTMARK();
			UnsafeNativeMethods.SendMessage(new HandleRef(this.listView, this.listView.Handle), 4264, point, lvinsertmark);
			return lvinsertmark.iItem;
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x000C9874 File Offset: 0x000C7A74
		internal void UpdateListView()
		{
			NativeMethods.LVINSERTMARK lvinsertmark = new NativeMethods.LVINSERTMARK();
			lvinsertmark.dwFlags = (this.appearsAfterItem ? 1 : 0);
			lvinsertmark.iItem = this.index;
			UnsafeNativeMethods.SendMessage(new HandleRef(this.listView, this.listView.Handle), 4262, 0, lvinsertmark);
			if (!this.color.IsEmpty)
			{
				this.listView.SendMessage(4266, 0, SafeNativeMethods.ColorToCOLORREF(this.color));
			}
		}

		// Token: 0x0400126E RID: 4718
		private ListView listView;

		// Token: 0x0400126F RID: 4719
		private int index;

		// Token: 0x04001270 RID: 4720
		private Color color = Color.Empty;

		// Token: 0x04001271 RID: 4721
		private bool appearsAfterItem;
	}
}
