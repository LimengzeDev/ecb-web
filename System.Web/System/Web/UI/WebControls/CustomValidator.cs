using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003AB RID: 939
	[DefaultEvent("ServerValidate")]
	[ToolboxData("<{0}:CustomValidator runat=\"server\" ErrorMessage=\"CustomValidator\"></{0}:CustomValidator>")]
	public class CustomValidator : BaseValidator
	{
		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06002D59 RID: 11609 RVA: 0x00094498 File Offset: 0x00092698
		// (set) Token: 0x06002D5A RID: 11610 RVA: 0x000944C5 File Offset: 0x000926C5
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("CustomValidator_ClientValidationFunction")]
		public string ClientValidationFunction
		{
			get
			{
				object obj = this.ViewState["ClientValidationFunction"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ClientValidationFunction"] = value;
			}
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06002D5B RID: 11611 RVA: 0x000944D8 File Offset: 0x000926D8
		// (set) Token: 0x06002D5C RID: 11612 RVA: 0x00094501 File Offset: 0x00092701
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(false)]
		[WebSysDescription("CustomValidator_ValidateEmptyText")]
		public bool ValidateEmptyText
		{
			get
			{
				object obj = this.ViewState["ValidateEmptyText"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ValidateEmptyText"] = value;
			}
		}

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x06002D5D RID: 11613 RVA: 0x00094519 File Offset: 0x00092719
		// (remove) Token: 0x06002D5E RID: 11614 RVA: 0x0009452C File Offset: 0x0009272C
		[WebSysDescription("CustomValidator_ServerValidate")]
		public event ServerValidateEventHandler ServerValidate
		{
			add
			{
				base.Events.AddHandler(CustomValidator.EventServerValidate, value);
			}
			remove
			{
				base.Events.RemoveHandler(CustomValidator.EventServerValidate, value);
			}
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x00094540 File Offset: 0x00092740
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.RenderUplevel)
			{
				string clientID = this.ClientID;
				HtmlTextWriter writer2 = (base.EnableLegacyRendering || base.IsUnobtrusive) ? writer : null;
				base.AddExpandoAttribute(writer2, clientID, "evaluationfunction", "CustomValidatorEvaluateIsValid", false);
				if (this.ClientValidationFunction.Length > 0)
				{
					base.AddExpandoAttribute(writer2, clientID, "clientvalidationfunction", this.ClientValidationFunction);
					if (this.ValidateEmptyText)
					{
						base.AddExpandoAttribute(writer2, clientID, "validateemptytext", "true", false);
					}
				}
			}
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x000945C8 File Offset: 0x000927C8
		protected override bool ControlPropertiesValid()
		{
			string controlToValidate = base.ControlToValidate;
			if (controlToValidate.Length > 0)
			{
				base.CheckControlValidationProperty(controlToValidate, "ControlToValidate");
			}
			return true;
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x000945F4 File Offset: 0x000927F4
		protected override bool EvaluateIsValid()
		{
			string text = string.Empty;
			string controlToValidate = base.ControlToValidate;
			if (controlToValidate.Length > 0)
			{
				text = base.GetControlValidationValue(controlToValidate);
				if ((text == null || text.Trim().Length == 0) && !this.ValidateEmptyText)
				{
					return true;
				}
			}
			return this.OnServerValidate(text);
		}

		// Token: 0x06002D62 RID: 11618 RVA: 0x00094640 File Offset: 0x00092840
		protected virtual bool OnServerValidate(string value)
		{
			ServerValidateEventHandler serverValidateEventHandler = (ServerValidateEventHandler)base.Events[CustomValidator.EventServerValidate];
			ServerValidateEventArgs serverValidateEventArgs = new ServerValidateEventArgs(value, true);
			if (serverValidateEventHandler != null)
			{
				serverValidateEventHandler(this, serverValidateEventArgs);
				return serverValidateEventArgs.IsValid;
			}
			return true;
		}

		// Token: 0x04001F7E RID: 8062
		private static readonly object EventServerValidate = new object();
	}
}
