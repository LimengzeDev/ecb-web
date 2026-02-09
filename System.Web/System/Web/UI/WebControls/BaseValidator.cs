using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200037D RID: 893
	[DefaultProperty("ErrorMessage")]
	[Designer("System.Web.UI.Design.WebControls.BaseValidatorDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class BaseValidator : Label, IValidator
	{
		// Token: 0x06002967 RID: 10599 RVA: 0x00085C49 File Offset: 0x00083E49
		protected BaseValidator()
		{
			this.isValid = true;
			this.propertiesChecked = false;
			this.propertiesValid = true;
			this.renderUplevel = false;
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06002968 RID: 10600 RVA: 0x00085C6D File Offset: 0x00083E6D
		protected bool IsUnobtrusive
		{
			get
			{
				return this.Page != null && this.Page.UnobtrusiveValidationMode > UnobtrusiveValidationMode.None;
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06002969 RID: 10601 RVA: 0x000828F0 File Offset: 0x00080AF0
		// (set) Token: 0x0600296A RID: 10602 RVA: 0x00085C87 File Offset: 0x00083E87
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string AssociatedControlID
		{
			get
			{
				return base.AssociatedControlID;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("Property_Not_Supported", new object[]
				{
					"AssociatedControlID",
					base.GetType().ToString()
				}));
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x0600296B RID: 10603 RVA: 0x00085CB4 File Offset: 0x00083EB4
		// (set) Token: 0x0600296C RID: 10604 RVA: 0x00085CBC File Offset: 0x00083EBC
		[DefaultValue(typeof(Color), "Red")]
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				this.wasForeColorSet = true;
				base.ForeColor = value;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x0600296D RID: 10605 RVA: 0x00085CCC File Offset: 0x00083ECC
		// (set) Token: 0x0600296E RID: 10606 RVA: 0x00085CF9 File Offset: 0x00083EF9
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[IDReferenceProperty]
		[WebSysDescription("BaseValidator_ControlToValidate")]
		[TypeConverter(typeof(ValidatedControlConverter))]
		public string ControlToValidate
		{
			get
			{
				object obj = this.ViewState["ControlToValidate"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ControlToValidate"] = value;
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x0600296F RID: 10607 RVA: 0x00085D0C File Offset: 0x00083F0C
		// (set) Token: 0x06002970 RID: 10608 RVA: 0x00085D39 File Offset: 0x00083F39
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("BaseValidator_ErrorMessage")]
		public string ErrorMessage
		{
			get
			{
				object obj = this.ViewState["ErrorMessage"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ErrorMessage"] = value;
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06002971 RID: 10609 RVA: 0x00085D4C File Offset: 0x00083F4C
		// (set) Token: 0x06002972 RID: 10610 RVA: 0x00085D75 File Offset: 0x00083F75
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(true)]
		[WebSysDescription("BaseValidator_EnableClientScript")]
		public bool EnableClientScript
		{
			get
			{
				object obj = this.ViewState["EnableClientScript"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["EnableClientScript"] = value;
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06002973 RID: 10611 RVA: 0x00085D8D File Offset: 0x00083F8D
		// (set) Token: 0x06002974 RID: 10612 RVA: 0x00085D95 File Offset: 0x00083F95
		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
				if (!value)
				{
					this.isValid = true;
				}
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06002975 RID: 10613 RVA: 0x000098C3 File Offset: 0x00007AC3
		internal override bool IsReloadable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06002976 RID: 10614 RVA: 0x00085DA8 File Offset: 0x00083FA8
		// (set) Token: 0x06002977 RID: 10615 RVA: 0x00085DB0 File Offset: 0x00083FB0
		[Browsable(false)]
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(true)]
		[WebSysDescription("BaseValidator_IsValid")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsValid
		{
			get
			{
				return this.isValid;
			}
			set
			{
				this.isValid = value;
			}
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06002978 RID: 10616 RVA: 0x00085DB9 File Offset: 0x00083FB9
		protected bool PropertiesValid
		{
			get
			{
				if (!this.propertiesChecked)
				{
					this.propertiesValid = this.ControlPropertiesValid();
					this.propertiesChecked = true;
				}
				return this.propertiesValid;
			}
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06002979 RID: 10617 RVA: 0x00085DDC File Offset: 0x00083FDC
		protected bool RenderUplevel
		{
			get
			{
				return this.renderUplevel;
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x0600297A RID: 10618 RVA: 0x00085DE4 File Offset: 0x00083FE4
		// (set) Token: 0x0600297B RID: 10619 RVA: 0x00085E0D File Offset: 0x0008400D
		[WebCategory("Appearance")]
		[Themeable(true)]
		[DefaultValue(ValidatorDisplay.Static)]
		[WebSysDescription("BaseValidator_Display")]
		public ValidatorDisplay Display
		{
			get
			{
				object obj = this.ViewState["Display"];
				if (obj != null)
				{
					return (ValidatorDisplay)obj;
				}
				return ValidatorDisplay.Static;
			}
			set
			{
				if (value < ValidatorDisplay.None || value > ValidatorDisplay.Dynamic)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Display"] = value;
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x0600297C RID: 10620 RVA: 0x00085E38 File Offset: 0x00084038
		// (set) Token: 0x0600297D RID: 10621 RVA: 0x0008292D File Offset: 0x00080B2D
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(false)]
		[WebSysDescription("BaseValidator_SetFocusOnError")]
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

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x0600297E RID: 10622 RVA: 0x00085E61 File Offset: 0x00084061
		// (set) Token: 0x0600297F RID: 10623 RVA: 0x00085E69 File Offset: 0x00084069
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("BaseValidator_Text")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06002980 RID: 10624 RVA: 0x00085E74 File Offset: 0x00084074
		// (set) Token: 0x06002981 RID: 10625 RVA: 0x0007E1A9 File Offset: 0x0007C3A9
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("BaseValidator_ValidationGroup")]
		public virtual string ValidationGroup
		{
			get
			{
				object obj = this.ViewState["ValidationGroup"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ValidationGroup"] = value;
			}
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x00085EA4 File Offset: 0x000840A4
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			bool flag = !this.Enabled;
			if (flag)
			{
				this.Enabled = true;
			}
			try
			{
				if (this.RenderUplevel)
				{
					base.EnsureID();
					string clientID = this.ClientID;
					HtmlTextWriter writer2 = (base.EnableLegacyRendering || this.IsUnobtrusive) ? writer : null;
					if (this.IsUnobtrusive)
					{
						base.Attributes["data-val"] = "true";
					}
					if (this.ControlToValidate.Length > 0)
					{
						this.AddExpandoAttribute(writer2, clientID, "controltovalidate", this.GetControlRenderID(this.ControlToValidate));
					}
					if (this.SetFocusOnError)
					{
						this.AddExpandoAttribute(writer2, clientID, "focusOnError", "t", false);
					}
					if (this.ErrorMessage.Length > 0)
					{
						this.AddExpandoAttribute(writer2, clientID, "errormessage", this.ErrorMessage);
					}
					ValidatorDisplay display = this.Display;
					if (display != ValidatorDisplay.Static)
					{
						this.AddExpandoAttribute(writer2, clientID, "display", PropertyConverter.EnumToString(typeof(ValidatorDisplay), display), false);
					}
					if (!this.IsValid)
					{
						this.AddExpandoAttribute(writer2, clientID, "isvalid", "False", false);
					}
					if (flag)
					{
						this.AddExpandoAttribute(writer2, clientID, "enabled", "False", false);
					}
					if (this.ValidationGroup.Length > 0)
					{
						this.AddExpandoAttribute(writer2, clientID, "validationGroup", this.ValidationGroup);
					}
				}
				base.AddAttributesToRender(writer);
			}
			finally
			{
				if (flag)
				{
					this.Enabled = false;
				}
			}
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x00086024 File Offset: 0x00084224
		internal void AddExpandoAttribute(HtmlTextWriter writer, string controlId, string attributeName, string attributeValue)
		{
			this.AddExpandoAttribute(writer, controlId, attributeName, attributeValue, true);
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x00086032 File Offset: 0x00084232
		internal void AddExpandoAttribute(HtmlTextWriter writer, string controlId, string attributeName, string attributeValue, bool encode)
		{
			BaseValidator.AddExpandoAttribute(this, writer, controlId, attributeName, attributeValue, encode);
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x00086044 File Offset: 0x00084244
		internal static void AddExpandoAttribute(Control control, HtmlTextWriter writer, string controlId, string attributeName, string attributeValue, bool encode)
		{
			Page page = control.Page;
			if (writer != null)
			{
				if (page.UnobtrusiveValidationMode != UnobtrusiveValidationMode.None)
				{
					attributeName = "data-val-" + attributeName;
				}
				writer.AddAttribute(attributeName, attributeValue, encode);
				return;
			}
			if (!page.IsPartialRenderingSupported)
			{
				page.ClientScript.RegisterExpandoAttribute(controlId, attributeName, attributeValue, encode);
				return;
			}
			ValidatorCompatibilityHelper.RegisterExpandoAttribute(control, controlId, attributeName, attributeValue, encode);
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x000860A4 File Offset: 0x000842A4
		protected void CheckControlValidationProperty(string name, string propertyName)
		{
			Control control = this.NamingContainer.FindControl(name);
			if (control == null)
			{
				throw new HttpException(SR.GetString("Validator_control_not_found", new object[]
				{
					name,
					propertyName,
					this.ID
				}));
			}
			if (BaseValidator.GetValidationProperty(control) == null)
			{
				throw new HttpException(SR.GetString("Validator_bad_control_type", new object[]
				{
					name,
					propertyName,
					this.ID
				}));
			}
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x0008611C File Offset: 0x0008431C
		protected virtual bool ControlPropertiesValid()
		{
			string controlToValidate = this.ControlToValidate;
			if (controlToValidate.Length == 0)
			{
				throw new HttpException(SR.GetString("Validator_control_blank", new object[]
				{
					this.ID
				}));
			}
			this.CheckControlValidationProperty(controlToValidate, "ControlToValidate");
			return true;
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x00086164 File Offset: 0x00084364
		protected virtual bool DetermineRenderUplevel()
		{
			Page page = this.Page;
			return page != null && page.RequestInternal != null && (this.EnableClientScript && page.Request.Browser.W3CDomVersion.Major >= 1) && page.Request.Browser.EcmaScriptVersion.CompareTo(new Version(1, 2)) >= 0;
		}

		// Token: 0x06002989 RID: 10633
		protected abstract bool EvaluateIsValid();

		// Token: 0x0600298A RID: 10634 RVA: 0x000861CC File Offset: 0x000843CC
		protected string GetControlRenderID(string name)
		{
			Control control = this.FindControl(name);
			if (control == null)
			{
				return string.Empty;
			}
			return control.ClientID;
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x000861F0 File Offset: 0x000843F0
		protected string GetControlValidationValue(string name)
		{
			Control control = this.NamingContainer.FindControl(name);
			if (control == null)
			{
				return null;
			}
			PropertyDescriptor validationProperty = BaseValidator.GetValidationProperty(control);
			if (validationProperty == null)
			{
				return null;
			}
			object value = validationProperty.GetValue(control);
			if (value is ListItem)
			{
				return ((ListItem)value).Value;
			}
			if (value != null)
			{
				return value.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x00086248 File Offset: 0x00084448
		public static PropertyDescriptor GetValidationProperty(object component)
		{
			ValidationPropertyAttribute validationPropertyAttribute = (ValidationPropertyAttribute)TypeDescriptor.GetAttributes(component)[typeof(ValidationPropertyAttribute)];
			if (validationPropertyAttribute != null && validationPropertyAttribute.Name != null)
			{
				return TypeDescriptor.GetProperties(component, null)[validationPropertyAttribute.Name];
			}
			return null;
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x0008628F File Offset: 0x0008448F
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!this.wasForeColorSet && this.RenderingCompatibility < VersionUtil.Framework40)
			{
				this.ForeColor = Color.Red;
			}
			this.Page.Validators.Add(this);
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x000862CE File Offset: 0x000844CE
		protected internal override void OnUnload(EventArgs e)
		{
			if (this.Page != null)
			{
				this.Page.Validators.Remove(this);
			}
			base.OnUnload(e);
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x000862F0 File Offset: 0x000844F0
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.preRenderCalled = true;
			this.propertiesChecked = false;
			bool flag = this.PropertiesValid;
			this.renderUplevel = this.DetermineRenderUplevel();
			if (this.IsUnobtrusive && this.EnableClientScript)
			{
				this.RegisterUnobtrusiveScript();
			}
			if (this.renderUplevel)
			{
				this.RegisterValidatorCommonScript();
			}
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x0008634C File Offset: 0x0008454C
		protected void RegisterValidatorCommonScript()
		{
			if (!this.Page.IsPartialRenderingSupported)
			{
				if (this.Page.ClientScript.IsClientScriptBlockRegistered(typeof(BaseValidator), "ValidatorIncludeScript"))
				{
					return;
				}
				this.Page.ClientScript.RegisterClientScriptResource(typeof(BaseValidator), "WebUIValidation.js");
				this.Page.ClientScript.RegisterOnSubmitStatement(typeof(BaseValidator), "ValidatorOnSubmit", "if (typeof(ValidatorOnSubmit) == \"function\" && ValidatorOnSubmit() == false) return false;");
				if (!this.IsUnobtrusive)
				{
					this.Page.ClientScript.RegisterStartupScript(typeof(BaseValidator), "ValidatorIncludeScript", "\r\nvar Page_ValidationActive = false;\r\nif (typeof(ValidatorOnLoad) == \"function\") {\r\n    ValidatorOnLoad();\r\n}\r\n\r\nfunction ValidatorOnSubmit() {\r\n    if (Page_ValidationActive) {\r\n        return ValidatorCommonOnSubmit();\r\n    }\r\n    else {\r\n        return true;\r\n    }\r\n}\r\n        ", true);
					return;
				}
			}
			else
			{
				ValidatorCompatibilityHelper.RegisterClientScriptResource(this, typeof(BaseValidator), "WebUIValidation.js");
				ValidatorCompatibilityHelper.RegisterOnSubmitStatement(this, typeof(BaseValidator), "ValidatorOnSubmit", "if (typeof(ValidatorOnSubmit) == \"function\" && ValidatorOnSubmit() == false) return false;");
				if (!this.IsUnobtrusive)
				{
					ValidatorCompatibilityHelper.RegisterStartupScript(this, typeof(BaseValidator), "ValidatorIncludeScript", "\r\nvar Page_ValidationActive = false;\r\nif (typeof(ValidatorOnLoad) == \"function\") {\r\n    ValidatorOnLoad();\r\n}\r\n\r\nfunction ValidatorOnSubmit() {\r\n    if (Page_ValidationActive) {\r\n        return ValidatorCommonOnSubmit();\r\n    }\r\n    else {\r\n        return true;\r\n    }\r\n}\r\n        ", true);
				}
			}
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x0008644E File Offset: 0x0008464E
		internal void RegisterUnobtrusiveScript()
		{
			ClientScriptManager.EnsureJqueryRegistered();
			ValidatorCompatibilityHelper.RegisterClientScriptResource(this, "jquery");
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x00086460 File Offset: 0x00084660
		protected virtual void RegisterValidatorDeclaration()
		{
			string arrayValue = "document.getElementById(\"" + this.ClientID + "\")";
			if (!this.Page.IsPartialRenderingSupported)
			{
				this.Page.ClientScript.RegisterArrayDeclaration("Page_Validators", arrayValue);
				return;
			}
			ValidatorCompatibilityHelper.RegisterArrayDeclaration(this, "Page_Validators", arrayValue);
			ValidatorCompatibilityHelper.RegisterStartupScript(this, typeof(BaseValidator), this.ClientID + "_DisposeScript", string.Format(CultureInfo.InvariantCulture, "\r\ndocument.getElementById('{0}').dispose = function() {{\r\n    Array.remove({1}, document.getElementById('{0}'));\r\n}}\r\n", new object[]
			{
				this.ClientID,
				"Page_Validators"
			}), true);
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x000864FC File Offset: 0x000846FC
		protected internal override void Render(HtmlTextWriter writer)
		{
			bool flag;
			if (base.DesignMode || (!this.preRenderCalled && this.Page == null))
			{
				this.propertiesChecked = true;
				this.propertiesValid = true;
				this.renderUplevel = false;
				flag = true;
			}
			else
			{
				flag = (this.Enabled && !this.IsValid);
			}
			if (!this.PropertiesValid)
			{
				return;
			}
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			ValidatorDisplay display = this.Display;
			bool flag2;
			bool flag3;
			if (this.RenderUplevel)
			{
				flag2 = true;
				flag3 = (display > ValidatorDisplay.None);
			}
			else
			{
				flag3 = (display > ValidatorDisplay.None && flag);
				flag2 = flag3;
			}
			if (flag2 && this.RenderUplevel)
			{
				if (!this.IsUnobtrusive)
				{
					this.RegisterValidatorDeclaration();
				}
				if (display == ValidatorDisplay.None || (!flag && display == ValidatorDisplay.Dynamic))
				{
					base.Style["display"] = "none";
				}
				else if (!flag)
				{
					base.Style["visibility"] = "hidden";
				}
			}
			if (flag2)
			{
				this.RenderBeginTag(writer);
			}
			if (flag3)
			{
				if (this.Text.Trim().Length > 0)
				{
					this.RenderContents(writer);
				}
				else if (base.HasRenderingData())
				{
					base.RenderContents(writer);
				}
				else
				{
					writer.Write(this.ErrorMessage);
				}
			}
			else if (!this.RenderUplevel && display == ValidatorDisplay.Static)
			{
				writer.Write("&nbsp;");
			}
			if (flag2)
			{
				this.RenderEndTag(writer);
			}
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x00086648 File Offset: 0x00084848
		internal bool ShouldSerializeForeColor()
		{
			Color left = (this.RenderingCompatibility < VersionUtil.Framework40) ? Color.Red : Color.Empty;
			return left != this.ForeColor;
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x00086680 File Offset: 0x00084880
		public void Validate()
		{
			this.IsValid = true;
			if (!this.Visible || !this.Enabled)
			{
				return;
			}
			this.propertiesChecked = false;
			if (!this.PropertiesValid)
			{
				return;
			}
			this.IsValid = this.EvaluateIsValid();
			if (!this.IsValid)
			{
				Page page = this.Page;
				if (page != null && this.SetFocusOnError)
				{
					string text = this.ControlToValidate;
					Control control = this.NamingContainer.FindControl(text);
					if (control != null)
					{
						text = control.ClientID;
					}
					this.Page.SetValidatorInvalidControlFocus(text);
				}
			}
		}

		// Token: 0x04001E56 RID: 7766
		private const string UnobtrusivePrefix = "data-val-";

		// Token: 0x04001E57 RID: 7767
		private const string jqueryScriptKey = "jquery";

		// Token: 0x04001E58 RID: 7768
		private const string ValidatorFileName = "WebUIValidation.js";

		// Token: 0x04001E59 RID: 7769
		private const string ValidatorIncludeScriptKey = "ValidatorIncludeScript";

		// Token: 0x04001E5A RID: 7770
		private const string ValidatorStartupScript = "\r\nvar Page_ValidationActive = false;\r\nif (typeof(ValidatorOnLoad) == \"function\") {\r\n    ValidatorOnLoad();\r\n}\r\n\r\nfunction ValidatorOnSubmit() {\r\n    if (Page_ValidationActive) {\r\n        return ValidatorCommonOnSubmit();\r\n    }\r\n    else {\r\n        return true;\r\n    }\r\n}\r\n        ";

		// Token: 0x04001E5B RID: 7771
		private bool preRenderCalled;

		// Token: 0x04001E5C RID: 7772
		private bool isValid;

		// Token: 0x04001E5D RID: 7773
		private bool propertiesChecked;

		// Token: 0x04001E5E RID: 7774
		private bool propertiesValid;

		// Token: 0x04001E5F RID: 7775
		private bool renderUplevel;

		// Token: 0x04001E60 RID: 7776
		private bool wasForeColorSet;
	}
}
