using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000366 RID: 870
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	[DefaultProperty("Text")]
	public class StatusBarPanel : Component, ISupportInitialize
	{
		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x060036CA RID: 14026 RVA: 0x000F8831 File Offset: 0x000F6A31
		// (set) Token: 0x060036CB RID: 14027 RVA: 0x000F8839 File Offset: 0x000F6A39
		[SRCategory("CatAppearance")]
		[DefaultValue(HorizontalAlignment.Left)]
		[Localizable(true)]
		[SRDescription("StatusBarPanelAlignmentDescr")]
		public HorizontalAlignment Alignment
		{
			get
			{
				return this.alignment;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(HorizontalAlignment));
				}
				if (this.alignment != value)
				{
					this.alignment = value;
					this.Realize();
				}
			}
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x060036CC RID: 14028 RVA: 0x000F8877 File Offset: 0x000F6A77
		// (set) Token: 0x060036CD RID: 14029 RVA: 0x000F887F File Offset: 0x000F6A7F
		[SRCategory("CatAppearance")]
		[DefaultValue(StatusBarPanelAutoSize.None)]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("StatusBarPanelAutoSizeDescr")]
		public StatusBarPanelAutoSize AutoSize
		{
			get
			{
				return this.autoSize;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 1, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(StatusBarPanelAutoSize));
				}
				if (this.autoSize != value)
				{
					this.autoSize = value;
					this.UpdateSize();
				}
			}
		}

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x060036CE RID: 14030 RVA: 0x000F88BD File Offset: 0x000F6ABD
		// (set) Token: 0x060036CF RID: 14031 RVA: 0x000F88C8 File Offset: 0x000F6AC8
		[SRCategory("CatAppearance")]
		[DefaultValue(StatusBarPanelBorderStyle.Sunken)]
		[DispId(-504)]
		[SRDescription("StatusBarPanelBorderStyleDescr")]
		public StatusBarPanelBorderStyle BorderStyle
		{
			get
			{
				return this.borderStyle;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 1, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(StatusBarPanelBorderStyle));
				}
				if (this.borderStyle != value)
				{
					this.borderStyle = value;
					this.Realize();
					if (this.Created)
					{
						this.parent.Invalidate();
					}
				}
			}
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x060036D0 RID: 14032 RVA: 0x000F8924 File Offset: 0x000F6B24
		internal bool Created
		{
			get
			{
				return this.parent != null && this.parent.ArePanelsRealized();
			}
		}

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x060036D1 RID: 14033 RVA: 0x000F893B File Offset: 0x000F6B3B
		// (set) Token: 0x060036D2 RID: 14034 RVA: 0x000F8944 File Offset: 0x000F6B44
		[SRCategory("CatAppearance")]
		[DefaultValue(null)]
		[Localizable(true)]
		[SRDescription("StatusBarPanelIconDescr")]
		public Icon Icon
		{
			get
			{
				return this.icon;
			}
			set
			{
				if (value != null && (value.Height > SystemInformation.SmallIconSize.Height || value.Width > SystemInformation.SmallIconSize.Width))
				{
					this.icon = new Icon(value, SystemInformation.SmallIconSize);
				}
				else
				{
					this.icon = value;
				}
				if (this.Created)
				{
					IntPtr lparam = (this.icon == null) ? IntPtr.Zero : this.icon.Handle;
					this.parent.SendMessage(1039, (IntPtr)this.GetIndex(), lparam);
				}
				this.UpdateSize();
				if (this.Created)
				{
					this.parent.Invalidate();
				}
			}
		}

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x060036D3 RID: 14035 RVA: 0x000F89F1 File Offset: 0x000F6BF1
		// (set) Token: 0x060036D4 RID: 14036 RVA: 0x000F89F9 File Offset: 0x000F6BF9
		internal int Index
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x060036D5 RID: 14037 RVA: 0x000F8A02 File Offset: 0x000F6C02
		// (set) Token: 0x060036D6 RID: 14038 RVA: 0x000F8A0C File Offset: 0x000F6C0C
		[SRCategory("CatBehavior")]
		[DefaultValue(10)]
		[Localizable(true)]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("StatusBarPanelMinWidthDescr")]
		public int MinWidth
		{
			get
			{
				return this.minWidth;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("MinWidth", SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"MinWidth",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (value != this.minWidth)
				{
					this.minWidth = value;
					this.UpdateSize();
					if (this.minWidth > this.Width)
					{
						this.Width = value;
					}
				}
			}
		}

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x060036D7 RID: 14039 RVA: 0x000F8A8B File Offset: 0x000F6C8B
		// (set) Token: 0x060036D8 RID: 14040 RVA: 0x000F8A99 File Offset: 0x000F6C99
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[SRDescription("StatusBarPanelNameDescr")]
		public string Name
		{
			get
			{
				return WindowsFormsUtils.GetComponentName(this, this.name);
			}
			set
			{
				this.name = value;
				if (this.Site != null)
				{
					this.Site.Name = this.name;
				}
			}
		}

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x060036D9 RID: 14041 RVA: 0x000F8ABB File Offset: 0x000F6CBB
		[Browsable(false)]
		public StatusBar Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x17000D6D RID: 3437
		// (set) Token: 0x060036DA RID: 14042 RVA: 0x000F8AC3 File Offset: 0x000F6CC3
		internal StatusBar ParentInternal
		{
			set
			{
				this.parent = value;
			}
		}

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x060036DB RID: 14043 RVA: 0x000F8ACC File Offset: 0x000F6CCC
		// (set) Token: 0x060036DC RID: 14044 RVA: 0x000F8AD4 File Offset: 0x000F6CD4
		internal int Right
		{
			get
			{
				return this.right;
			}
			set
			{
				this.right = value;
			}
		}

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x060036DD RID: 14045 RVA: 0x000F8ADD File Offset: 0x000F6CDD
		// (set) Token: 0x060036DE RID: 14046 RVA: 0x000F8AE8 File Offset: 0x000F6CE8
		[SRCategory("CatAppearance")]
		[DefaultValue(StatusBarPanelStyle.Text)]
		[SRDescription("StatusBarPanelStyleDescr")]
		public StatusBarPanelStyle Style
		{
			get
			{
				return this.style;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 1, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(StatusBarPanelStyle));
				}
				if (this.style != value)
				{
					this.style = value;
					this.Realize();
					if (this.Created)
					{
						this.parent.Invalidate();
					}
				}
			}
		}

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x060036DF RID: 14047 RVA: 0x000F8B44 File Offset: 0x000F6D44
		// (set) Token: 0x060036E0 RID: 14048 RVA: 0x000F8B4C File Offset: 0x000F6D4C
		[SRCategory("CatData")]
		[Localizable(false)]
		[Bindable(true)]
		[SRDescription("ControlTagDescr")]
		[DefaultValue(null)]
		[TypeConverter(typeof(StringConverter))]
		public object Tag
		{
			get
			{
				return this.userData;
			}
			set
			{
				this.userData = value;
			}
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x060036E1 RID: 14049 RVA: 0x000F8B55 File Offset: 0x000F6D55
		// (set) Token: 0x060036E2 RID: 14050 RVA: 0x000F8B6B File Offset: 0x000F6D6B
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[DefaultValue("")]
		[SRDescription("StatusBarPanelTextDescr")]
		public string Text
		{
			get
			{
				if (this.text == null)
				{
					return "";
				}
				return this.text;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (!this.Text.Equals(value))
				{
					if (value.Length == 0)
					{
						this.text = null;
					}
					else
					{
						this.text = value;
					}
					this.Realize();
					this.UpdateSize();
				}
			}
		}

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x060036E3 RID: 14051 RVA: 0x000F8BA9 File Offset: 0x000F6DA9
		// (set) Token: 0x060036E4 RID: 14052 RVA: 0x000F8BC0 File Offset: 0x000F6DC0
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[DefaultValue("")]
		[SRDescription("StatusBarPanelToolTipTextDescr")]
		public string ToolTipText
		{
			get
			{
				if (this.toolTipText == null)
				{
					return "";
				}
				return this.toolTipText;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (!this.ToolTipText.Equals(value))
				{
					if (value.Length == 0)
					{
						this.toolTipText = null;
					}
					else
					{
						this.toolTipText = value;
					}
					if (this.Created)
					{
						this.parent.UpdateTooltip(this);
					}
				}
			}
		}

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x060036E5 RID: 14053 RVA: 0x000F8C11 File Offset: 0x000F6E11
		// (set) Token: 0x060036E6 RID: 14054 RVA: 0x000F8C19 File Offset: 0x000F6E19
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[DefaultValue(100)]
		[SRDescription("StatusBarPanelWidthDescr")]
		public int Width
		{
			get
			{
				return this.width;
			}
			set
			{
				if (!this.initializing && value < this.minWidth)
				{
					throw new ArgumentOutOfRangeException("Width", SR.GetString("WidthGreaterThanMinWidth"));
				}
				this.width = value;
				this.UpdateSize();
			}
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x000F8C4E File Offset: 0x000F6E4E
		public void BeginInit()
		{
			this.initializing = true;
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x000F8C58 File Offset: 0x000F6E58
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.parent != null)
			{
				int num = this.GetIndex();
				if (num != -1)
				{
					this.parent.Panels.RemoveAt(num);
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060036E9 RID: 14057 RVA: 0x000F8C93 File Offset: 0x000F6E93
		public void EndInit()
		{
			this.initializing = false;
			if (this.Width < this.MinWidth)
			{
				this.Width = this.MinWidth;
			}
		}

		// Token: 0x060036EA RID: 14058 RVA: 0x000F8CB8 File Offset: 0x000F6EB8
		internal int GetContentsWidth(bool newPanel)
		{
			string text;
			if (newPanel)
			{
				if (this.text == null)
				{
					text = "";
				}
				else
				{
					text = this.text;
				}
			}
			else
			{
				text = this.Text;
			}
			Graphics graphics = this.parent.CreateGraphicsInternal();
			Size size = Size.Ceiling(graphics.MeasureString(text, this.parent.Font));
			if (this.icon != null)
			{
				size.Width += this.icon.Size.Width + 5;
			}
			graphics.Dispose();
			int val = size.Width + SystemInformation.BorderSize.Width * 2 + 6 + 2;
			return Math.Max(val, this.minWidth);
		}

		// Token: 0x060036EB RID: 14059 RVA: 0x000F89F1 File Offset: 0x000F6BF1
		private int GetIndex()
		{
			return this.index;
		}

		// Token: 0x060036EC RID: 14060 RVA: 0x000F8D68 File Offset: 0x000F6F68
		internal void Realize()
		{
			if (this.Created)
			{
				int num = 0;
				string text;
				if (this.text == null)
				{
					text = "";
				}
				else
				{
					text = this.text;
				}
				HorizontalAlignment horizontalAlignment = this.alignment;
				if (this.parent.RightToLeft == RightToLeft.Yes)
				{
					if (horizontalAlignment != HorizontalAlignment.Left)
					{
						if (horizontalAlignment == HorizontalAlignment.Right)
						{
							horizontalAlignment = HorizontalAlignment.Left;
						}
					}
					else
					{
						horizontalAlignment = HorizontalAlignment.Right;
					}
				}
				string lParam;
				if (horizontalAlignment != HorizontalAlignment.Right)
				{
					if (horizontalAlignment == HorizontalAlignment.Center)
					{
						lParam = "\t" + text;
					}
					else
					{
						lParam = text;
					}
				}
				else
				{
					lParam = "\t\t" + text;
				}
				switch (this.borderStyle)
				{
				case StatusBarPanelBorderStyle.None:
					num |= 256;
					break;
				case StatusBarPanelBorderStyle.Raised:
					num |= 512;
					break;
				}
				StatusBarPanelStyle statusBarPanelStyle = this.style;
				if (statusBarPanelStyle != StatusBarPanelStyle.Text && statusBarPanelStyle == StatusBarPanelStyle.OwnerDraw)
				{
					num |= 4096;
				}
				int num2 = this.GetIndex() | num;
				if (this.parent.RightToLeft == RightToLeft.Yes)
				{
					num2 |= 1024;
				}
				if ((int)UnsafeNativeMethods.SendMessage(new HandleRef(this.parent, this.parent.Handle), NativeMethods.SB_SETTEXT, (IntPtr)num2, lParam) == 0)
				{
					throw new InvalidOperationException(SR.GetString("UnableToSetPanelText"));
				}
				if (this.icon != null && this.style != StatusBarPanelStyle.OwnerDraw)
				{
					this.parent.SendMessage(1039, (IntPtr)this.GetIndex(), this.icon.Handle);
				}
				else
				{
					this.parent.SendMessage(1039, (IntPtr)this.GetIndex(), IntPtr.Zero);
				}
				if (this.style == StatusBarPanelStyle.OwnerDraw)
				{
					NativeMethods.RECT rect = default(NativeMethods.RECT);
					int num3 = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this.parent, this.parent.Handle), 1034, (IntPtr)this.GetIndex(), ref rect);
					if (num3 != 0)
					{
						this.parent.Invalidate(Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom));
					}
				}
			}
		}

		// Token: 0x060036ED RID: 14061 RVA: 0x000F8F63 File Offset: 0x000F7163
		private void UpdateSize()
		{
			if (this.autoSize == StatusBarPanelAutoSize.Contents)
			{
				this.ApplyContentSizing();
				return;
			}
			if (this.Created)
			{
				this.parent.DirtyLayout();
				this.parent.PerformLayout();
			}
		}

		// Token: 0x060036EE RID: 14062 RVA: 0x000F8F94 File Offset: 0x000F7194
		private void ApplyContentSizing()
		{
			if (this.autoSize == StatusBarPanelAutoSize.Contents && this.parent != null)
			{
				int contentsWidth = this.GetContentsWidth(false);
				if (contentsWidth != this.Width)
				{
					this.Width = contentsWidth;
					if (this.Created)
					{
						this.parent.DirtyLayout();
						this.parent.PerformLayout();
					}
				}
			}
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x000F8FE8 File Offset: 0x000F71E8
		public override string ToString()
		{
			return "StatusBarPanel: {" + this.Text + "}";
		}

		// Token: 0x040021C9 RID: 8649
		private const int DEFAULTWIDTH = 100;

		// Token: 0x040021CA RID: 8650
		private const int DEFAULTMINWIDTH = 10;

		// Token: 0x040021CB RID: 8651
		private const int PANELTEXTINSET = 3;

		// Token: 0x040021CC RID: 8652
		private const int PANELGAP = 2;

		// Token: 0x040021CD RID: 8653
		private string text = "";

		// Token: 0x040021CE RID: 8654
		private string name = "";

		// Token: 0x040021CF RID: 8655
		private string toolTipText = "";

		// Token: 0x040021D0 RID: 8656
		private Icon icon;

		// Token: 0x040021D1 RID: 8657
		private HorizontalAlignment alignment;

		// Token: 0x040021D2 RID: 8658
		private StatusBarPanelBorderStyle borderStyle = StatusBarPanelBorderStyle.Sunken;

		// Token: 0x040021D3 RID: 8659
		private StatusBarPanelStyle style = StatusBarPanelStyle.Text;

		// Token: 0x040021D4 RID: 8660
		private StatusBar parent;

		// Token: 0x040021D5 RID: 8661
		private int width = 100;

		// Token: 0x040021D6 RID: 8662
		private int right;

		// Token: 0x040021D7 RID: 8663
		private int minWidth = 10;

		// Token: 0x040021D8 RID: 8664
		private int index;

		// Token: 0x040021D9 RID: 8665
		private StatusBarPanelAutoSize autoSize = StatusBarPanelAutoSize.None;

		// Token: 0x040021DA RID: 8666
		private bool initializing;

		// Token: 0x040021DB RID: 8667
		private object userData;
	}
}
