using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004A9 RID: 1193
	[ToolboxData("<{0}:RangeValidator runat=\"server\" ErrorMessage=\"RangeValidator\"></{0}:RangeValidator>")]
	public class RangeValidator : BaseCompareValidator
	{
		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x06003BCE RID: 15310 RVA: 0x000C2310 File Offset: 0x000C0510
		// (set) Token: 0x06003BCF RID: 15311 RVA: 0x000C233D File Offset: 0x000C053D
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("RangeValidator_MaximumValue")]
		public string MaximumValue
		{
			get
			{
				object obj = this.ViewState["MaximumValue"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["MaximumValue"] = value;
			}
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x06003BD0 RID: 15312 RVA: 0x000C2350 File Offset: 0x000C0550
		// (set) Token: 0x06003BD1 RID: 15313 RVA: 0x000C237D File Offset: 0x000C057D
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("RangeValidator_MinmumValue")]
		public string MinimumValue
		{
			get
			{
				object obj = this.ViewState["MinimumValue"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["MinimumValue"] = value;
			}
		}

		// Token: 0x06003BD2 RID: 15314 RVA: 0x000C2390 File Offset: 0x000C0590
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.RenderUplevel)
			{
				string clientID = this.ClientID;
				HtmlTextWriter writer2 = (base.EnableLegacyRendering || base.IsUnobtrusive) ? writer : null;
				base.AddExpandoAttribute(writer2, clientID, "evaluationfunction", "RangeValidatorEvaluateIsValid", false);
				string text = this.MaximumValue;
				string text2 = this.MinimumValue;
				if (base.CultureInvariantValues)
				{
					text = base.ConvertCultureInvariantToCurrentCultureFormat(text, base.Type);
					text2 = base.ConvertCultureInvariantToCurrentCultureFormat(text2, base.Type);
				}
				base.AddExpandoAttribute(writer2, clientID, "maximumvalue", text);
				base.AddExpandoAttribute(writer2, clientID, "minimumvalue", text2);
			}
		}

		// Token: 0x06003BD3 RID: 15315 RVA: 0x000C2429 File Offset: 0x000C0629
		protected override bool ControlPropertiesValid()
		{
			this.ValidateValues();
			return base.ControlPropertiesValid();
		}

		// Token: 0x06003BD4 RID: 15316 RVA: 0x000C2438 File Offset: 0x000C0638
		protected override bool EvaluateIsValid()
		{
			string text = base.GetControlValidationValue(base.ControlToValidate);
			if (text.Trim().Length == 0)
			{
				return true;
			}
			if (base.Type == ValidationDataType.Date && !this.DetermineRenderUplevel() && !base.IsInStandardDateFormat(text))
			{
				text = base.ConvertToShortDateString(text);
			}
			return BaseCompareValidator.Compare(text, false, this.MinimumValue, base.CultureInvariantValues, ValidationCompareOperator.GreaterThanEqual, base.Type) && BaseCompareValidator.Compare(text, false, this.MaximumValue, base.CultureInvariantValues, ValidationCompareOperator.LessThanEqual, base.Type);
		}

		// Token: 0x06003BD5 RID: 15317 RVA: 0x000C24BC File Offset: 0x000C06BC
		private void ValidateValues()
		{
			string maximumValue = this.MaximumValue;
			if (!BaseCompareValidator.CanConvert(maximumValue, base.Type, base.CultureInvariantValues))
			{
				throw new HttpException(SR.GetString("Validator_value_bad_type", new string[]
				{
					maximumValue,
					"MaximumValue",
					this.ID,
					PropertyConverter.EnumToString(typeof(ValidationDataType), base.Type)
				}));
			}
			string minimumValue = this.MinimumValue;
			if (!BaseCompareValidator.CanConvert(minimumValue, base.Type, base.CultureInvariantValues))
			{
				throw new HttpException(SR.GetString("Validator_value_bad_type", new string[]
				{
					minimumValue,
					"MinimumValue",
					this.ID,
					PropertyConverter.EnumToString(typeof(ValidationDataType), base.Type)
				}));
			}
			if (BaseCompareValidator.Compare(minimumValue, base.CultureInvariantValues, maximumValue, base.CultureInvariantValues, ValidationCompareOperator.GreaterThan, base.Type))
			{
				throw new HttpException(SR.GetString("Validator_range_overalap", new string[]
				{
					maximumValue,
					minimumValue,
					this.ID
				}));
			}
		}
	}
}
