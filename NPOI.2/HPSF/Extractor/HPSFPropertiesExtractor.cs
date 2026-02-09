using System;
using System.IO;
using System.Text;
using NPOI.HPSF.Wellknown;
using NPOI.POIFS.FileSystem;
using NPOI.Util;

namespace NPOI.HPSF.Extractor
{
	// Token: 0x02000406 RID: 1030
	public class HPSFPropertiesExtractor : POITextExtractor
	{
		// Token: 0x06002520 RID: 9504 RVA: 0x00070684 File Offset: 0x0006E884
		public HPSFPropertiesExtractor(POITextExtractor mainExtractor) : base(mainExtractor)
		{
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x0007068D File Offset: 0x0006E88D
		public HPSFPropertiesExtractor(POIDocument doc) : base(doc)
		{
		}

		// Token: 0x06002522 RID: 9506 RVA: 0x00070696 File Offset: 0x0006E896
		public HPSFPropertiesExtractor(POIFSFileSystem fs) : base(new HPSFPropertiesExtractor.PropertiesOnlyDocument(fs))
		{
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06002523 RID: 9507 RVA: 0x000706A4 File Offset: 0x0006E8A4
		public string DocumentSummaryInformationText
		{
			get
			{
				DocumentSummaryInformation documentSummaryInformation = this.document.DocumentSummaryInformation;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(HPSFPropertiesExtractor.GetPropertiesText(documentSummaryInformation));
				CustomProperties customProperties = documentSummaryInformation.CustomProperties;
				foreach (object obj in customProperties.Keys)
				{
					string text = (string)obj;
					string propertyValueText = HPSFPropertiesExtractor.GetPropertyValueText(customProperties[text]);
					stringBuilder.Append(text + " = " + propertyValueText + "\n");
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06002524 RID: 9508 RVA: 0x0007072C File Offset: 0x0006E92C
		public string SummaryInformationText
		{
			get
			{
				SummaryInformation summaryInformation = this.document.SummaryInformation;
				return HPSFPropertiesExtractor.GetPropertiesText(summaryInformation);
			}
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x0007074C File Offset: 0x0006E94C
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
				string str = properties[i].ID.ToString();
				object obj = propertySetIDMap.Get(properties[i].ID);
				if (obj != null)
				{
					str = obj.ToString();
				}
				string propertyValueText = HPSFPropertiesExtractor.GetPropertyValueText(properties[i].Value);
				stringBuilder.Append(str + " = " + propertyValueText + "\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002526 RID: 9510 RVA: 0x000707E4 File Offset: 0x0006E9E4
		private static string GetPropertyValueText(object val)
		{
			if (val == null)
			{
				return "(not set)";
			}
			if (!(val is byte[]))
			{
				return val.ToString();
			}
			byte[] array = (byte[])val;
			if (array.Length == 0)
			{
				return "";
			}
			if (array.Length == 1)
			{
				return array[0].ToString();
			}
			if (array.Length == 2)
			{
				return LittleEndian.GetUShort(array).ToString();
			}
			if (array.Length == 4)
			{
				return LittleEndian.GetUInt(array).ToString();
			}
			return array.ToString();
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06002527 RID: 9511 RVA: 0x0007085E File Offset: 0x0006EA5E
		public override string Text
		{
			get
			{
				return this.SummaryInformationText + this.DocumentSummaryInformationText;
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06002528 RID: 9512 RVA: 0x00070871 File Offset: 0x0006EA71
		public override POITextExtractor MetadataTextExtractor
		{
			get
			{
				throw new InvalidOperationException("You already have the Metadata Text Extractor, not recursing!");
			}
		}

		// Token: 0x02000407 RID: 1031
		private class PropertiesOnlyDocument : POIDocument
		{
			// Token: 0x06002529 RID: 9513 RVA: 0x0007087D File Offset: 0x0006EA7D
			public PropertiesOnlyDocument(POIFSFileSystem fs) : base(fs)
			{
			}

			// Token: 0x0600252A RID: 9514 RVA: 0x00070886 File Offset: 0x0006EA86
			public override void Write(Stream out1)
			{
				throw new InvalidOperationException("Unable to write, only for properties!");
			}
		}
	}
}
