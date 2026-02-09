using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000323 RID: 803
	public static class ValidationSettings
	{
		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x060025AB RID: 9643 RVA: 0x0007C5D0 File Offset: 0x0007A7D0
		// (set) Token: 0x060025AC RID: 9644 RVA: 0x0007C643 File Offset: 0x0007A843
		public static UnobtrusiveValidationMode UnobtrusiveValidationMode
		{
			get
			{
				if (ValidationSettings._unobtrusiveValidationMode == null)
				{
					string value = ConfigurationManager.AppSettings["ValidationSettings:UnobtrusiveValidationMode"];
					object obj = PropertyConverter.EnumFromString(typeof(UnobtrusiveValidationMode), value);
					if (obj == null)
					{
						ValidationSettings._unobtrusiveValidationMode = new UnobtrusiveValidationMode?(BinaryCompatibility.Current.TargetsAtLeastFramework45 ? UnobtrusiveValidationMode.WebForms : UnobtrusiveValidationMode.None);
					}
					else
					{
						ValidationSettings._unobtrusiveValidationMode = new UnobtrusiveValidationMode?((UnobtrusiveValidationMode)obj);
					}
				}
				return ValidationSettings._unobtrusiveValidationMode.Value;
			}
			set
			{
				if (value < UnobtrusiveValidationMode.None || value > UnobtrusiveValidationMode.WebForms)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				ValidationSettings._unobtrusiveValidationMode = new UnobtrusiveValidationMode?(value);
			}
		}

		// Token: 0x04001D77 RID: 7543
		private static UnobtrusiveValidationMode? _unobtrusiveValidationMode;
	}
}
