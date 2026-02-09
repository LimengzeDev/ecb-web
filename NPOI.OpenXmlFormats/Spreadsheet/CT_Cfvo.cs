using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000505 RID: 1285
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Cfvo
	{
		// Token: 0x06003332 RID: 13106 RVA: 0x00080AE0 File Offset: 0x0007ECE0
		public CT_Cfvo()
		{
			this.gteField = true;
		}

		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x06003333 RID: 13107 RVA: 0x00080AEF File Offset: 0x0007ECEF
		// (set) Token: 0x06003334 RID: 13108 RVA: 0x00080AF7 File Offset: 0x0007ECF7
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x170012C6 RID: 4806
		// (get) Token: 0x06003335 RID: 13109 RVA: 0x00080B00 File Offset: 0x0007ED00
		// (set) Token: 0x06003336 RID: 13110 RVA: 0x00080B08 File Offset: 0x0007ED08
		public ST_CfvoType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x170012C7 RID: 4807
		// (get) Token: 0x06003337 RID: 13111 RVA: 0x00080B11 File Offset: 0x0007ED11
		// (set) Token: 0x06003338 RID: 13112 RVA: 0x00080B19 File Offset: 0x0007ED19
		public string val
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

		// Token: 0x170012C8 RID: 4808
		// (get) Token: 0x06003339 RID: 13113 RVA: 0x00080B22 File Offset: 0x0007ED22
		// (set) Token: 0x0600333A RID: 13114 RVA: 0x00080B2A File Offset: 0x0007ED2A
		[DefaultValue(true)]
		public bool gte
		{
			get
			{
				return this.gteField;
			}
			set
			{
				this.gteField = value;
			}
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x00080B34 File Offset: 0x0007ED34
		public static CT_Cfvo Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Cfvo ct_Cfvo = new CT_Cfvo();
			if (node.Attributes["type"] != null)
			{
				ct_Cfvo.type = (ST_CfvoType)Enum.Parse(typeof(ST_CfvoType), node.Attributes["type"].Value);
			}
			ct_Cfvo.val = XmlHelper.ReadString(node.Attributes["val"]);
			ct_Cfvo.gte = XmlHelper.ReadBool(node.Attributes["gte"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_Cfvo.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Cfvo;
		}

		// Token: 0x0600333C RID: 13116 RVA: 0x00080C28 File Offset: 0x0007EE28
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "val", this.val);
			if (this.gte)
			{
				XmlHelper.WriteAttribute(sw, "gte", this.gte);
			}
			if (this.extLst != null)
			{
				sw.Write(">");
				this.extLst.Write(sw, "extLst");
				sw.Write(string.Format("</{0}>", nodeName));
				return;
			}
			sw.Write("/>");
		}

		// Token: 0x04002089 RID: 8329
		private CT_ExtensionList extLstField;

		// Token: 0x0400208A RID: 8330
		private ST_CfvoType typeField;

		// Token: 0x0400208B RID: 8331
		private string valField;

		// Token: 0x0400208C RID: 8332
		private bool gteField;
	}
}
