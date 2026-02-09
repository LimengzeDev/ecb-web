using System;
using System.ComponentModel;
using System.Linq;
using System.Web.ModelBinding;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200036A RID: 874
	[ToolboxData("<{0}:ModelErrorMessage runat=\"server\" Key=\"ModelStateKey\"></{0}:ModelErrorMessage>")]
	[DefaultProperty("Key")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	public class ModelErrorMessage : Label
	{
		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06002860 RID: 10336 RVA: 0x000828B0 File Offset: 0x00080AB0
		// (set) Token: 0x06002861 RID: 10337 RVA: 0x000828DD File Offset: 0x00080ADD
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("ModelErrorMessage_ModelStateKey")]
		[DefaultValue("")]
		public string ModelStateKey
		{
			get
			{
				object obj = this.ViewState["ModelStateKey"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ModelStateKey"] = value;
			}
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06002862 RID: 10338 RVA: 0x000828F0 File Offset: 0x00080AF0
		// (set) Token: 0x06002863 RID: 10339 RVA: 0x000828F8 File Offset: 0x00080AF8
		[DefaultValue("")]
		[IDReferenceProperty]
		[WebCategory("Behavior")]
		[WebSysDescription("ModelErrorMessage_AssociatedControlID")]
		[Themeable(false)]
		public override string AssociatedControlID
		{
			get
			{
				return base.AssociatedControlID;
			}
			set
			{
				base.AssociatedControlID = value;
			}
		}

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06002864 RID: 10340 RVA: 0x00082904 File Offset: 0x00080B04
		// (set) Token: 0x06002865 RID: 10341 RVA: 0x0008292D File Offset: 0x00080B2D
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(false)]
		[WebSysDescription("ModelErrorMessage_SetFocusOnError")]
		public bool SetFocusOnError
		{
			get
			{
				object obj = this.ViewState["SetFocusOnError"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["SetFocusOnError"] = value;
			}
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06002866 RID: 10342 RVA: 0x00082945 File Offset: 0x00080B45
		// (set) Token: 0x06002867 RID: 10343 RVA: 0x0008294D File Offset: 0x00080B4D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[PersistenceMode(PersistenceMode.Attribute)]
		public override string Text { get; set; }

		// Token: 0x06002868 RID: 10344 RVA: 0x00082958 File Offset: 0x00080B58
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			ModelState modelState;
			if (this.Page != null && this.Page.ModelState.TryGetValue(this.ModelStateKey, out modelState))
			{
				ModelError modelError2 = modelState.Errors.FirstOrDefault((ModelError modelError) => !string.IsNullOrEmpty(modelError.ErrorMessage));
				if (modelError2 != null)
				{
					this.Text = HttpUtility.HtmlEncode(modelError2.ErrorMessage);
					if (this.SetFocusOnError)
					{
						string text = this.AssociatedControlID;
						if (!string.IsNullOrEmpty(text))
						{
							Control control = this.FindControl(text);
							if (control != null)
							{
								text = control.ClientID;
							}
							this.Page.SetValidatorInvalidControlFocus(text);
						}
					}
				}
			}
		}
	}
}
