using System;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200039A RID: 922
	[ToolboxData("<{0}:CompareValidator runat=\"server\" ErrorMessage=\"CompareValidator\"></{0}:CompareValidator>")]
	public class CompareValidator : BaseCompareValidator
	{
		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06002C27 RID: 11303 RVA: 0x0009015C File Offset: 0x0008E35C
		// (set) Token: 0x06002C28 RID: 11304 RVA: 0x00090189 File Offset: 0x0008E389
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("CompareValidator_ControlToCompare")]
		[TypeConverter(typeof(ValidatedControlConverter))]
		public string ControlToCompare
		{
			get
			{
				object obj = this.ViewState["ControlToCompare"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ControlToCompare"] = value;
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06002C29 RID: 11305 RVA: 0x0009019C File Offset: 0x0008E39C
		// (set) Token: 0x06002C2A RID: 11306 RVA: 0x000901C5 File Offset: 0x0008E3C5
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(ValidationCompareOperator.Equal)]
		[WebSysDescription("CompareValidator_Operator")]
		public ValidationCompareOperator Operator
		{
			get
			{
				object obj = this.ViewState["Operator"];
				if (obj != null)
				{
					return (ValidationCompareOperator)obj;
				}
				return ValidationCompareOperator.Equal;
			}
			set
			{
				if (value < ValidationCompareOperator.Equal || value > ValidationCompareOperator.DataTypeCheck)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Operator"] = value;
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06002C2B RID: 11307 RVA: 0x000901F0 File Offset: 0x0008E3F0
		// (set) Token: 0x06002C2C RID: 11308 RVA: 0x0009021D File Offset: 0x0008E41D
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("CompareValidator_ValueToCompare")]
		public string ValueToCompare
		{
			get
			{
				object obj = this.ViewState["ValueToCompare"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ValueToCompare"] = value;
			}
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x00090230 File Offset: 0x0008E430
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.RenderUplevel)
			{
				string clientID = this.ClientID;
				HtmlTextWriter writer2 = (base.EnableLegacyRendering || base.IsUnobtrusive) ? writer : null;
				base.AddExpandoAttribute(writer2, clientID, "evaluationfunction", "CompareValidatorEvaluateIsValid", false);
				if (this.ControlToCompare.Length > 0)
				{
					string controlRenderID = base.GetControlRenderID(this.ControlToCompare);
					base.AddExpandoAttribute(writer2, clientID, "controltocompare", controlRenderID);
					base.AddExpandoAttribute(writer2, clientID, "controlhookup", controlRenderID);
				}
				if (this.ValueToCompare.Length > 0)
				{
					string text = this.ValueToCompare;
					if (base.CultureInvariantValues)
					{
						text = base.ConvertCultureInvariantToCurrentCultureFormat(text, base.Type);
					}
					base.AddExpandoAttribute(writer2, clientID, "valuetocompare", text);
				}
				if (this.Operator != ValidationCompareOperator.Equal)
				{
					base.AddExpandoAttribute(writer2, clientID, "operator", PropertyConverter.EnumToString(typeof(ValidationCompareOperator), this.Operator), false);
				}
			}
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x00090320 File Offset: 0x0008E520
		protected override bool ControlPropertiesValid()
		{
			if (this.ControlToCompare.Length > 0)
			{
				base.CheckControlValidationProperty(this.ControlToCompare, "ControlToCompare");
				if (StringUtil.EqualsIgnoreCase(base.ControlToValidate, this.ControlToCompare))
				{
					throw new HttpException(SR.GetString("Validator_bad_compare_control", new object[]
					{
						this.ID,
						this.ControlToCompare
					}));
				}
			}
			else if (this.Operator != ValidationCompareOperator.DataTypeCheck && !BaseCompareValidator.CanConvert(this.ValueToCompare, base.Type, base.CultureInvariantValues))
			{
				throw new HttpException(SR.GetString("Validator_value_bad_type", new string[]
				{
					this.ValueToCompare,
					"ValueToCompare",
					this.ID,
					PropertyConverter.EnumToString(typeof(ValidationDataType), base.Type)
				}));
			}
			return base.ControlPropertiesValid();
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x00090400 File Offset: 0x0008E600
		protected override bool EvaluateIsValid()
		{
			string text = base.GetControlValidationValue(base.ControlToValidate);
			if (text.Trim().Length == 0)
			{
				return true;
			}
			bool flag = base.Type == ValidationDataType.Date && !this.DetermineRenderUplevel();
			if (flag && !base.IsInStandardDateFormat(text))
			{
				text = base.ConvertToShortDateString(text);
			}
			bool cultureInvariantRightText = false;
			string text2 = string.Empty;
			if (this.ControlToCompare.Length > 0)
			{
				text2 = base.GetControlValidationValue(this.ControlToCompare);
				if (flag && !base.IsInStandardDateFormat(text2))
				{
					text2 = base.ConvertToShortDateString(text2);
				}
			}
			else
			{
				text2 = this.ValueToCompare;
				cultureInvariantRightText = base.CultureInvariantValues;
			}
			return BaseCompareValidator.Compare(text, false, text2, cultureInvariantRightText, this.Operator, base.Type);
		}
	}
}
