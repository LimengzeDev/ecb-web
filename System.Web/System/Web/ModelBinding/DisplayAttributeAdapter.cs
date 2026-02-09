using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Web.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x02000624 RID: 1572
	internal sealed class DisplayAttributeAdapter
	{
		// Token: 0x06004EC7 RID: 20167 RVA: 0x001120D7 File Offset: 0x001102D7
		public DisplayAttributeAdapter(DisplayAttribute displayAttribute)
		{
			if (displayAttribute == null)
			{
				throw new ArgumentNullException("displayAttribute");
			}
			this._displayAttribute = displayAttribute;
		}

		// Token: 0x06004EC8 RID: 20168 RVA: 0x001120F4 File Offset: 0x001102F4
		public string GetDescription()
		{
			string text = this.GetLocalizedString(this._displayAttribute.Description);
			if (text == null)
			{
				text = this._displayAttribute.GetDescription();
			}
			return text;
		}

		// Token: 0x06004EC9 RID: 20169 RVA: 0x00112124 File Offset: 0x00110324
		public string GetShortName()
		{
			string text = this.GetLocalizedString(this._displayAttribute.ShortName);
			if (text == null)
			{
				text = this._displayAttribute.GetShortName();
			}
			return text;
		}

		// Token: 0x06004ECA RID: 20170 RVA: 0x00112154 File Offset: 0x00110354
		public string GetPrompt()
		{
			string text = this.GetLocalizedString(this._displayAttribute.Prompt);
			if (text == null)
			{
				text = this._displayAttribute.GetPrompt();
			}
			return text;
		}

		// Token: 0x06004ECB RID: 20171 RVA: 0x00112184 File Offset: 0x00110384
		public string GetName()
		{
			string text = this.GetLocalizedString(this._displayAttribute.Name);
			if (text == null)
			{
				text = this._displayAttribute.GetName();
			}
			return text;
		}

		// Token: 0x06004ECC RID: 20172 RVA: 0x001121B3 File Offset: 0x001103B3
		public int? GetOrder()
		{
			return this._displayAttribute.GetOrder();
		}

		// Token: 0x06004ECD RID: 20173 RVA: 0x001121C0 File Offset: 0x001103C0
		private string GetLocalizedString(string name)
		{
			if (this._displayAttribute.ResourceType != null)
			{
				return null;
			}
			return StringLocalizerProviders.DataAnnotationStringLocalizerProvider.GetLocalizedString(Thread.CurrentThread.CurrentUICulture, name, new object[0]);
		}

		// Token: 0x04002A4D RID: 10829
		private DisplayAttribute _displayAttribute;
	}
}
