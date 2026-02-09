using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Web.UI;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200002A RID: 42
	[ToolboxItem(false)]
	public abstract class TabItem : BaseChildNode
	{
		// Token: 0x06000293 RID: 659 RVA: 0x0000C78C File Offset: 0x0000B78C
		public TabItem()
		{
			this._DefaultStyle = new CssCollection();
			this._HoverStyle = new CssCollection();
			this._SelectedStyle = new CssCollection();
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000C7C0 File Offset: 0x0000B7C0
		public override string ToString()
		{
			string text = base.GetType().Name;
			if (this.ID != string.Empty)
			{
				text = text + " - " + this.ID;
			}
			return text;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000C800 File Offset: 0x0000B800
		public override object Clone()
		{
			TabItem tabItem = (TabItem)base.Clone();
			tabItem._DefaultStyle = (CssCollection)this._DefaultStyle.Clone();
			tabItem._HoverStyle = (CssCollection)this._HoverStyle.Clone();
			tabItem._SelectedStyle = (CssCollection)this._SelectedStyle.Clone();
			return tabItem;
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000C85C File Offset: 0x0000B85C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TabStrip ParentTabStrip
		{
			get
			{
				return this._Parent;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000C870 File Offset: 0x0000B870
		public override object Parent
		{
			get
			{
				return this.ParentTabStrip;
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000C884 File Offset: 0x0000B884
		internal void SetParentTabStrip(TabStrip parent)
		{
			this._Parent = parent;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000C898 File Offset: 0x0000B898
		protected internal override void SetViewStateDirty()
		{
			base.SetViewStateDirty();
			this.DefaultStyle.Dirty = true;
			this.HoverStyle.Dirty = true;
			this.SelectedStyle.Dirty = true;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000C8D0 File Offset: 0x0000B8D0
		protected internal override void SetViewStateClean()
		{
			base.SetViewStateClean();
			this.DefaultStyle.Dirty = false;
			this.HoverStyle.Dirty = false;
			this.SelectedStyle.Dirty = false;
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600029B RID: 667 RVA: 0x0000C908 File Offset: 0x0000B908
		// (set) Token: 0x0600029C RID: 668 RVA: 0x0000C938 File Offset: 0x0000B938
		[ResDescription("BaseAccessKey")]
		[DefaultValue("")]
		[Category("Behavior")]
		public virtual string AccessKey
		{
			get
			{
				object obj = base.ViewState["AccessKey"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["AccessKey"] = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000C958 File Offset: 0x0000B958
		// (set) Token: 0x0600029E RID: 670 RVA: 0x0000C984 File Offset: 0x0000B984
		[Category("Behavior")]
		[ResDescription("BaseEnabled")]
		[DefaultValue(true)]
		public virtual bool Enabled
		{
			get
			{
				object obj = base.ViewState["Enabled"];
				return obj == null || (bool)obj;
			}
			set
			{
				base.ViewState["Enabled"] = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000C9A8 File Offset: 0x0000B9A8
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000C9D4 File Offset: 0x0000B9D4
		[Category("Behavior")]
		[DefaultValue(0)]
		[ResDescription("BaseTabIndex")]
		public virtual short TabIndex
		{
			get
			{
				object obj = base.ViewState["TabIndex"];
				if (obj != null)
				{
					return (short)obj;
				}
				return 0;
			}
			set
			{
				base.ViewState["TabIndex"] = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000C9F8 File Offset: 0x0000B9F8
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000CA28 File Offset: 0x0000BA28
		[Category("Appearance")]
		[ResDescription("BaseToolTip")]
		[DefaultValue("")]
		public virtual string ToolTip
		{
			get
			{
				object obj = base.ViewState["ToolTip"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ToolTip"] = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000CA48 File Offset: 0x0000BA48
		protected Orientation Orientation
		{
			get
			{
				if (this.ParentTabStrip != null)
				{
					return this.ParentTabStrip.Orientation;
				}
				return Orientation.Horizontal;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000CA6C File Offset: 0x0000BA6C
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000CA9C File Offset: 0x0000BA9C
		[ResDescription("ItemText")]
		[Category("Appearance")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public string Text
		{
			get
			{
				string text = (string)base.ViewState["Text"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000CABC File Offset: 0x0000BABC
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000CAEC File Offset: 0x0000BAEC
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("DefaultImageUrl")]
		[Category("Appearance")]
		[Editor(typeof(ObjectImageUrlEditor), typeof(UITypeEditor))]
		public string DefaultImageUrl
		{
			get
			{
				object obj = base.ViewState["DefaultImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DefaultImageUrl"] = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000CB0C File Offset: 0x0000BB0C
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000CB3C File Offset: 0x0000BB3C
		[PersistenceMode(PersistenceMode.Attribute)]
		[DefaultValue("")]
		[Editor(typeof(ObjectImageUrlEditor), typeof(UITypeEditor))]
		[Category("Appearance")]
		[ResDescription("HoverImageUrl")]
		public string HoverImageUrl
		{
			get
			{
				object obj = base.ViewState["HoverImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["HoverImageUrl"] = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000CB5C File Offset: 0x0000BB5C
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0000CB8C File Offset: 0x0000BB8C
		[Editor(typeof(ObjectImageUrlEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Category("Appearance")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("SelectedImageUrl")]
		public string SelectedImageUrl
		{
			get
			{
				object obj = base.ViewState["SelectedImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["SelectedImageUrl"] = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000CBAC File Offset: 0x0000BBAC
		// (set) Token: 0x060002AD RID: 685 RVA: 0x0000CBC0 File Offset: 0x0000BBC0
		[Category("Appearance")]
		[DefaultValue(typeof(CssCollection), "")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("ChildDefaultStyle")]
		public CssCollection DefaultStyle
		{
			get
			{
				return this._DefaultStyle;
			}
			set
			{
				this._DefaultStyle = value;
				if (((IStateManager)this).IsTrackingViewState)
				{
					((IStateManager)this._DefaultStyle).TrackViewState();
					this._DefaultStyle.Dirty = true;
				}
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000CBF4 File Offset: 0x0000BBF4
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000CC08 File Offset: 0x0000BC08
		[Category("Appearance")]
		[ResDescription("ChildHoverStyle")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[DefaultValue(typeof(CssCollection), "")]
		public CssCollection HoverStyle
		{
			get
			{
				return this._HoverStyle;
			}
			set
			{
				this._HoverStyle = value;
				if (((IStateManager)this).IsTrackingViewState)
				{
					((IStateManager)this._HoverStyle).TrackViewState();
					this._HoverStyle.Dirty = true;
				}
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000CC3C File Offset: 0x0000BC3C
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x0000CC50 File Offset: 0x0000BC50
		[Category("Appearance")]
		[DefaultValue(typeof(CssCollection), "")]
		[ResDescription("ChildSelectedStyle")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public CssCollection SelectedStyle
		{
			get
			{
				return this._SelectedStyle;
			}
			set
			{
				this._SelectedStyle = value;
				if (((IStateManager)this).IsTrackingViewState)
				{
					((IStateManager)this._SelectedStyle).TrackViewState();
					this._SelectedStyle.Dirty = true;
				}
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000CC84 File Offset: 0x0000BC84
		protected virtual string CurrentImageUrl
		{
			get
			{
				TabStrip parentTabStrip = this.ParentTabStrip;
				bool flag = this is TabSeparator;
				if (this.Active && this.SelectedImageUrl != string.Empty)
				{
					return this.SelectedImageUrl;
				}
				if (this.Active && flag && parentTabStrip != null && parentTabStrip.SepSelectedImageUrl != string.Empty)
				{
					return parentTabStrip.SepSelectedImageUrl;
				}
				if (this.DefaultImageUrl != string.Empty)
				{
					return this.DefaultImageUrl;
				}
				if (flag && parentTabStrip != null && parentTabStrip.SepDefaultImageUrl != string.Empty)
				{
					return parentTabStrip.SepDefaultImageUrl;
				}
				return string.Empty;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000CD28 File Offset: 0x0000BD28
		protected CssCollection CurrentStyle
		{
			get
			{
				CssCollection cssCollection = new CssCollection();
				bool flag = this is Tab;
				bool flag2 = !flag && this is TabSeparator;
				CssCollection cssCollection2 = null;
				CssCollection cssCollection3 = null;
				CssCollection cssCollection4 = null;
				CssCollection cssCollection5 = null;
				TabStrip parentTabStrip = this.ParentTabStrip;
				if (flag)
				{
					cssCollection4 = new CssCollection();
					cssCollection4["background-color"] = "#D0D0D0";
					if (parentTabStrip != null && parentTabStrip.Style["color"] != null)
					{
						cssCollection4["color"] = parentTabStrip.Style["color"];
					}
					else if (parentTabStrip != null && parentTabStrip.ForeColor != Color.Empty)
					{
						cssCollection4["color"] = ColorTranslator.ToHtml(parentTabStrip.ForeColor);
					}
					else
					{
						cssCollection4["color"] = "#000000";
					}
					cssCollection5 = new CssCollection();
					cssCollection5["background-color"] = "#FFFFFF";
				}
				if (parentTabStrip != null)
				{
					if (flag)
					{
						cssCollection2 = parentTabStrip.TabDefaultStyle;
						cssCollection3 = parentTabStrip.TabSelectedStyle;
					}
					else if (flag2)
					{
						cssCollection2 = parentTabStrip.SepDefaultStyle;
						cssCollection3 = parentTabStrip.SepSelectedStyle;
					}
				}
				if (cssCollection4 != null)
				{
					cssCollection.Merge(cssCollection4, true);
				}
				if (cssCollection2 != null)
				{
					cssCollection.Merge(cssCollection2, true);
				}
				cssCollection.Merge(this.DefaultStyle, true);
				if (this.Active)
				{
					if (cssCollection5 != null)
					{
						cssCollection.Merge(cssCollection5, true);
					}
					if (cssCollection3 != null)
					{
						cssCollection.Merge(cssCollection3, true);
					}
					cssCollection.Merge(this.SelectedStyle, true);
				}
				return cssCollection;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000CE9C File Offset: 0x0000BE9C
		internal virtual bool Active
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002B5 RID: 693
		protected abstract string UpLevelTag { get; }

		// Token: 0x060002B6 RID: 694 RVA: 0x0000CEAC File Offset: 0x0000BEAC
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (this.AccessKey != string.Empty)
			{
				writer.AddAttribute("accesskey", this.AccessKey);
			}
			if (!this.Enabled)
			{
				writer.AddAttribute("disabled", "true");
			}
			if (this.TabIndex != 0)
			{
				writer.AddAttribute("tabindex", this.TabIndex.ToString());
			}
			if (this.ToolTip != string.Empty)
			{
				writer.AddAttribute("title", this.ToolTip);
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000CF40 File Offset: 0x0000BF40
		protected override void WriteAttributes(HtmlTextWriter writer)
		{
			base.WriteAttributes(writer);
			if (this.AccessKey != string.Empty)
			{
				writer.WriteAttribute("accesskey", this.AccessKey);
			}
			if (!this.Enabled)
			{
				writer.WriteAttribute("disabled", "true");
			}
			if (this.TabIndex != 0)
			{
				writer.WriteAttribute("tabindex", this.TabIndex.ToString());
			}
			if (this.ToolTip != string.Empty)
			{
				writer.WriteAttribute("title", this.ToolTip);
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000CFD4 File Offset: 0x0000BFD4
		protected virtual void WriteItemAttributes(HtmlTextWriter writer)
		{
			if (this.DefaultImageUrl != string.Empty)
			{
				writer.WriteAttribute("defaultImageUrl", this.DefaultImageUrl);
			}
			if (this.HoverImageUrl != string.Empty)
			{
				writer.WriteAttribute("hoverImageUrl", this.HoverImageUrl);
			}
			if (this.SelectedImageUrl != string.Empty)
			{
				writer.WriteAttribute("selectedImageUrl", this.SelectedImageUrl);
			}
			string cssText = this.DefaultStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.WriteAttribute("defaultStyle", cssText);
			}
			cssText = this.HoverStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.WriteAttribute("hoverStyle", cssText);
			}
			cssText = this.SelectedStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.WriteAttribute("selectedStyle", cssText);
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000D0BC File Offset: 0x0000C0BC
		protected override void RenderUpLevelPath(HtmlTextWriter writer)
		{
			writer.WriteBeginTag("TSNS:" + this.UpLevelTag);
			this.WriteAttributes(writer);
			this.WriteItemAttributes(writer);
			if (this.Text != string.Empty)
			{
				writer.Write('>');
				writer.Write(this.Text);
				writer.WriteEndTag("TSNS:" + this.UpLevelTag);
			}
			else
			{
				writer.Write(" /" + '>');
			}
			writer.WriteLine();
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000D148 File Offset: 0x0000C148
		protected virtual void RenderImage(HtmlTextWriter writer, string imageUrl)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Src, imageUrl);
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000D184 File Offset: 0x0000C184
		protected virtual void RenderText(HtmlTextWriter writer, string text)
		{
			writer.Write(text);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000D198 File Offset: 0x0000C198
		private void RenderContents(HtmlTextWriter writer)
		{
			string currentImageUrl = this.CurrentImageUrl;
			bool flag = currentImageUrl != string.Empty && this.Text != string.Empty;
			if (flag)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
				writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
				writer.RenderBeginTag(HtmlTextWriterTag.Table);
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, null);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
			}
			if (currentImageUrl != string.Empty)
			{
				this.RenderImage(writer, currentImageUrl);
			}
			if (flag)
			{
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, null);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
			}
			if (this.Text != string.Empty)
			{
				this.RenderText(writer, this.Text);
			}
			if (flag)
			{
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			if (currentImageUrl == string.Empty && this.Text == string.Empty)
			{
				this.RenderText(writer, "&nbsp;");
			}
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000D2A4 File Offset: 0x0000C2A4
		protected virtual void DownLevelContent(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000D2B8 File Offset: 0x0000C2B8
		protected override void RenderDownLevelPath(HtmlTextWriter htmlWriter)
		{
			HtmlInlineWriter htmlInlineWriter = new HtmlInlineWriter(htmlWriter);
			if (this.Orientation == Orientation.Vertical)
			{
				htmlInlineWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
			}
			this.CurrentStyle.AddAttributesToRender(htmlInlineWriter);
			htmlInlineWriter.AddAttribute(HtmlTextWriterAttribute.Nowrap, null);
			if (!this.Enabled)
			{
				htmlInlineWriter.AddAttribute(HtmlTextWriterAttribute.Disabled, "true");
			}
			if (this.ToolTip != string.Empty)
			{
				htmlInlineWriter.AddAttribute(HtmlTextWriterAttribute.Title, this.ToolTip);
			}
			htmlInlineWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			this.DownLevelContent(htmlInlineWriter);
			htmlInlineWriter.RenderEndTag();
			htmlInlineWriter.AllowNewLine = true;
			htmlInlineWriter.WriteLine();
			if (this.Orientation == Orientation.Vertical)
			{
				htmlInlineWriter.RenderEndTag();
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000D358 File Offset: 0x0000C358
		protected virtual void DesignerContent(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000D36C File Offset: 0x0000C36C
		protected override void RenderDesignerPath(HtmlTextWriter htmlWriter)
		{
			HtmlInlineWriter htmlInlineWriter = new HtmlInlineWriter(htmlWriter);
			if (this.Orientation == Orientation.Vertical)
			{
				htmlInlineWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
			}
			this.CurrentStyle.AddAttributesToRender(htmlInlineWriter);
			htmlInlineWriter.AddAttribute(HtmlTextWriterAttribute.Nowrap, null);
			htmlInlineWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			this.DesignerContent(htmlInlineWriter);
			htmlInlineWriter.RenderEndTag();
			htmlInlineWriter.AllowNewLine = true;
			htmlInlineWriter.WriteLine();
			if (this.Orientation == Orientation.Vertical)
			{
				htmlInlineWriter.RenderEndTag();
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000D3D8 File Offset: 0x0000C3D8
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
				((IStateManager)this.DefaultStyle).LoadViewState(array[1]);
				((IStateManager)this.HoverStyle).LoadViewState(array[2]);
				((IStateManager)this.SelectedStyle).LoadViewState(array[3]);
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000D424 File Offset: 0x0000C424
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				((IStateManager)this.DefaultStyle).SaveViewState(),
				((IStateManager)this.HoverStyle).SaveViewState(),
				((IStateManager)this.SelectedStyle).SaveViewState()
			};
			foreach (object obj in array)
			{
				if (obj != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000D490 File Offset: 0x0000C490
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IStateManager)this.DefaultStyle).TrackViewState();
			((IStateManager)this.HoverStyle).TrackViewState();
			((IStateManager)this.SelectedStyle).TrackViewState();
		}

		// Token: 0x04000073 RID: 115
		private TabStrip _Parent;

		// Token: 0x04000074 RID: 116
		private CssCollection _DefaultStyle;

		// Token: 0x04000075 RID: 117
		private CssCollection _HoverStyle;

		// Token: 0x04000076 RID: 118
		private CssCollection _SelectedStyle;
	}
}
