using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x02000727 RID: 1831
	[Obsolete("This type is obsolete. The Passport authentication product is no longer supported and has been superseded by Live ID.")]
	public sealed class PassportAuthentication : ConfigurationElement
	{
		// Token: 0x0600584E RID: 22606 RVA: 0x00134CBC File Offset: 0x00132EBC
		static PassportAuthentication()
		{
			PassportAuthentication._properties = new ConfigurationPropertyCollection();
			PassportAuthentication._properties.Add(PassportAuthentication._propRedirectUrl);
		}

		// Token: 0x17001988 RID: 6536
		// (get) Token: 0x06005850 RID: 22608 RVA: 0x00134D26 File Offset: 0x00132F26
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PassportAuthentication._properties;
			}
		}

		// Token: 0x17001989 RID: 6537
		// (get) Token: 0x06005851 RID: 22609 RVA: 0x00134D2D File Offset: 0x00132F2D
		// (set) Token: 0x06005852 RID: 22610 RVA: 0x00134D3F File Offset: 0x00132F3F
		[ConfigurationProperty("redirectUrl", DefaultValue = "internal")]
		[StringValidator]
		public string RedirectUrl
		{
			get
			{
				return (string)base[PassportAuthentication._propRedirectUrl];
			}
			set
			{
				base[PassportAuthentication._propRedirectUrl] = value;
			}
		}

		// Token: 0x1700198A RID: 6538
		// (get) Token: 0x06005853 RID: 22611 RVA: 0x00134D4D File Offset: 0x00132F4D
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return PassportAuthentication.s_elemProperty;
			}
		}

		// Token: 0x06005854 RID: 22612 RVA: 0x00134D54 File Offset: 0x00132F54
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("passport");
			}
			PassportAuthentication passportAuthentication = (PassportAuthentication)value;
			if (StringUtil.StringStartsWith(passportAuthentication.RedirectUrl, "\\\\") || (passportAuthentication.RedirectUrl.Length > 1 && passportAuthentication.RedirectUrl[1] == ':'))
			{
				throw new ConfigurationErrorsException(SR.GetString("Auth_bad_url"));
			}
		}

		// Token: 0x04002EE7 RID: 12007
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(PassportAuthentication), new ValidatorCallback(PassportAuthentication.Validate)));

		// Token: 0x04002EE8 RID: 12008
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002EE9 RID: 12009
		private static readonly ConfigurationProperty _propRedirectUrl = new ConfigurationProperty("redirectUrl", typeof(string), "internal", ConfigurationPropertyOptions.None);
	}
}
