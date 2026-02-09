using System;
using System.ComponentModel;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000017 RID: 23
	[ToolboxItem(false)]
	public abstract class ToolbarItem : BaseChildNode
	{
		// Token: 0x0600011B RID: 283 RVA: 0x000064E8 File Offset: 0x000054E8
		public ToolbarItem()
		{
			this._DefaultStyle = new CssCollection();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00006508 File Offset: 0x00005508
		public override string ToString()
		{
			string text = base.GetType().Name;
			if (this.ID != string.Empty)
			{
				text = text + " - " + this.ID;
			}
			return text;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00006548 File Offset: 0x00005548
		public override object Clone()
		{
			ToolbarItem toolbarItem = (ToolbarItem)base.Clone();
			toolbarItem._DefaultStyle = (CssCollection)this._DefaultStyle.Clone();
			return toolbarItem;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00006578 File Offset: 0x00005578
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual Toolbar ParentToolbar
		{
			get
			{
				return this._Parent;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600011F RID: 287 RVA: 0x0000658C File Offset: 0x0000558C
		public override object Parent
		{
			get
			{
				return this.ParentToolbar;
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000065A0 File Offset: 0x000055A0
		internal void SetParentToolbar(Toolbar parent)
		{
			this._Parent = parent;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000065B4 File Offset: 0x000055B4
		protected internal override void SetViewStateDirty()
		{
			base.SetViewStateDirty();
			this.DefaultStyle.Dirty = true;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000065D4 File Offset: 0x000055D4
		protected internal override void SetViewStateClean()
		{
			base.SetViewStateClean();
			this.DefaultStyle.Dirty = false;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000123 RID: 291 RVA: 0x000065F4 File Offset: 0x000055F4
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00006624 File Offset: 0x00005624
		[Category("Behavior")]
		[ResDescription("BaseAccessKey")]
		[DefaultValue("")]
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00006644 File Offset: 0x00005644
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00006670 File Offset: 0x00005670
		[DefaultValue(true)]
		[Category("Behavior")]
		[ResDescription("BaseEnabled")]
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00006694 File Offset: 0x00005694
		// (set) Token: 0x06000128 RID: 296 RVA: 0x000066C0 File Offset: 0x000056C0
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000129 RID: 297 RVA: 0x000066E4 File Offset: 0x000056E4
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00006714 File Offset: 0x00005714
		[ResDescription("BaseToolTip")]
		[DefaultValue("")]
		[Category("Appearance")]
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00006734 File Offset: 0x00005734
		protected Orientation Orientation
		{
			get
			{
				if (this.ParentToolbar != null)
				{
					return this.ParentToolbar.Orientation;
				}
				return Orientation.Horizontal;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00006758 File Offset: 0x00005758
		// (set) Token: 0x0600012D RID: 301 RVA: 0x0000676C File Offset: 0x0000576C
		[Category("Styles")]
		[ResDescription("ChildDefaultStyle")]
		[DefaultValue(typeof(CssCollection), "")]
		[PersistenceMode(PersistenceMode.Attribute)]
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600012E RID: 302 RVA: 0x000067A0 File Offset: 0x000057A0
		protected virtual CssCollection CurrentStyle
		{
			get
			{
				CssCollection cssCollection = new CssCollection();
				cssCollection.Add("padding", "2px");
				cssCollection.Add("border-style", "solid");
				cssCollection.Add("border-color", "#D0D0D0");
				cssCollection.Add("border-width", "1px");
				if (this.ParentToolbar != null)
				{
					cssCollection.Merge(this.ParentToolbar.DefaultStyle, true);
				}
				cssCollection.Merge(this.DefaultStyle, true);
				return cssCollection;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000681C File Offset: 0x0000581C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual int Index
		{
			get
			{
				if (this.ParentToolbar != null)
				{
					return this.ParentToolbar.Items.IndexOf(this);
				}
				return -1;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00006844 File Offset: 0x00005844
		protected virtual int ClientIndex
		{
			get
			{
				if (this.ParentToolbar != null)
				{
					return this.ParentToolbar.Items.FlatIndexOf(this);
				}
				return -1;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000131 RID: 305
		protected abstract string UpLevelTag { get; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000132 RID: 306 RVA: 0x0000686C File Offset: 0x0000586C
		protected virtual bool HasUpLevelContent
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000687C File Offset: 0x0000587C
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

		// Token: 0x06000134 RID: 308 RVA: 0x00006910 File Offset: 0x00005910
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

		// Token: 0x06000135 RID: 309 RVA: 0x000069A4 File Offset: 0x000059A4
		protected virtual void WriteItemAttributes(HtmlTextWriter writer)
		{
			string cssText = this.DefaultStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.WriteAttribute("defaultStyle", cssText);
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000069D8 File Offset: 0x000059D8
		protected override void RenderUpLevelPath(HtmlTextWriter writer)
		{
			writer.WriteBeginTag("TBNS:" + this.UpLevelTag);
			this.WriteAttributes(writer);
			this.WriteItemAttributes(writer);
			if (this.HasUpLevelContent)
			{
				writer.Write('>');
				this.UpLevelContent(writer);
				writer.WriteEndTag("TBNS:" + this.UpLevelTag);
			}
			else
			{
				writer.Write(" /" + '>');
			}
			writer.WriteLine();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00006A58 File Offset: 0x00005A58
		protected virtual void UpLevelContent(HtmlTextWriter writer)
		{
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00006A68 File Offset: 0x00005A68
		protected override void RenderDownLevelPath(HtmlTextWriter writer)
		{
			if (this.Orientation == Orientation.Vertical)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			}
			HtmlInlineWriter htmlInlineWriter = (writer is HtmlInlineWriter) ? ((HtmlInlineWriter)writer) : new HtmlInlineWriter(writer);
			this.CurrentStyle.AddAttributesToRender(htmlInlineWriter);
			htmlInlineWriter.AddAttribute(HtmlTextWriterAttribute.Nowrap, null);
			htmlInlineWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			this.DownLevelContent(htmlInlineWriter);
			htmlInlineWriter.RenderEndTag();
			if (this.Orientation == Orientation.Vertical)
			{
				writer.RenderEndTag();
			}
			writer.WriteLine();
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00006ADC File Offset: 0x00005ADC
		protected virtual void DownLevelContent(HtmlTextWriter writer)
		{
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00006AEC File Offset: 0x00005AEC
		protected override void RenderDesignerPath(HtmlTextWriter writer)
		{
			this.CurrentStyle.AddAttributesToRender(writer);
			writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, null);
			if (this.Orientation == Orientation.Vertical)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			this.DesignerContent(writer);
			writer.RenderEndTag();
			if (this.Orientation == Orientation.Vertical)
			{
				writer.RenderEndTag();
			}
			writer.WriteLine();
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00006B4C File Offset: 0x00005B4C
		protected virtual void DesignerContent(HtmlTextWriter writer)
		{
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00006B5C File Offset: 0x00005B5C
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
				if (array.Length > 1)
				{
					((IStateManager)this.DefaultStyle).LoadViewState(array[1]);
				}
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00006B90 File Offset: 0x00005B90
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = ((IStateManager)this.DefaultStyle).SaveViewState();
			if (obj2 != null)
			{
				return new object[]
				{
					obj,
					obj2
				};
			}
			if (obj != null)
			{
				return new object[]
				{
					obj
				};
			}
			return null;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00006BD8 File Offset: 0x00005BD8
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IStateManager)this.DefaultStyle).TrackViewState();
		}

		// Token: 0x04000041 RID: 65
		private Toolbar _Parent;

		// Token: 0x04000042 RID: 66
		private CssCollection _DefaultStyle;
	}
}
