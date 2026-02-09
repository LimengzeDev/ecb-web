using System;
using System.ComponentModel;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200001B RID: 27
	public class ToolbarButton : ToolbarLabel
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000156 RID: 342 RVA: 0x0000713C File Offset: 0x0000613C
		// (remove) Token: 0x06000157 RID: 343 RVA: 0x00007160 File Offset: 0x00006160
		[ResDescription("ToolbarButtonClickChild")]
		public event ToolbarItemEventHandler ButtonClick;

		// Token: 0x06000158 RID: 344 RVA: 0x00007184 File Offset: 0x00006184
		public ToolbarButton()
		{
			this._HoverStyle = new CssCollection();
			this._SelectedStyle = new CssCollection();
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000071B0 File Offset: 0x000061B0
		public override object Clone()
		{
			ToolbarButton toolbarButton = (ToolbarButton)base.Clone();
			toolbarButton.ButtonClick = this.ButtonClick;
			toolbarButton._HoverStyle = (CssCollection)this._HoverStyle.Clone();
			toolbarButton._SelectedStyle = (CssCollection)this._SelectedStyle.Clone();
			return toolbarButton;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00007204 File Offset: 0x00006204
		protected internal override void SetViewStateDirty()
		{
			base.SetViewStateDirty();
			this.HoverStyle.Dirty = true;
			this.SelectedStyle.Dirty = true;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00007230 File Offset: 0x00006230
		protected internal override void SetViewStateClean()
		{
			base.SetViewStateClean();
			this.HoverStyle.Dirty = false;
			this.SelectedStyle.Dirty = false;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000725C File Offset: 0x0000625C
		protected internal virtual bool OnButtonClick(EventArgs e)
		{
			return this.ButtonClick == null || this.ButtonClick(this, e);
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00007280 File Offset: 0x00006280
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00007294 File Offset: 0x00006294
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("ChildHoverStyle")]
		[Category("Styles")]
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600015F RID: 351 RVA: 0x000072C8 File Offset: 0x000062C8
		// (set) Token: 0x06000160 RID: 352 RVA: 0x000072DC File Offset: 0x000062DC
		[ResDescription("ChildSelectedStyle")]
		[Category("Styles")]
		[DefaultValue(typeof(CssCollection), "")]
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00007310 File Offset: 0x00006310
		protected override string UpLevelTag
		{
			get
			{
				return "ToolbarButton";
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00007324 File Offset: 0x00006324
		protected override void WriteItemAttributes(HtmlTextWriter writer)
		{
			base.WriteItemAttributes(writer);
			string cssText = this.HoverStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.WriteAttribute("hoverstyle", cssText);
			}
			cssText = this.SelectedStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.WriteAttribute("selectedstyle", cssText);
			}
			writer.WriteAttribute("onkeydown", "if (event.keyCode==13){event.returnValue=false}");
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00007394 File Offset: 0x00006394
		protected override void RenderImage(HtmlTextWriter writer, string imageUrl)
		{
			if (this.Enabled)
			{
				this.AddAnchorAttributes(writer);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
			}
			base.RenderImage(writer, imageUrl);
			if (this.Enabled)
			{
				writer.RenderEndTag();
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000073D0 File Offset: 0x000063D0
		protected override void RenderText(HtmlTextWriter writer, string text)
		{
			if (this.Enabled)
			{
				this.AddAnchorAttributes(writer);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
			}
			base.RenderText(writer, text);
			if (this.Enabled)
			{
				writer.RenderEndTag();
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0000740C File Offset: 0x0000640C
		protected virtual string AnchorHref
		{
			get
			{
				return this.ParentToolbar.Page.GetPostBackEventReference(this.ParentToolbar, this.ClientIndex.ToString());
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00007440 File Offset: 0x00006440
		private void AddAnchorAttributes(HtmlTextWriter writer)
		{
			CssCollection currentStyle = this.CurrentStyle;
			writer.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:" + this.AnchorHref);
			if (this.AccessKey != string.Empty)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, this.AccessKey);
			}
			if (this.TabIndex != 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, this.TabIndex.ToString());
			}
			string text = string.Empty;
			string text2 = currentStyle["text-decoration"];
			if (text2 != null)
			{
				text = text + "text-decoration:" + text2 + ";";
			}
			string text3 = currentStyle["cursor"];
			if (text3 != null)
			{
				text = text + "cursor:" + text3 + ";";
			}
			if (text != string.Empty)
			{
				writer.AddAttribute("style", text);
			}
			string text4 = currentStyle["color"];
			if (text4 != null && text4 != string.Empty)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Color, text4);
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00007534 File Offset: 0x00006534
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
				((IStateManager)this.HoverStyle).LoadViewState(array[1]);
				((IStateManager)this.SelectedStyle).LoadViewState(array[2]);
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00007570 File Offset: 0x00006570
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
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

		// Token: 0x06000169 RID: 361 RVA: 0x000075D0 File Offset: 0x000065D0
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IStateManager)this.HoverStyle).TrackViewState();
			((IStateManager)this.SelectedStyle).TrackViewState();
		}

		// Token: 0x04000044 RID: 68
		private CssCollection _HoverStyle;

		// Token: 0x04000045 RID: 69
		private CssCollection _SelectedStyle;
	}
}
