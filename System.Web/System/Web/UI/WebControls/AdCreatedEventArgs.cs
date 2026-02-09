using System;
using System.Collections;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000370 RID: 880
	public class AdCreatedEventArgs : EventArgs
	{
		// Token: 0x0600288C RID: 10380 RVA: 0x00082F4A File Offset: 0x0008114A
		public AdCreatedEventArgs(IDictionary adProperties) : this(adProperties, null, null, null)
		{
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x00082F58 File Offset: 0x00081158
		internal AdCreatedEventArgs(IDictionary adProperties, string imageUrlField, string navigateUrlField, string alternateTextField)
		{
			if (adProperties != null)
			{
				this.adProperties = adProperties;
				this.imageUrl = this.GetAdProperty("ImageUrl", imageUrlField);
				this.navigateUrl = this.GetAdProperty("NavigateUrl", navigateUrlField);
				this.alternateText = this.GetAdProperty("AlternateText", alternateTextField);
				this.hasWidth = this.GetUnitValue(adProperties, "Width", ref this.width);
				this.hasHeight = this.GetUnitValue(adProperties, "Height", ref this.height);
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x0600288E RID: 10382 RVA: 0x00082FFD File Offset: 0x000811FD
		public IDictionary AdProperties
		{
			get
			{
				return this.adProperties;
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x0600288F RID: 10383 RVA: 0x00083005 File Offset: 0x00081205
		// (set) Token: 0x06002890 RID: 10384 RVA: 0x0008300D File Offset: 0x0008120D
		public string AlternateText
		{
			get
			{
				return this.alternateText;
			}
			set
			{
				this.alternateText = value;
			}
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06002891 RID: 10385 RVA: 0x00083016 File Offset: 0x00081216
		internal bool HasHeight
		{
			get
			{
				return this.hasHeight;
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06002892 RID: 10386 RVA: 0x0008301E File Offset: 0x0008121E
		internal bool HasWidth
		{
			get
			{
				return this.hasWidth;
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06002893 RID: 10387 RVA: 0x00083026 File Offset: 0x00081226
		internal Unit Height
		{
			get
			{
				return this.height;
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06002894 RID: 10388 RVA: 0x0008302E File Offset: 0x0008122E
		// (set) Token: 0x06002895 RID: 10389 RVA: 0x00083036 File Offset: 0x00081236
		public string ImageUrl
		{
			get
			{
				return this.imageUrl;
			}
			set
			{
				this.imageUrl = value;
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002896 RID: 10390 RVA: 0x0008303F File Offset: 0x0008123F
		// (set) Token: 0x06002897 RID: 10391 RVA: 0x00083047 File Offset: 0x00081247
		public string NavigateUrl
		{
			get
			{
				return this.navigateUrl;
			}
			set
			{
				this.navigateUrl = value;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06002898 RID: 10392 RVA: 0x00083050 File Offset: 0x00081250
		internal Unit Width
		{
			get
			{
				return this.width;
			}
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x00083058 File Offset: 0x00081258
		private string GetAdProperty(string defaultIndex, string keyIndex)
		{
			string key = string.IsNullOrEmpty(keyIndex) ? defaultIndex : keyIndex;
			string text = (this.adProperties == null) ? null : ((string)this.adProperties[key]);
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x0008309C File Offset: 0x0008129C
		private bool GetUnitValue(IDictionary properties, string keyIndex, ref Unit unitValue)
		{
			string text = properties[keyIndex] as string;
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					unitValue = Unit.Parse(text, CultureInfo.InvariantCulture);
				}
				catch
				{
					throw new FormatException(SR.GetString("AdRotator_invalid_integer_format", new object[]
					{
						text,
						keyIndex,
						typeof(Unit).FullName
					}));
				}
				return true;
			}
			return false;
		}

		// Token: 0x04001DFE RID: 7678
		internal const string ImageUrlElement = "ImageUrl";

		// Token: 0x04001DFF RID: 7679
		internal const string NavigateUrlElement = "NavigateUrl";

		// Token: 0x04001E00 RID: 7680
		internal const string AlternateTextElement = "AlternateText";

		// Token: 0x04001E01 RID: 7681
		private const string WidthElement = "Width";

		// Token: 0x04001E02 RID: 7682
		private const string HeightElement = "Height";

		// Token: 0x04001E03 RID: 7683
		private string imageUrl = string.Empty;

		// Token: 0x04001E04 RID: 7684
		private string navigateUrl = string.Empty;

		// Token: 0x04001E05 RID: 7685
		private string alternateText = string.Empty;

		// Token: 0x04001E06 RID: 7686
		private IDictionary adProperties;

		// Token: 0x04001E07 RID: 7687
		private bool hasHeight;

		// Token: 0x04001E08 RID: 7688
		private bool hasWidth;

		// Token: 0x04001E09 RID: 7689
		private Unit width;

		// Token: 0x04001E0A RID: 7690
		private Unit height;
	}
}
