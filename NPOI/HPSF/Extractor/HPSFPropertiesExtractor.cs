using System;
using System.Globalization;
using System.Text;
using NPOI.HPSF.Wellknown;
using NPOI.POIFS.FileSystem;

namespace NPOI.HPSF.Extractor
{
	// Token: 0x02000148 RID: 328
	public class HPSFPropertiesExtractor : POITextExtractor
	{
		// Token: 0x06000981 RID: 2433 RVA: 0x00025D11 File Offset: 0x00023F11
		public HPSFPropertiesExtractor(POITextExtractor mainExtractor) : base(mainExtractor)
		{
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00025D1A File Offset: 0x00023F1A
		public HPSFPropertiesExtractor(POIDocument doc) : base(doc)
		{
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00025D23 File Offset: 0x00023F23
		public HPSFPropertiesExtractor(POIFSFileSystem fs) : base(new HPSFPropertiesOnlyDocument(fs))
		{
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00025D31 File Offset: 0x00023F31
		public HPSFPropertiesExtractor(NPOIFSFileSystem fs) : base(new HPSFPropertiesOnlyDocument(fs))
		{
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x00025D40 File Offset: 0x00023F40
		public string DocumentSummaryInformationText
		{
			get
			{
				if (this.document == null)
				{
					return "";
				}
				DocumentSummaryInformation documentSummaryInformation = this.document.DocumentSummaryInformation;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(HPSFPropertiesExtractor.GetPropertiesText(documentSummaryInformation));
				CustomProperties customProperties = (documentSummaryInformation == null) ? null : documentSummaryInformation.CustomProperties;
				if (customProperties != null)
				{
					foreach (object obj in customProperties.NameSet())
					{
						string text = obj.ToString();
						string propertyValueText = HPSFPropertiesExtractor.HelperPropertySet.GetPropertyValueText(customProperties[text]);
						stringBuilder.Append(text + " = " + propertyValueText + "\n");
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x00025DDC File Offset: 0x00023FDC
		public string SummaryInformationText
		{
			get
			{
				if (this.document == null)
				{
					return "";
				}
				SummaryInformation summaryInformation = this.document.SummaryInformation;
				return HPSFPropertiesExtractor.GetPropertiesText(summaryInformation);
			}
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00025E0C File Offset: 0x0002400C
		private static string GetPropertiesText(SpecialPropertySet ps)
		{
			if (ps == null)
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			PropertyIDMap propertySetIDMap = ps.PropertySetIDMap;
			Property[] properties = ps.Properties;
			for (int i = 0; i < properties.Length; i++)
			{
				string str = properties[i].ID.ToString(CultureInfo.InvariantCulture);
				object obj = propertySetIDMap.Get(properties[i].ID);
				if (obj != null)
				{
					str = obj.ToString();
				}
				string propertyValueText = HPSFPropertiesExtractor.HelperPropertySet.GetPropertyValueText(properties[i].Value);
				stringBuilder.Append(str + " = " + propertyValueText + "\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x00025EA8 File Offset: 0x000240A8
		public override string Text
		{
			get
			{
				return this.SummaryInformationText + this.DocumentSummaryInformationText;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x00025EBB File Offset: 0x000240BB
		public override POITextExtractor MetadataTextExtractor
		{
			get
			{
				throw new InvalidOperationException("You already have the Metadata Text Extractor, not recursing!");
			}
		}

		// Token: 0x02000149 RID: 329
		public abstract class HelperPropertySet : SpecialPropertySet
		{
			// Token: 0x0600098A RID: 2442 RVA: 0x00025EC7 File Offset: 0x000240C7
			public HelperPropertySet() : base(null)
			{
			}

			// Token: 0x0600098B RID: 2443 RVA: 0x00025ED0 File Offset: 0x000240D0
			public static string GetPropertyValueText(object val)
			{
				if (val == null)
				{
					return "(not set)";
				}
				return SpecialPropertySet.GetPropertyStringValue(val);
			}
		}
	}
}
