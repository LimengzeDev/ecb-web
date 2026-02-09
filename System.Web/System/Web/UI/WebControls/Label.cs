using System;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200044C RID: 1100
	[ControlBuilder(typeof(LabelControlBuilder))]
	[ControlValueProperty("Text")]
	[DataBindingHandler("System.Web.UI.Design.TextDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("Text")]
	[ParseChildren(false)]
	[Designer("System.Web.UI.Design.WebControls.LabelDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxData("<{0}:Label runat=\"server\" Text=\"Label\"></{0}:Label>")]
	public class Label : WebControl, ITextControl
	{
		// Token: 0x06003523 RID: 13603 RVA: 0x00085403 File Offset: 0x00083603
		public Label()
		{
		}

		// Token: 0x06003524 RID: 13604 RVA: 0x000AC434 File Offset: 0x000AA634
		internal Label(HtmlTextWriterTag tag) : base(tag)
		{
		}

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06003525 RID: 13605 RVA: 0x000AC440 File Offset: 0x000AA640
		// (set) Token: 0x06003526 RID: 13606 RVA: 0x000AC46D File Offset: 0x000AA66D
		[DefaultValue("")]
		[IDReferenceProperty]
		[TypeConverter(typeof(AssociatedControlConverter))]
		[WebCategory("Accessibility")]
		[WebSysDescription("Label_AssociatedControlID")]
		[Themeable(false)]
		public virtual string AssociatedControlID
		{
			get
			{
				string text = (string)this.ViewState["AssociatedControlID"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["AssociatedControlID"] = value;
			}
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06003527 RID: 13607 RVA: 0x000AC480 File Offset: 0x000AA680
		// (set) Token: 0x06003528 RID: 13608 RVA: 0x000AC4A9 File Offset: 0x000AA6A9
		internal bool AssociatedControlInControlTree
		{
			get
			{
				object obj = this.ViewState["AssociatedControlNotInControlTree"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["AssociatedControlNotInControlTree"] = value;
			}
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06003529 RID: 13609 RVA: 0x000851EC File Offset: 0x000833EC
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x0600352A RID: 13610 RVA: 0x000098C3 File Offset: 0x00007AC3
		internal override bool RequiresLegacyRendering
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x0600352B RID: 13611 RVA: 0x000AC4C1 File Offset: 0x000AA6C1
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				if (this.AssociatedControlID.Length != 0)
				{
					return HtmlTextWriterTag.Label;
				}
				return base.TagKey;
			}
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x0600352C RID: 13612 RVA: 0x000AC4DC File Offset: 0x000AA6DC
		// (set) Token: 0x0600352D RID: 13613 RVA: 0x000A9C8D File Offset: 0x000A7E8D
		[Localizable(true)]
		[Bindable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Label_Text")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual string Text
		{
			get
			{
				object obj = this.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (this.HasControls())
				{
					this.Controls.Clear();
				}
				this.ViewState["Text"] = value;
			}
		}

		// Token: 0x0600352E RID: 13614 RVA: 0x000AC50C File Offset: 0x000AA70C
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			string associatedControlID = this.AssociatedControlID;
			if (associatedControlID.Length != 0)
			{
				if (this.AssociatedControlInControlTree)
				{
					Control control = this.FindControl(associatedControlID);
					if (control == null)
					{
						if (!base.DesignMode)
						{
							throw new HttpException(SR.GetString("LabelForNotFound", new object[]
							{
								associatedControlID,
								this.ID
							}));
						}
					}
					else
					{
						writer.AddAttribute(HtmlTextWriterAttribute.For, control.ClientID);
					}
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.For, associatedControlID);
				}
			}
			base.AddAttributesToRender(writer);
		}

		// Token: 0x0600352F RID: 13615 RVA: 0x000AC588 File Offset: 0x000AA788
		protected override void AddParsedSubObject(object obj)
		{
			if (this.HasControls())
			{
				base.AddParsedSubObject(obj);
				return;
			}
			if (obj is LiteralControl)
			{
				if (this._textSetByAddParsedSubObject)
				{
					this.Text += ((LiteralControl)obj).Text;
				}
				else
				{
					this.Text = ((LiteralControl)obj).Text;
				}
				this._textSetByAddParsedSubObject = true;
				return;
			}
			string text = this.Text;
			if (text.Length != 0)
			{
				this.Text = string.Empty;
				base.AddParsedSubObject(new LiteralControl(text));
			}
			base.AddParsedSubObject(obj);
		}

		// Token: 0x06003530 RID: 13616 RVA: 0x000AC61C File Offset: 0x000AA81C
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				base.LoadViewState(savedState);
				string text = (string)this.ViewState["Text"];
				if (text != null && this.HasControls())
				{
					this.Controls.Clear();
				}
			}
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x000AC65F File Offset: 0x000AA85F
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (base.HasRenderingData())
			{
				base.RenderContents(writer);
				return;
			}
			writer.Write(this.Text);
		}

		// Token: 0x040021B6 RID: 8630
		private bool _textSetByAddParsedSubObject;
	}
}
