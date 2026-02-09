using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Xml.XmlConfiguration
{
	// Token: 0x020002F4 RID: 756
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XmlReaderSection : ConfigurationSection
	{
		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06002D5F RID: 11615 RVA: 0x000ECB95 File Offset: 0x000EAD95
		// (set) Token: 0x06002D60 RID: 11616 RVA: 0x000ECBA7 File Offset: 0x000EADA7
		[ConfigurationProperty("prohibitDefaultResolver", DefaultValue = "false")]
		public string ProhibitDefaultResolverString
		{
			get
			{
				return (string)base["prohibitDefaultResolver"];
			}
			set
			{
				base["prohibitDefaultResolver"] = value;
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06002D61 RID: 11617 RVA: 0x000ECBB8 File Offset: 0x000EADB8
		private bool _ProhibitDefaultResolver
		{
			get
			{
				string prohibitDefaultResolverString = this.ProhibitDefaultResolverString;
				bool result;
				XmlConvert.TryToBoolean(prohibitDefaultResolverString, out result);
				return result;
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x000ECBD8 File Offset: 0x000EADD8
		internal static bool ProhibitDefaultUrlResolver
		{
			get
			{
				XmlReaderSection xmlReaderSection = ConfigurationManager.GetSection(XmlConfigurationString.XmlReaderSectionPath) as XmlReaderSection;
				return xmlReaderSection != null && xmlReaderSection._ProhibitDefaultResolver;
			}
		}

		// Token: 0x06002D63 RID: 11619 RVA: 0x000ECC00 File Offset: 0x000EAE00
		internal static XmlResolver CreateDefaultResolver()
		{
			if (XmlReaderSection.ProhibitDefaultUrlResolver)
			{
				return null;
			}
			return new XmlUrlResolver();
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x000ECC10 File Offset: 0x000EAE10
		// (set) Token: 0x06002D65 RID: 11621 RVA: 0x000ECC22 File Offset: 0x000EAE22
		[ConfigurationProperty("CollapseWhiteSpaceIntoEmptyString", DefaultValue = "false")]
		public string CollapseWhiteSpaceIntoEmptyStringString
		{
			get
			{
				return (string)base["CollapseWhiteSpaceIntoEmptyString"];
			}
			set
			{
				base["CollapseWhiteSpaceIntoEmptyString"] = value;
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x000ECC30 File Offset: 0x000EAE30
		private bool _CollapseWhiteSpaceIntoEmptyString
		{
			get
			{
				string collapseWhiteSpaceIntoEmptyStringString = this.CollapseWhiteSpaceIntoEmptyStringString;
				bool result;
				XmlConvert.TryToBoolean(collapseWhiteSpaceIntoEmptyStringString, out result);
				return result;
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06002D67 RID: 11623 RVA: 0x000ECC50 File Offset: 0x000EAE50
		internal static bool CollapseWhiteSpaceIntoEmptyString
		{
			get
			{
				XmlReaderSection xmlReaderSection = ConfigurationManager.GetSection(XmlConfigurationString.XmlReaderSectionPath) as XmlReaderSection;
				return xmlReaderSection != null && xmlReaderSection._CollapseWhiteSpaceIntoEmptyString;
			}
		}
	}
}
