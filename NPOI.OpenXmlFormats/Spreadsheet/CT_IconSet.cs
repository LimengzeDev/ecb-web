using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000508 RID: 1288
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_IconSet
	{
		// Token: 0x0600334A RID: 13130 RVA: 0x00080F40 File Offset: 0x0007F140
		public CT_IconSet()
		{
			this.iconSetField = ST_IconSetType.Item3TrafficLights1;
			this.showValueField = true;
			this.percentField = true;
			this.reverseField = false;
		}

		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x0600334B RID: 13131 RVA: 0x00080F64 File Offset: 0x0007F164
		// (set) Token: 0x0600334C RID: 13132 RVA: 0x00080F6C File Offset: 0x0007F16C
		[XmlElement]
		public List<CT_Cfvo> cfvo
		{
			get
			{
				return this.cfvoField;
			}
			set
			{
				this.cfvoField = value;
			}
		}

		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x0600334D RID: 13133 RVA: 0x00080F75 File Offset: 0x0007F175
		// (set) Token: 0x0600334E RID: 13134 RVA: 0x00080F7D File Offset: 0x0007F17D
		[XmlAttribute]
		[DefaultValue(ST_IconSetType.Item3TrafficLights1)]
		public ST_IconSetType iconSet
		{
			get
			{
				return this.iconSetField;
			}
			set
			{
				this.iconSetField = value;
			}
		}

		// Token: 0x170012D0 RID: 4816
		// (get) Token: 0x0600334F RID: 13135 RVA: 0x00080F86 File Offset: 0x0007F186
		// (set) Token: 0x06003350 RID: 13136 RVA: 0x00080F8E File Offset: 0x0007F18E
		[DefaultValue(true)]
		[XmlAttribute]
		public bool showValue
		{
			get
			{
				return this.showValueField;
			}
			set
			{
				this.showValueField = value;
			}
		}

		// Token: 0x170012D1 RID: 4817
		// (get) Token: 0x06003351 RID: 13137 RVA: 0x00080F97 File Offset: 0x0007F197
		// (set) Token: 0x06003352 RID: 13138 RVA: 0x00080F9F File Offset: 0x0007F19F
		[XmlAttribute]
		[DefaultValue(true)]
		public bool percent
		{
			get
			{
				return this.percentField;
			}
			set
			{
				this.percentField = value;
			}
		}

		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x06003353 RID: 13139 RVA: 0x00080FA8 File Offset: 0x0007F1A8
		// (set) Token: 0x06003354 RID: 13140 RVA: 0x00080FB0 File Offset: 0x0007F1B0
		[XmlAttribute]
		[DefaultValue(false)]
		public bool reverse
		{
			get
			{
				return this.reverseField;
			}
			set
			{
				this.reverseField = value;
			}
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x00080FBC File Offset: 0x0007F1BC
		public static CT_IconSet Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_IconSet ct_IconSet = new CT_IconSet();
			if (node.Attributes["iconSet"] != null)
			{
				ct_IconSet.iconSet = (ST_IconSetType)Enum.Parse(typeof(ST_IconSetType), "Item" + node.Attributes["iconSet"].Value);
			}
			ct_IconSet.showValue = XmlHelper.ReadBool(node.Attributes["showValue"]);
			ct_IconSet.percent = XmlHelper.ReadBool(node.Attributes["percent"]);
			ct_IconSet.reverse = XmlHelper.ReadBool(node.Attributes["reverse"]);
			ct_IconSet.cfvo = new List<CT_Cfvo>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cfvo")
				{
					ct_IconSet.cfvo.Add(CT_Cfvo.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_IconSet;
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x000810E8 File Offset: 0x0007F2E8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			if (this.iconSet != ST_IconSetType.Item3TrafficLights1)
			{
				XmlHelper.WriteAttribute(sw, "iconSet", this.iconSet.ToString().Replace("Item", ""));
			}
			if (this.showValue)
			{
				XmlHelper.WriteAttribute(sw, "showValue", this.showValue);
			}
			if (this.percent)
			{
				XmlHelper.WriteAttribute(sw, "percent", this.percent);
			}
			if (this.reverse)
			{
				XmlHelper.WriteAttribute(sw, "reverse", this.reverse);
			}
			sw.Write(">");
			if (this.cfvo != null)
			{
				foreach (CT_Cfvo ct_Cfvo in this.cfvo)
				{
					ct_Cfvo.Write(sw, "cfvo");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002099 RID: 8345
		private List<CT_Cfvo> cfvoField;

		// Token: 0x0400209A RID: 8346
		private ST_IconSetType iconSetField;

		// Token: 0x0400209B RID: 8347
		private bool showValueField;

		// Token: 0x0400209C RID: 8348
		private bool percentField;

		// Token: 0x0400209D RID: 8349
		private bool reverseField;
	}
}
