using System;
using System.ComponentModel;
using System.Globalization;
using System.Security;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004A9 RID: 1193
	[SuppressUnmanagedCodeSecurity]
	internal class Com2ICategorizePropertiesHandler : Com2ExtendedBrowsingHandler
	{
		// Token: 0x170013E1 RID: 5089
		// (get) Token: 0x06005084 RID: 20612 RVA: 0x0014D53F File Offset: 0x0014B73F
		public override Type Interface
		{
			get
			{
				return typeof(NativeMethods.ICategorizeProperties);
			}
		}

		// Token: 0x06005085 RID: 20613 RVA: 0x0014D54C File Offset: 0x0014B74C
		private string GetCategoryFromObject(object obj, int dispid)
		{
			if (obj == null)
			{
				return null;
			}
			if (obj is NativeMethods.ICategorizeProperties)
			{
				NativeMethods.ICategorizeProperties categorizeProperties = (NativeMethods.ICategorizeProperties)obj;
				try
				{
					int propcat = 0;
					if (categorizeProperties.MapPropertyToCategory(dispid, ref propcat) == 0)
					{
						string result = null;
						switch (propcat)
						{
						case -11:
							return SR.GetString("PropertyCategoryDDE");
						case -10:
							return SR.GetString("PropertyCategoryScale");
						case -9:
							return SR.GetString("PropertyCategoryText");
						case -8:
							return SR.GetString("PropertyCategoryList");
						case -7:
							return SR.GetString("PropertyCategoryData");
						case -6:
							return SR.GetString("PropertyCategoryBehavior");
						case -5:
							return SR.GetString("PropertyCategoryAppearance");
						case -4:
							return SR.GetString("PropertyCategoryPosition");
						case -3:
							return SR.GetString("PropertyCategoryFont");
						case -2:
							return SR.GetString("PropertyCategoryMisc");
						case -1:
							return "";
						default:
							if (categorizeProperties.GetCategoryName(propcat, CultureInfo.CurrentCulture.LCID, out result) == 0)
							{
								return result;
							}
							break;
						}
					}
				}
				catch
				{
				}
			}
			return null;
		}

		// Token: 0x06005086 RID: 20614 RVA: 0x0014D680 File Offset: 0x0014B880
		public override void SetupPropertyHandlers(Com2PropertyDescriptor[] propDesc)
		{
			if (propDesc == null)
			{
				return;
			}
			for (int i = 0; i < propDesc.Length; i++)
			{
				propDesc[i].QueryGetBaseAttributes += this.OnGetAttributes;
			}
		}

		// Token: 0x06005087 RID: 20615 RVA: 0x0014D6B4 File Offset: 0x0014B8B4
		private void OnGetAttributes(Com2PropertyDescriptor sender, GetAttributesEvent attrEvent)
		{
			string categoryFromObject = this.GetCategoryFromObject(sender.TargetObject, sender.DISPID);
			if (categoryFromObject != null && categoryFromObject.Length > 0)
			{
				attrEvent.Add(new CategoryAttribute(categoryFromObject));
			}
		}
	}
}
