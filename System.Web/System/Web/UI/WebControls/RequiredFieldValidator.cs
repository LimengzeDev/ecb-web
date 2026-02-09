using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004BA RID: 1210
	[ToolboxData("<{0}:RequiredFieldValidator runat=\"server\" ErrorMessage=\"RequiredFieldValidator\"></{0}:RequiredFieldValidator>")]
	public class RequiredFieldValidator : BaseValidator
	{
		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x06003C73 RID: 15475 RVA: 0x000C40A0 File Offset: 0x000C22A0
		// (set) Token: 0x06003C74 RID: 15476 RVA: 0x000C40CD File Offset: 0x000C22CD
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("RequiredFieldValidator_InitialValue")]
		public string InitialValue
		{
			get
			{
				object obj = this.ViewState["InitialValue"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["InitialValue"] = value;
			}
		}

		// Token: 0x06003C75 RID: 15477 RVA: 0x000C40E0 File Offset: 0x000C22E0
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.RenderUplevel)
			{
				string clientID = this.ClientID;
				HtmlTextWriter writer2 = (base.EnableLegacyRendering || base.IsUnobtrusive) ? writer : null;
				base.AddExpandoAttribute(writer2, clientID, "evaluationfunction", "RequiredFieldValidatorEvaluateIsValid", false);
				base.AddExpandoAttribute(writer2, clientID, "initialvalue", this.InitialValue);
			}
		}

		// Token: 0x06003C76 RID: 15478 RVA: 0x000C4140 File Offset: 0x000C2340
		protected override bool EvaluateIsValid()
		{
			string controlValidationValue = base.GetControlValidationValue(base.ControlToValidate);
			return controlValidationValue == null || !controlValidationValue.Trim().Equals(this.InitialValue.Trim());
		}
	}
}
