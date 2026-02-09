using System;
using System.ComponentModel;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000023 RID: 35
	[ParseChildren(true, "Controls")]
	[ToolboxBitmap(typeof(MultiPage))]
	[ToolboxData("<{0}:MultiPage runat=server></{0}:MultiPage>")]
	[Designer(typeof(MultiPageDesigner))]
	[DefaultEvent("SelectedIndexChange")]
	[ControlBuilder(typeof(MultiPageControlBuilder))]
	public class MultiPage : BasePostBackControl
	{
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000223 RID: 547 RVA: 0x0000ABD0 File Offset: 0x00009BD0
		// (remove) Token: 0x06000224 RID: 548 RVA: 0x0000ABF4 File Offset: 0x00009BF4
		public event EventHandler SelectedIndexChange;

		// Token: 0x06000225 RID: 549 RVA: 0x0000AC18 File Offset: 0x00009C18
		public MultiPage()
		{
			this._CachedSelectedIndex = -1;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000AC34 File Offset: 0x00009C34
		protected override ControlCollection CreateControlCollection()
		{
			return new PageViewCollection(this);
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000AC48 File Offset: 0x00009C48
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public override ControlCollection Controls
		{
			get
			{
				return base.Controls;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000AC5C File Offset: 0x00009C5C
		// (set) Token: 0x06000229 RID: 553 RVA: 0x0000ACC4 File Offset: 0x00009CC4
		[DefaultValue(0)]
		[Category("Behavior")]
		[ResDescription("MultiPageSelectedIndex")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public int SelectedIndex
		{
			get
			{
				if (this.Controls.Count == 0)
				{
					return -1;
				}
				int num = 0;
				object obj = this.ViewState["SelectedIndex"];
				if (obj != null)
				{
					num = (int)obj;
				}
				if (num < 0 || num >= this.Controls.Count)
				{
					if (obj != null)
					{
						this.ViewState["SelectedIndex"] = 0;
					}
					return 0;
				}
				return num;
			}
			set
			{
				if (this.Controls.Count == 0)
				{
					this._CachedSelectedIndex = value;
					return;
				}
				if (value < 0 || value >= this.Controls.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.ViewState["SelectedIndex"] = value;
				PageView selectedPage = this.SelectedPage;
				if (selectedPage != null && !selectedPage.Visible)
				{
					this.ViewState["SelectedIndex"] = -1;
					return;
				}
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000AD40 File Offset: 0x00009D40
		[Browsable(false)]
		private PageView SelectedPage
		{
			get
			{
				int selectedIndex = this.SelectedIndex;
				if (selectedIndex >= 0 && selectedIndex < this.Controls.Count)
				{
					return (PageView)this.Controls[this.SelectedIndex];
				}
				return null;
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000AD80 File Offset: 0x00009D80
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is PageView)
			{
				base.AddParsedSubObject(obj);
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000AD9C File Offset: 0x00009D9C
		protected virtual void OnSelectedIndexChange(EventArgs e)
		{
			if (this.SelectedIndexChange != null)
			{
				this.SelectedIndexChange(this, e);
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000ADC0 File Offset: 0x00009DC0
		protected override bool ProcessData(string szData)
		{
			try
			{
				int num = Convert.ToInt32(szData);
				if (this.SelectedIndex != num)
				{
					this.SelectedIndex = num;
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000AE0C File Offset: 0x00009E0C
		protected override void RaisePostDataChangedEvent()
		{
			this.FireSelectedIndexChangeEvent();
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000AE20 File Offset: 0x00009E20
		internal void FireSelectedIndexChangeEvent()
		{
			this.OnSelectedIndexChange(new EventArgs());
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000AE38 File Offset: 0x00009E38
		protected override void OnInit(EventArgs e)
		{
			if (this._CachedSelectedIndex >= 0)
			{
				this.SelectedIndex = this._CachedSelectedIndex;
			}
			else if (this.Controls.Count > 0)
			{
				this.SelectedIndex = 0;
			}
			base.OnInit(e);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000AE78 File Offset: 0x00009E78
		protected override void OnPreRender(EventArgs e)
		{
			if (!this.IsUpLevelBrowser)
			{
				foreach (object obj in this.Controls)
				{
					Control control = (Control)obj;
					((PageView)control).OverrideVisible();
				}
			}
			if (this.NeedHelper)
			{
				this.HelperData = this.SelectedIndex.ToString();
			}
			base.OnPreRender(e);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000AF0C File Offset: 0x00009F0C
		protected override void RenderUpLevelPath(HtmlTextWriter writer)
		{
			writer.Write("<?XML:NAMESPACE PREFIX=\"MPNS\" /><?IMPORT NAMESPACE=\"MPNS\" IMPLEMENTATION=\"" + base.AddPathToFilename("multipage.htc") + "\" />");
			writer.WriteLine();
			this.AddAttributesToRender(writer);
			writer.AddAttribute("selectedIndex", this.SelectedIndex.ToString());
			writer.AddAttribute("onSelectedIndexChange", "JScript:" + this.ClientHelperID + ".value=event.selectedIndex");
			writer.RenderBeginTag("MPNS:MultiPage");
			base.RenderUpLevelPath(writer);
			writer.RenderEndTag();
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000AF98 File Offset: 0x00009F98
		protected override void RenderDownLevelPath(HtmlTextWriter writer)
		{
			if (this.Width == Unit.Empty)
			{
				this.Width = Unit.Percentage(100.0);
			}
			this.AddAttributesToRender(writer);
			string text = Util.ExtractNumberString(base.Style["padding"]);
			if (text != string.Empty)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, text);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			PageView selectedPage = this.SelectedPage;
			if (selectedPage != null)
			{
				selectedPage.RenderControl(writer);
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000B02C File Offset: 0x0000A02C
		protected override void RenderDesignerPath(HtmlTextWriter writer)
		{
			if (this.Width == Unit.Empty)
			{
				this.Width = Unit.Percentage(100.0);
			}
			this.AddAttributesToRender(writer);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			PageView selectedPage = this.SelectedPage;
			if (selectedPage != null)
			{
				selectedPage.RenderControl(writer);
			}
			writer.RenderEndTag();
		}

		// Token: 0x0400005B RID: 91
		private int _CachedSelectedIndex;
	}
}
