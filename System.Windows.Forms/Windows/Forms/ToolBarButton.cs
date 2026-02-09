using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x0200039A RID: 922
	[Designer("System.Windows.Forms.Design.ToolBarButtonDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("Text")]
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	public class ToolBarButton : Component
	{
		// Token: 0x06003A94 RID: 14996 RVA: 0x00104401 File Offset: 0x00102601
		public ToolBarButton()
		{
		}

		// Token: 0x06003A95 RID: 14997 RVA: 0x00104431 File Offset: 0x00102631
		public ToolBarButton(string text)
		{
			this.Text = text;
		}

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06003A96 RID: 14998 RVA: 0x00104468 File Offset: 0x00102668
		internal ToolBarButton.ToolBarButtonImageIndexer ImageIndexer
		{
			get
			{
				if (this.imageIndexer == null)
				{
					this.imageIndexer = new ToolBarButton.ToolBarButtonImageIndexer(this);
				}
				return this.imageIndexer;
			}
		}

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06003A97 RID: 14999 RVA: 0x00104484 File Offset: 0x00102684
		// (set) Token: 0x06003A98 RID: 15000 RVA: 0x0010448C File Offset: 0x0010268C
		[DefaultValue(null)]
		[TypeConverter(typeof(ReferenceConverter))]
		[SRDescription("ToolBarButtonMenuDescr")]
		public Menu DropDownMenu
		{
			get
			{
				return this.dropDownMenu;
			}
			set
			{
				if (value != null && !(value is ContextMenu))
				{
					throw new ArgumentException(SR.GetString("ToolBarButtonInvalidDropDownMenuType"));
				}
				this.dropDownMenu = value;
			}
		}

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06003A99 RID: 15001 RVA: 0x001044B0 File Offset: 0x001026B0
		// (set) Token: 0x06003A9A RID: 15002 RVA: 0x001044B8 File Offset: 0x001026B8
		[DefaultValue(true)]
		[Localizable(true)]
		[SRDescription("ToolBarButtonEnabledDescr")]
		public bool Enabled
		{
			get
			{
				return this.enabled;
			}
			set
			{
				if (this.enabled != value)
				{
					this.enabled = value;
					if (this.parent != null && this.parent.IsHandleCreated)
					{
						this.parent.SendMessage(1025, this.FindButtonIndex(), this.enabled ? 1 : 0);
					}
				}
			}
		}

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06003A9B RID: 15003 RVA: 0x0010450D File Offset: 0x0010270D
		// (set) Token: 0x06003A9C RID: 15004 RVA: 0x0010451C File Offset: 0x0010271C
		[TypeConverter(typeof(ImageIndexConverter))]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[Localizable(true)]
		[SRDescription("ToolBarButtonImageIndexDescr")]
		public int ImageIndex
		{
			get
			{
				return this.ImageIndexer.Index;
			}
			set
			{
				if (this.ImageIndexer.Index != value)
				{
					if (value < -1)
					{
						throw new ArgumentOutOfRangeException("ImageIndex", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"ImageIndex",
							value.ToString(CultureInfo.CurrentCulture),
							-1
						}));
					}
					this.ImageIndexer.Index = value;
					this.UpdateButton(false);
				}
			}
		}

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06003A9D RID: 15005 RVA: 0x00104589 File Offset: 0x00102789
		// (set) Token: 0x06003A9E RID: 15006 RVA: 0x00104596 File Offset: 0x00102796
		[TypeConverter(typeof(ImageKeyConverter))]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[DefaultValue("")]
		[Localizable(true)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRDescription("ToolBarButtonImageIndexDescr")]
		public string ImageKey
		{
			get
			{
				return this.ImageIndexer.Key;
			}
			set
			{
				if (this.ImageIndexer.Key != value)
				{
					this.ImageIndexer.Key = value;
					this.UpdateButton(false);
				}
			}
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06003A9F RID: 15007 RVA: 0x001045BE File Offset: 0x001027BE
		// (set) Token: 0x06003AA0 RID: 15008 RVA: 0x001045CC File Offset: 0x001027CC
		[Browsable(false)]
		public string Name
		{
			get
			{
				return WindowsFormsUtils.GetComponentName(this, this.name);
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					this.name = null;
				}
				else
				{
					this.name = value;
				}
				if (this.Site != null)
				{
					this.Site.Name = this.name;
				}
			}
		}

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06003AA1 RID: 15009 RVA: 0x00104602 File Offset: 0x00102802
		[Browsable(false)]
		public ToolBar Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06003AA2 RID: 15010 RVA: 0x0010460C File Offset: 0x0010280C
		// (set) Token: 0x06003AA3 RID: 15011 RVA: 0x00104669 File Offset: 0x00102869
		[DefaultValue(false)]
		[SRDescription("ToolBarButtonPartialPushDescr")]
		public bool PartialPush
		{
			get
			{
				if (this.parent == null || !this.parent.IsHandleCreated)
				{
					return this.partialPush;
				}
				if ((int)this.parent.SendMessage(1037, this.FindButtonIndex(), 0) != 0)
				{
					this.partialPush = true;
				}
				else
				{
					this.partialPush = false;
				}
				return this.partialPush;
			}
			set
			{
				if (this.partialPush != value)
				{
					this.partialPush = value;
					this.UpdateButton(false);
				}
			}
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06003AA4 RID: 15012 RVA: 0x00104682 File Offset: 0x00102882
		// (set) Token: 0x06003AA5 RID: 15013 RVA: 0x001046A6 File Offset: 0x001028A6
		[DefaultValue(false)]
		[SRDescription("ToolBarButtonPushedDescr")]
		public bool Pushed
		{
			get
			{
				if (this.parent == null || !this.parent.IsHandleCreated)
				{
					return this.pushed;
				}
				return this.GetPushedState();
			}
			set
			{
				if (value != this.Pushed)
				{
					this.pushed = value;
					this.UpdateButton(false, false, false);
				}
			}
		}

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06003AA6 RID: 15014 RVA: 0x001046C4 File Offset: 0x001028C4
		public Rectangle Rectangle
		{
			get
			{
				if (this.parent != null)
				{
					NativeMethods.RECT rect = default(NativeMethods.RECT);
					UnsafeNativeMethods.SendMessage(new HandleRef(this.parent, this.parent.Handle), 1075, this.FindButtonIndex(), ref rect);
					return Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom);
				}
				return Rectangle.Empty;
			}
		}

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06003AA7 RID: 15015 RVA: 0x0010472D File Offset: 0x0010292D
		// (set) Token: 0x06003AA8 RID: 15016 RVA: 0x00104735 File Offset: 0x00102935
		[DefaultValue(ToolBarButtonStyle.PushButton)]
		[SRDescription("ToolBarButtonStyleDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public ToolBarButtonStyle Style
		{
			get
			{
				return this.style;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 1, 4))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ToolBarButtonStyle));
				}
				if (this.style == value)
				{
					return;
				}
				this.style = value;
				this.UpdateButton(true);
			}
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06003AA9 RID: 15017 RVA: 0x00104775 File Offset: 0x00102975
		// (set) Token: 0x06003AAA RID: 15018 RVA: 0x0010477D File Offset: 0x0010297D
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

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06003AAB RID: 15019 RVA: 0x00104786 File Offset: 0x00102986
		// (set) Token: 0x06003AAC RID: 15020 RVA: 0x0010479C File Offset: 0x0010299C
		[Localizable(true)]
		[DefaultValue("")]
		[SRDescription("ToolBarButtonTextDescr")]
		public string Text
		{
			get
			{
				if (this.text != null)
				{
					return this.text;
				}
				return "";
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					value = null;
				}
				if ((value == null && this.text != null) || (value != null && (this.text == null || !this.text.Equals(value))))
				{
					this.text = value;
					this.UpdateButton(WindowsFormsUtils.ContainsMnemonic(this.text), true, true);
				}
			}
		}

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06003AAD RID: 15021 RVA: 0x001047F2 File Offset: 0x001029F2
		// (set) Token: 0x06003AAE RID: 15022 RVA: 0x00104808 File Offset: 0x00102A08
		[Localizable(true)]
		[DefaultValue("")]
		[SRDescription("ToolBarButtonToolTipTextDescr")]
		public string ToolTipText
		{
			get
			{
				if (this.tooltipText != null)
				{
					return this.tooltipText;
				}
				return "";
			}
			set
			{
				this.tooltipText = value;
			}
		}

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06003AAF RID: 15023 RVA: 0x00104811 File Offset: 0x00102A11
		// (set) Token: 0x06003AB0 RID: 15024 RVA: 0x00104819 File Offset: 0x00102A19
		[DefaultValue(true)]
		[Localizable(true)]
		[SRDescription("ToolBarButtonVisibleDescr")]
		public bool Visible
		{
			get
			{
				return this.visible;
			}
			set
			{
				if (this.visible != value)
				{
					this.visible = value;
					this.UpdateButton(false);
				}
			}
		}

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06003AB1 RID: 15025 RVA: 0x00104834 File Offset: 0x00102A34
		internal short Width
		{
			get
			{
				int num = 0;
				ToolBarButtonStyle toolBarButtonStyle = this.Style;
				Size border3DSize = SystemInformation.Border3DSize;
				if (toolBarButtonStyle != ToolBarButtonStyle.Separator)
				{
					using (Graphics graphics = this.parent.CreateGraphicsInternal())
					{
						Size buttonSize = this.parent.buttonSize;
						if (!buttonSize.IsEmpty)
						{
							num = buttonSize.Width;
							goto IL_14D;
						}
						if (this.parent.ImageList != null || !string.IsNullOrEmpty(this.Text))
						{
							Size imageSize = this.parent.ImageSize;
							Size size = Size.Ceiling(graphics.MeasureString(this.Text, this.parent.Font));
							if (this.parent.TextAlign == ToolBarTextAlign.Right)
							{
								if (size.Width == 0)
								{
									num = imageSize.Width + border3DSize.Width * 4;
								}
								else
								{
									num = imageSize.Width + size.Width + border3DSize.Width * 6;
								}
							}
							else if (imageSize.Width > size.Width)
							{
								num = imageSize.Width + border3DSize.Width * 4;
							}
							else
							{
								num = size.Width + border3DSize.Width * 4;
							}
							if (toolBarButtonStyle == ToolBarButtonStyle.DropDownButton && this.parent.DropDownArrows)
							{
								num += 15;
							}
						}
						else
						{
							num = this.parent.ButtonSize.Width;
						}
						goto IL_14D;
					}
				}
				num = border3DSize.Width * 2;
				IL_14D:
				return (short)num;
			}
		}

		// Token: 0x06003AB2 RID: 15026 RVA: 0x001049AC File Offset: 0x00102BAC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.parent != null)
			{
				int num = this.FindButtonIndex();
				if (num != -1)
				{
					this.parent.Buttons.RemoveAt(num);
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06003AB3 RID: 15027 RVA: 0x001049E8 File Offset: 0x00102BE8
		private int FindButtonIndex()
		{
			for (int i = 0; i < this.parent.Buttons.Count; i++)
			{
				if (this.parent.Buttons[i] == this)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003AB4 RID: 15028 RVA: 0x00104A28 File Offset: 0x00102C28
		internal int GetButtonWidth()
		{
			int result = this.Parent.ButtonSize.Width;
			NativeMethods.TBBUTTONINFO tbbuttoninfo = default(NativeMethods.TBBUTTONINFO);
			tbbuttoninfo.cbSize = Marshal.SizeOf(typeof(NativeMethods.TBBUTTONINFO));
			tbbuttoninfo.dwMask = 64;
			int num = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this.Parent, this.Parent.Handle), NativeMethods.TB_GETBUTTONINFO, this.commandId, ref tbbuttoninfo);
			if (num != -1)
			{
				result = (int)tbbuttoninfo.cx;
			}
			return result;
		}

		// Token: 0x06003AB5 RID: 15029 RVA: 0x00104AAA File Offset: 0x00102CAA
		private bool GetPushedState()
		{
			if ((int)this.parent.SendMessage(1034, this.FindButtonIndex(), 0) != 0)
			{
				this.pushed = true;
			}
			else
			{
				this.pushed = false;
			}
			return this.pushed;
		}

		// Token: 0x06003AB6 RID: 15030 RVA: 0x00104AE0 File Offset: 0x00102CE0
		internal NativeMethods.TBBUTTON GetTBBUTTON(int commandId)
		{
			NativeMethods.TBBUTTON result = default(NativeMethods.TBBUTTON);
			result.iBitmap = this.ImageIndexer.ActualIndex;
			result.fsState = 0;
			if (this.enabled)
			{
				result.fsState |= 4;
			}
			if (this.partialPush && this.style == ToolBarButtonStyle.ToggleButton)
			{
				result.fsState |= 16;
			}
			if (this.pushed)
			{
				result.fsState |= 1;
			}
			if (!this.visible)
			{
				result.fsState |= 8;
			}
			switch (this.style)
			{
			case ToolBarButtonStyle.PushButton:
				result.fsStyle = 0;
				break;
			case ToolBarButtonStyle.ToggleButton:
				result.fsStyle = 2;
				break;
			case ToolBarButtonStyle.Separator:
				result.fsStyle = 1;
				break;
			case ToolBarButtonStyle.DropDownButton:
				result.fsStyle = 8;
				break;
			}
			result.dwData = (IntPtr)0;
			result.iString = this.stringIndex;
			this.commandId = commandId;
			result.idCommand = commandId;
			return result;
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x00104BE0 File Offset: 0x00102DE0
		internal NativeMethods.TBBUTTONINFO GetTBBUTTONINFO(bool updateText, int newCommandId)
		{
			NativeMethods.TBBUTTONINFO result = default(NativeMethods.TBBUTTONINFO);
			result.cbSize = Marshal.SizeOf(typeof(NativeMethods.TBBUTTONINFO));
			result.dwMask = 13;
			if (updateText)
			{
				result.dwMask |= 2;
			}
			result.iImage = this.ImageIndexer.ActualIndex;
			if (newCommandId != this.commandId)
			{
				this.commandId = newCommandId;
				result.idCommand = newCommandId;
				result.dwMask |= 32;
			}
			result.fsState = 0;
			if (this.enabled)
			{
				result.fsState |= 4;
			}
			if (this.partialPush && this.style == ToolBarButtonStyle.ToggleButton)
			{
				result.fsState |= 16;
			}
			if (this.pushed)
			{
				result.fsState |= 1;
			}
			if (!this.visible)
			{
				result.fsState |= 8;
			}
			switch (this.style)
			{
			case ToolBarButtonStyle.PushButton:
				result.fsStyle = 0;
				break;
			case ToolBarButtonStyle.ToggleButton:
				result.fsStyle = 2;
				break;
			case ToolBarButtonStyle.Separator:
				result.fsStyle = 1;
				break;
			}
			if (this.text == null)
			{
				result.pszText = Marshal.StringToHGlobalAuto("\0\0");
			}
			else
			{
				string s = this.text;
				this.PrefixAmpersands(ref s);
				result.pszText = Marshal.StringToHGlobalAuto(s);
			}
			return result;
		}

		// Token: 0x06003AB8 RID: 15032 RVA: 0x00104D34 File Offset: 0x00102F34
		private void PrefixAmpersands(ref string value)
		{
			if (value == null || value.Length == 0)
			{
				return;
			}
			if (value.IndexOf('&') < 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < value.Length; i++)
			{
				if (value[i] == '&')
				{
					if (i < value.Length - 1 && value[i + 1] == '&')
					{
						i++;
					}
					stringBuilder.Append("&&");
				}
				else
				{
					stringBuilder.Append(value[i]);
				}
			}
			value = stringBuilder.ToString();
		}

		// Token: 0x06003AB9 RID: 15033 RVA: 0x00104DC3 File Offset: 0x00102FC3
		public override string ToString()
		{
			return "ToolBarButton: " + this.Text + ", Style: " + this.Style.ToString("G");
		}

		// Token: 0x06003ABA RID: 15034 RVA: 0x00104DEF File Offset: 0x00102FEF
		internal void UpdateButton(bool recreate)
		{
			this.UpdateButton(recreate, false, true);
		}

		// Token: 0x06003ABB RID: 15035 RVA: 0x00104DFC File Offset: 0x00102FFC
		private void UpdateButton(bool recreate, bool updateText, bool updatePushedState)
		{
			if (this.style == ToolBarButtonStyle.DropDownButton && this.parent != null && this.parent.DropDownArrows)
			{
				recreate = true;
			}
			if (updatePushedState && this.parent != null && this.parent.IsHandleCreated)
			{
				this.GetPushedState();
			}
			if (this.parent != null)
			{
				int num = this.FindButtonIndex();
				if (num != -1)
				{
					this.parent.InternalSetButton(num, this, recreate, updateText);
				}
			}
		}

		// Token: 0x04002317 RID: 8983
		private string text;

		// Token: 0x04002318 RID: 8984
		private string name;

		// Token: 0x04002319 RID: 8985
		private string tooltipText;

		// Token: 0x0400231A RID: 8986
		private bool enabled = true;

		// Token: 0x0400231B RID: 8987
		private bool visible = true;

		// Token: 0x0400231C RID: 8988
		private bool pushed;

		// Token: 0x0400231D RID: 8989
		private bool partialPush;

		// Token: 0x0400231E RID: 8990
		private int commandId = -1;

		// Token: 0x0400231F RID: 8991
		private ToolBarButton.ToolBarButtonImageIndexer imageIndexer;

		// Token: 0x04002320 RID: 8992
		private ToolBarButtonStyle style = ToolBarButtonStyle.PushButton;

		// Token: 0x04002321 RID: 8993
		private object userData;

		// Token: 0x04002322 RID: 8994
		internal IntPtr stringIndex = (IntPtr)(-1);

		// Token: 0x04002323 RID: 8995
		internal ToolBar parent;

		// Token: 0x04002324 RID: 8996
		internal Menu dropDownMenu;

		// Token: 0x02000729 RID: 1833
		internal class ToolBarButtonImageIndexer : ImageList.Indexer
		{
			// Token: 0x060060E0 RID: 24800 RVA: 0x0018CC17 File Offset: 0x0018AE17
			public ToolBarButtonImageIndexer(ToolBarButton button)
			{
				this.owner = button;
			}

			// Token: 0x17001721 RID: 5921
			// (get) Token: 0x060060E1 RID: 24801 RVA: 0x0018CC26 File Offset: 0x0018AE26
			// (set) Token: 0x060060E2 RID: 24802 RVA: 0x0000704A File Offset: 0x0000524A
			public override ImageList ImageList
			{
				get
				{
					if (this.owner != null && this.owner.parent != null)
					{
						return this.owner.parent.ImageList;
					}
					return null;
				}
				set
				{
				}
			}

			// Token: 0x04004166 RID: 16742
			private ToolBarButton owner;
		}
	}
}
