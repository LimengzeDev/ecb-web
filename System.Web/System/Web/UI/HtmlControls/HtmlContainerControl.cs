using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000343 RID: 835
	public abstract class HtmlContainerControl : HtmlControl
	{
		// Token: 0x06002681 RID: 9857 RVA: 0x0007E52A File Offset: 0x0007C72A
		protected HtmlContainerControl() : this("span")
		{
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x0007E537 File Offset: 0x0007C737
		public HtmlContainerControl(string tag) : base(tag)
		{
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06002683 RID: 9859 RVA: 0x0007E540 File Offset: 0x0007C740
		// (set) Token: 0x06002684 RID: 9860 RVA: 0x0007E5DD File Offset: 0x0007C7DD
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[HtmlControlPersistable(false)]
		public virtual string InnerHtml
		{
			get
			{
				if (base.IsLiteralContent())
				{
					return ((LiteralControl)this.Controls[0]).Text;
				}
				if (this.HasControls() && this.Controls.Count == 1 && this.Controls[0] is DataBoundLiteralControl)
				{
					return ((DataBoundLiteralControl)this.Controls[0]).Text;
				}
				if (this.Controls.Count == 0)
				{
					return string.Empty;
				}
				throw new HttpException(SR.GetString("Inner_Content_not_literal", new object[]
				{
					this.ID
				}));
			}
			set
			{
				this.Controls.Clear();
				this.Controls.Add(new LiteralControl(value));
				this.ViewState["innerhtml"] = value;
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06002685 RID: 9861 RVA: 0x0007E60C File Offset: 0x0007C80C
		// (set) Token: 0x06002686 RID: 9862 RVA: 0x0007E619 File Offset: 0x0007C819
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[HtmlControlPersistable(false)]
		public virtual string InnerText
		{
			get
			{
				return HttpUtility.HtmlDecode(this.InnerHtml);
			}
			set
			{
				this.InnerHtml = HttpUtility.HtmlEncode(value);
			}
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x00059E44 File Offset: 0x00058044
		protected override ControlCollection CreateControlCollection()
		{
			return new ControlCollection(this);
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x0007E628 File Offset: 0x0007C828
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				base.LoadViewState(savedState);
				string text = (string)this.ViewState["innerhtml"];
				if (text != null)
				{
					this.Controls.Clear();
					this.Controls.Add(new LiteralControl(text));
				}
			}
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x0007E674 File Offset: 0x0007C874
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderBeginTag(writer);
			this.RenderChildren(writer);
			this.RenderEndTag(writer);
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x0007E68B File Offset: 0x0007C88B
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			this.ViewState.Remove("innerhtml");
			base.RenderAttributes(writer);
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x0007E6A4 File Offset: 0x0007C8A4
		protected virtual void RenderEndTag(HtmlTextWriter writer)
		{
			writer.WriteEndTag(this.TagName);
		}
	}
}
