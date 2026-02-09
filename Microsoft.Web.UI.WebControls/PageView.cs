using System;
using System.ComponentModel;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000026 RID: 38
	[PersistChildren(true)]
	[ToolboxItem(false)]
	[ParseChildren(false)]
	public class PageView : BaseRichControl
	{
		// Token: 0x0600023F RID: 575 RVA: 0x0000B264 File Offset: 0x0000A264
		public PageView()
		{
			this._OverrideVisible = false;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000B280 File Offset: 0x0000A280
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000B294 File Offset: 0x0000A294
		protected internal MultiPage ParentMultiPage
		{
			get
			{
				return this._Parent;
			}
			set
			{
				this._Parent = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000B2A8 File Offset: 0x0000A2A8
		protected int Index
		{
			get
			{
				MultiPage parentMultiPage = this.ParentMultiPage;
				if (parentMultiPage == null)
				{
					return -1;
				}
				return parentMultiPage.Controls.IndexOf(this);
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000243 RID: 579 RVA: 0x0000B2D0 File Offset: 0x0000A2D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual bool Selected
		{
			get
			{
				MultiPage parentMultiPage = this.ParentMultiPage;
				return parentMultiPage != null && parentMultiPage.SelectedIndex == this.Index;
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000B2F8 File Offset: 0x0000A2F8
		internal void OverrideVisible()
		{
			bool selected = this.Selected;
			if (this.Visible != selected)
			{
				this._OverrideVisible = true;
				this.Visible = selected;
				this._OverrideVisible = false;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000B32C File Offset: 0x0000A32C
		// (set) Token: 0x06000246 RID: 582 RVA: 0x0000B340 File Offset: 0x0000A340
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public override bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				if (!this._OverrideVisible)
				{
					throw new Exception(Util.GetStringResource("MultiPageErrorVisible"));
				}
				base.Visible = value;
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000B36C File Offset: 0x0000A36C
		public virtual void Activate()
		{
			MultiPage parentMultiPage = this.ParentMultiPage;
			if (parentMultiPage != null)
			{
				parentMultiPage.SelectedIndex = this.Index;
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000B390 File Offset: 0x0000A390
		protected override void OnInit(EventArgs e)
		{
			if (this.ParentMultiPage == null)
			{
				throw new Exception(string.Format(BaseRichControl.GetStringResource("InvalidParentTagName"), new object[]
				{
					base.GetType().FullName,
					typeof(MultiPage).FullName
				}));
			}
			base.OnInit(e);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000B3EC File Offset: 0x0000A3EC
		protected override void RenderUpLevelPath(HtmlTextWriter writer)
		{
			this.AddAttributesToRender(writer);
			writer.RenderBeginTag("MPNS:PageView");
			base.RenderUpLevelPath(writer);
			writer.RenderEndTag();
			writer.WriteLine();
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000B420 File Offset: 0x0000A420
		protected override void RenderDownLevelPath(HtmlTextWriter writer)
		{
			this.AddAttributesToRender(writer);
			writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			base.RenderDownLevelPath(writer);
			writer.RenderEndTag();
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000B458 File Offset: 0x0000A458
		protected override void RenderDesignerPath(HtmlTextWriter writer)
		{
			if (this.Visible)
			{
				this.AddAttributesToRender(writer);
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				base.RenderDesignerPath(writer);
				writer.RenderEndTag();
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000B48C File Offset: 0x0000A48C
		protected override void LoadViewState(object state)
		{
			base.LoadViewState(state);
			if (!this.Visible)
			{
				this._OverrideVisible = true;
				this.Visible = true;
				this._OverrideVisible = false;
			}
		}

		// Token: 0x0400005C RID: 92
		private bool _OverrideVisible;

		// Token: 0x0400005D RID: 93
		private MultiPage _Parent;
	}
}
