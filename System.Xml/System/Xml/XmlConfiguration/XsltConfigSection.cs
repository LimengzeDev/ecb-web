using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Xml.XmlConfiguration
{
	// Token: 0x020002F5 RID: 757
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XsltConfigSection : ConfigurationSection
	{
		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06002D69 RID: 11625 RVA: 0x000ECC80 File Offset: 0x000EAE80
		// (set) Token: 0x06002D6A RID: 11626 RVA: 0x000ECC92 File Offset: 0x000EAE92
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

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06002D6B RID: 11627 RVA: 0x000ECCA0 File Offset: 0x000EAEA0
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

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06002D6C RID: 11628 RVA: 0x000ECCC0 File Offset: 0x000EAEC0
		private static bool s_ProhibitDefaultUrlResolver
		{
			get
			{
				XsltConfigSection xsltConfigSection = ConfigurationManager.GetSection(XmlConfigurationString.XsltSectionPath) as XsltConfigSection;
				return xsltConfigSection != null && xsltConfigSection._ProhibitDefaultResolver;
			}
		}

		// Token: 0x06002D6D RID: 11629 RVA: 0x000ECCE8 File Offset: 0x000EAEE8
		internal static XmlResolver CreateDefaultResolver()
		{
			if (XsltConfigSection.s_ProhibitDefaultUrlResolver)
			{
				return XmlNullResolver.Singleton;
			}
			return new XmlUrlResolver();
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x000ECCFC File Offset: 0x000EAEFC
		// (set) Token: 0x06002D6F RID: 11631 RVA: 0x000ECD0E File Offset: 0x000EAF0E
		[ConfigurationProperty("limitXPathComplexity", DefaultValue = "true")]
		internal string LimitXPathComplexityString
		{
			get
			{
				return (string)base["limitXPathComplexity"];
			}
			set
			{
				base["limitXPathComplexity"] = value;
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06002D70 RID: 11632 RVA: 0x000ECD1C File Offset: 0x000EAF1C
		private bool _LimitXPathComplexity
		{
			get
			{
				string limitXPathComplexityString = this.LimitXPathComplexityString;
				bool result = true;
				XmlConvert.TryToBoolean(limitXPathComplexityString, out result);
				return result;
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06002D71 RID: 11633 RVA: 0x000ECD3C File Offset: 0x000EAF3C
		internal static bool LimitXPathComplexity
		{
			get
			{
				XsltConfigSection xsltConfigSection = ConfigurationManager.GetSection(XmlConfigurationString.XsltSectionPath) as XsltConfigSection;
				return xsltConfigSection == null || xsltConfigSection._LimitXPathComplexity;
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06002D72 RID: 11634 RVA: 0x000ECD64 File Offset: 0x000EAF64
		// (set) Token: 0x06002D73 RID: 11635 RVA: 0x000ECD76 File Offset: 0x000EAF76
		[ConfigurationProperty("enableMemberAccessForXslCompiledTransform", DefaultValue = "False")]
		internal string EnableMemberAccessForXslCompiledTransformString
		{
			get
			{
				return (string)base["enableMemberAccessForXslCompiledTransform"];
			}
			set
			{
				base["enableMemberAccessForXslCompiledTransform"] = value;
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06002D74 RID: 11636 RVA: 0x000ECD84 File Offset: 0x000EAF84
		private bool _EnableMemberAccessForXslCompiledTransform
		{
			get
			{
				string enableMemberAccessForXslCompiledTransformString = this.EnableMemberAccessForXslCompiledTransformString;
				bool result = false;
				XmlConvert.TryToBoolean(enableMemberAccessForXslCompiledTransformString, out result);
				return result;
			}
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06002D75 RID: 11637 RVA: 0x000ECDA4 File Offset: 0x000EAFA4
		internal static bool EnableMemberAccessForXslCompiledTransform
		{
			get
			{
				XsltConfigSection xsltConfigSection = ConfigurationManager.GetSection(XmlConfigurationString.XsltSectionPath) as XsltConfigSection;
				return xsltConfigSection != null && xsltConfigSection._EnableMemberAccessForXslCompiledTransform;
			}
		}
	}
}
