using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Text.RegularExpressions;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004AF RID: 1199
	[ToolboxData("<{0}:RegularExpressionValidator runat=\"server\" ErrorMessage=\"RegularExpressionValidator\"></{0}:RegularExpressionValidator>")]
	public class RegularExpressionValidator : BaseValidator
	{
		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06003BF0 RID: 15344 RVA: 0x000C2858 File Offset: 0x000C0A58
		// (set) Token: 0x06003BF1 RID: 15345 RVA: 0x000C2888 File Offset: 0x000C0A88
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.WebControls.RegexTypeEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("RegularExpressionValidator_ValidationExpression")]
		public string ValidationExpression
		{
			get
			{
				object obj = this.ViewState["ValidationExpression"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				try
				{
					Regex.IsMatch(string.Empty, value);
				}
				catch (Exception innerException)
				{
					throw new HttpException(SR.GetString("Validator_bad_regex", new object[]
					{
						value
					}), innerException);
				}
				this.ViewState["ValidationExpression"] = value;
			}
		}

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x06003BF2 RID: 15346 RVA: 0x000C28E0 File Offset: 0x000C0AE0
		// (set) Token: 0x06003BF3 RID: 15347 RVA: 0x000C28E8 File Offset: 0x000C0AE8
		public int? MatchTimeout { get; set; }

		// Token: 0x06003BF4 RID: 15348 RVA: 0x000C28F4 File Offset: 0x000C0AF4
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.RenderUplevel)
			{
				string clientID = this.ClientID;
				HtmlTextWriter writer2 = (base.EnableLegacyRendering || base.IsUnobtrusive) ? writer : null;
				base.AddExpandoAttribute(writer2, clientID, "evaluationfunction", "RegularExpressionValidatorEvaluateIsValid", false);
				if (this.ValidationExpression.Length > 0)
				{
					base.AddExpandoAttribute(writer2, clientID, "validationexpression", this.ValidationExpression);
				}
			}
		}

		// Token: 0x06003BF5 RID: 15349 RVA: 0x000C2960 File Offset: 0x000C0B60
		protected override bool EvaluateIsValid()
		{
			string controlValidationValue = base.GetControlValidationValue(base.ControlToValidate);
			if (controlValidationValue == null || controlValidationValue.Trim().Length == 0)
			{
				return true;
			}
			bool result;
			try
			{
				Match match = RegexUtil.Match(controlValidationValue, this.ValidationExpression, RegexOptions.None, this.MatchTimeout);
				result = (match.Success && match.Index == 0 && match.Length == controlValidationValue.Length);
			}
			catch (ArgumentOutOfRangeException)
			{
				throw;
			}
			catch
			{
				result = true;
			}
			return result;
		}
	}
}
