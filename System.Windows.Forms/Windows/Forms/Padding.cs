using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000305 RID: 773
	[TypeConverter(typeof(PaddingConverter))]
	[Serializable]
	public struct Padding
	{
		// Token: 0x06002ED3 RID: 11987 RVA: 0x000D9674 File Offset: 0x000D7874
		public Padding(int all)
		{
			this._all = true;
			this._bottom = all;
			this._right = all;
			this._left = all;
			this._top = all;
		}

		// Token: 0x06002ED4 RID: 11988 RVA: 0x000D96AC File Offset: 0x000D78AC
		public Padding(int left, int top, int right, int bottom)
		{
			this._top = top;
			this._left = left;
			this._right = right;
			this._bottom = bottom;
			this._all = (this._top == this._left && this._top == this._right && this._top == this._bottom);
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06002ED5 RID: 11989 RVA: 0x000D9709 File Offset: 0x000D7909
		// (set) Token: 0x06002ED6 RID: 11990 RVA: 0x000D971C File Offset: 0x000D791C
		[RefreshProperties(RefreshProperties.All)]
		public int All
		{
			get
			{
				if (!this._all)
				{
					return -1;
				}
				return this._top;
			}
			set
			{
				if (!this._all || this._top != value)
				{
					this._all = true;
					this._bottom = value;
					this._right = value;
					this._left = value;
					this._top = value;
				}
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06002ED7 RID: 11991 RVA: 0x000D9763 File Offset: 0x000D7963
		// (set) Token: 0x06002ED8 RID: 11992 RVA: 0x000D977A File Offset: 0x000D797A
		[RefreshProperties(RefreshProperties.All)]
		public int Bottom
		{
			get
			{
				if (this._all)
				{
					return this._top;
				}
				return this._bottom;
			}
			set
			{
				if (this._all || this._bottom != value)
				{
					this._all = false;
					this._bottom = value;
				}
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06002ED9 RID: 11993 RVA: 0x000D979B File Offset: 0x000D799B
		// (set) Token: 0x06002EDA RID: 11994 RVA: 0x000D97B2 File Offset: 0x000D79B2
		[RefreshProperties(RefreshProperties.All)]
		public int Left
		{
			get
			{
				if (this._all)
				{
					return this._top;
				}
				return this._left;
			}
			set
			{
				if (this._all || this._left != value)
				{
					this._all = false;
					this._left = value;
				}
			}
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06002EDB RID: 11995 RVA: 0x000D97D3 File Offset: 0x000D79D3
		// (set) Token: 0x06002EDC RID: 11996 RVA: 0x000D97EA File Offset: 0x000D79EA
		[RefreshProperties(RefreshProperties.All)]
		public int Right
		{
			get
			{
				if (this._all)
				{
					return this._top;
				}
				return this._right;
			}
			set
			{
				if (this._all || this._right != value)
				{
					this._all = false;
					this._right = value;
				}
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06002EDD RID: 11997 RVA: 0x000D980B File Offset: 0x000D7A0B
		// (set) Token: 0x06002EDE RID: 11998 RVA: 0x000D9813 File Offset: 0x000D7A13
		[RefreshProperties(RefreshProperties.All)]
		public int Top
		{
			get
			{
				return this._top;
			}
			set
			{
				if (this._all || this._top != value)
				{
					this._all = false;
					this._top = value;
				}
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06002EDF RID: 11999 RVA: 0x000D9834 File Offset: 0x000D7A34
		[Browsable(false)]
		public int Horizontal
		{
			get
			{
				return this.Left + this.Right;
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06002EE0 RID: 12000 RVA: 0x000D9843 File Offset: 0x000D7A43
		[Browsable(false)]
		public int Vertical
		{
			get
			{
				return this.Top + this.Bottom;
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06002EE1 RID: 12001 RVA: 0x000D9852 File Offset: 0x000D7A52
		[Browsable(false)]
		public Size Size
		{
			get
			{
				return new Size(this.Horizontal, this.Vertical);
			}
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x000D9865 File Offset: 0x000D7A65
		public static Padding Add(Padding p1, Padding p2)
		{
			return p1 + p2;
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x000D986E File Offset: 0x000D7A6E
		public static Padding Subtract(Padding p1, Padding p2)
		{
			return p1 - p2;
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x000D9877 File Offset: 0x000D7A77
		public override bool Equals(object other)
		{
			return other is Padding && (Padding)other == this;
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x000D9894 File Offset: 0x000D7A94
		public static Padding operator +(Padding p1, Padding p2)
		{
			return new Padding(p1.Left + p2.Left, p1.Top + p2.Top, p1.Right + p2.Right, p1.Bottom + p2.Bottom);
		}

		// Token: 0x06002EE6 RID: 12006 RVA: 0x000D98E4 File Offset: 0x000D7AE4
		public static Padding operator -(Padding p1, Padding p2)
		{
			return new Padding(p1.Left - p2.Left, p1.Top - p2.Top, p1.Right - p2.Right, p1.Bottom - p2.Bottom);
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x000D9934 File Offset: 0x000D7B34
		public static bool operator ==(Padding p1, Padding p2)
		{
			return p1.Left == p2.Left && p1.Top == p2.Top && p1.Right == p2.Right && p1.Bottom == p2.Bottom;
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x000D9983 File Offset: 0x000D7B83
		public static bool operator !=(Padding p1, Padding p2)
		{
			return !(p1 == p2);
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x000D998F File Offset: 0x000D7B8F
		public override int GetHashCode()
		{
			return this.Left ^ WindowsFormsUtils.RotateLeft(this.Top, 8) ^ WindowsFormsUtils.RotateLeft(this.Right, 16) ^ WindowsFormsUtils.RotateLeft(this.Bottom, 24);
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x000D99C0 File Offset: 0x000D7BC0
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{Left=",
				this.Left.ToString(CultureInfo.CurrentCulture),
				",Top=",
				this.Top.ToString(CultureInfo.CurrentCulture),
				",Right=",
				this.Right.ToString(CultureInfo.CurrentCulture),
				",Bottom=",
				this.Bottom.ToString(CultureInfo.CurrentCulture),
				"}"
			});
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x000D9A59 File Offset: 0x000D7C59
		private void ResetAll()
		{
			this.All = 0;
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x000D9A62 File Offset: 0x000D7C62
		private void ResetBottom()
		{
			this.Bottom = 0;
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x000D9A6B File Offset: 0x000D7C6B
		private void ResetLeft()
		{
			this.Left = 0;
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x000D9A74 File Offset: 0x000D7C74
		private void ResetRight()
		{
			this.Right = 0;
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x000D9A7D File Offset: 0x000D7C7D
		private void ResetTop()
		{
			this.Top = 0;
		}

		// Token: 0x06002EF0 RID: 12016 RVA: 0x000D9A88 File Offset: 0x000D7C88
		internal void Scale(float dx, float dy)
		{
			this._top = (int)((float)this._top * dy);
			this._left = (int)((float)this._left * dx);
			this._right = (int)((float)this._right * dx);
			this._bottom = (int)((float)this._bottom * dy);
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x000D9AD5 File Offset: 0x000D7CD5
		internal bool ShouldSerializeAll()
		{
			return this._all;
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x000D9ADD File Offset: 0x000D7CDD
		[Conditional("DEBUG")]
		private void Debug_SanityCheck()
		{
			bool all = this._all;
		}

		// Token: 0x04001D4E RID: 7502
		private bool _all;

		// Token: 0x04001D4F RID: 7503
		private int _top;

		// Token: 0x04001D50 RID: 7504
		private int _left;

		// Token: 0x04001D51 RID: 7505
		private int _right;

		// Token: 0x04001D52 RID: 7506
		private int _bottom;

		// Token: 0x04001D53 RID: 7507
		public static readonly Padding Empty = new Padding(0);
	}
}
