using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000591 RID: 1425
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_VerticalAlignFontProperty
	{
		// Token: 0x170014DD RID: 5341
		// (get) Token: 0x06003850 RID: 14416 RVA: 0x000887FE File Offset: 0x000869FE
		// (set) Token: 0x06003851 RID: 14417 RVA: 0x00088806 File Offset: 0x00086A06
		[XmlAttribute]
		public ST_VerticalAlignRun val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x06003852 RID: 14418 RVA: 0x00088810 File Offset: 0x00086A10
		public static CT_VerticalAlignFontProperty Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_VerticalAlignFontProperty ct_VerticalAlignFontProperty = new CT_VerticalAlignFontProperty();
			if (node.Attributes["val"] != null)
			{
				ct_VerticalAlignFontProperty.val = (ST_VerticalAlignRun)Enum.Parse(typeof(ST_VerticalAlignRun), node.Attributes["val"].Value);
			}
			return ct_VerticalAlignFontProperty;
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x0008886A File Offset: 0x00086A6A
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x0400238F RID: 9103
		private ST_VerticalAlignRun valField;
	}
}
