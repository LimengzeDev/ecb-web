using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000507 RID: 1287
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_DataBar
	{
		// Token: 0x0600333D RID: 13117 RVA: 0x00080CCC File Offset: 0x0007EECC
		public CT_DataBar()
		{
			this.minLengthField = 10U;
			this.maxLengthField = 90U;
			this.showValueField = true;
		}

		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x0600333E RID: 13118 RVA: 0x00080CEB File Offset: 0x0007EEEB
		// (set) Token: 0x0600333F RID: 13119 RVA: 0x00080CF3 File Offset: 0x0007EEF3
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

		// Token: 0x170012CA RID: 4810
		// (get) Token: 0x06003340 RID: 13120 RVA: 0x00080CFC File Offset: 0x0007EEFC
		// (set) Token: 0x06003341 RID: 13121 RVA: 0x00080D04 File Offset: 0x0007EF04
		public CT_Color color
		{
			get
			{
				return this.colorField;
			}
			set
			{
				this.colorField = value;
			}
		}

		// Token: 0x170012CB RID: 4811
		// (get) Token: 0x06003342 RID: 13122 RVA: 0x00080D0D File Offset: 0x0007EF0D
		// (set) Token: 0x06003343 RID: 13123 RVA: 0x00080D15 File Offset: 0x0007EF15
		[DefaultValue(typeof(uint), "10")]
		public uint minLength
		{
			get
			{
				return this.minLengthField;
			}
			set
			{
				this.minLengthField = value;
			}
		}

		// Token: 0x170012CC RID: 4812
		// (get) Token: 0x06003344 RID: 13124 RVA: 0x00080D1E File Offset: 0x0007EF1E
		// (set) Token: 0x06003345 RID: 13125 RVA: 0x00080D26 File Offset: 0x0007EF26
		[DefaultValue(typeof(uint), "90")]
		public uint maxLength
		{
			get
			{
				return this.maxLengthField;
			}
			set
			{
				this.maxLengthField = value;
			}
		}

		// Token: 0x170012CD RID: 4813
		// (get) Token: 0x06003346 RID: 13126 RVA: 0x00080D2F File Offset: 0x0007EF2F
		// (set) Token: 0x06003347 RID: 13127 RVA: 0x00080D37 File Offset: 0x0007EF37
		[DefaultValue(true)]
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

		// Token: 0x06003348 RID: 13128 RVA: 0x00080D40 File Offset: 0x0007EF40
		public static CT_DataBar Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DataBar ct_DataBar = new CT_DataBar();
			ct_DataBar.minLength = XmlHelper.ReadUInt(node.Attributes["minLength"]);
			ct_DataBar.maxLength = XmlHelper.ReadUInt(node.Attributes["maxLength"]);
			if (node.Attributes["showValue"] == null)
			{
				ct_DataBar.showValue = true;
			}
			else
			{
				ct_DataBar.showValue = XmlHelper.ReadBool(node.Attributes["showValue"]);
			}
			ct_DataBar.cfvo = new List<CT_Cfvo>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "color")
				{
					ct_DataBar.color = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cfvo")
				{
					ct_DataBar.cfvo.Add(CT_Cfvo.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DataBar;
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x00080E5C File Offset: 0x0007F05C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "minLength", this.minLength);
			XmlHelper.WriteAttribute(sw, "maxLength", this.maxLength);
			if (this.showValue)
			{
				XmlHelper.WriteAttribute(sw, "showValue", this.showValue);
			}
			sw.Write(">");
			if (this.cfvo != null)
			{
				foreach (CT_Cfvo ct_Cfvo in this.cfvo)
				{
					ct_Cfvo.Write(sw, "cfvo");
				}
			}
			if (this.color != null)
			{
				this.color.Write(sw, "color");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002094 RID: 8340
		private List<CT_Cfvo> cfvoField;

		// Token: 0x04002095 RID: 8341
		private CT_Color colorField;

		// Token: 0x04002096 RID: 8342
		private uint minLengthField;

		// Token: 0x04002097 RID: 8343
		private uint maxLengthField;

		// Token: 0x04002098 RID: 8344
		private bool showValueField;
	}
}
