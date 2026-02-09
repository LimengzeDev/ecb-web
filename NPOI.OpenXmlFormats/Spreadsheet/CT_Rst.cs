using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000265 RID: 613
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Rst
	{
		// Token: 0x06001A38 RID: 6712 RVA: 0x0003E864 File Offset: 0x0003CA64
		public void Set(CT_Rst o)
		{
			this.tField = o.tField;
			this.rField = o.rField;
			this.rPhField = o.rPhField;
			this.phoneticPrField = o.phoneticPrField;
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x0003E898 File Offset: 0x0003CA98
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}>", nodeName));
			if (this.t != null)
			{
				sw.Write(string.Format("<t xml:space=\"preserve\">{0}</t>", XmlHelper.ExcelEncodeString(XmlHelper.EncodeXml(this.t))));
			}
			if (this.r != null)
			{
				foreach (CT_RElt ct_RElt in this.r)
				{
					ct_RElt.Write(sw, "r");
				}
			}
			if (this.rPh != null)
			{
				foreach (CT_PhoneticRun ct_PhoneticRun in this.rPh)
				{
					ct_PhoneticRun.Write(sw, "rPh");
				}
			}
			if (this.phoneticPr != null)
			{
				this.phoneticPr.Write(sw, "phoneticPr");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x0003E9AC File Offset: 0x0003CBAC
		public bool IsSetT()
		{
			return this.tField != null;
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x0003E9BA File Offset: 0x0003CBBA
		public void unsetT()
		{
			this.tField = null;
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06001A3C RID: 6716 RVA: 0x0003E9C3 File Offset: 0x0003CBC3
		// (set) Token: 0x06001A3D RID: 6717 RVA: 0x0003E9CB File Offset: 0x0003CBCB
		[XmlElement("t", DataType = "string")]
		public string t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06001A3E RID: 6718 RVA: 0x0003E9D4 File Offset: 0x0003CBD4
		// (set) Token: 0x06001A3F RID: 6719 RVA: 0x0003E9DC File Offset: 0x0003CBDC
		[XmlElement("r")]
		public List<CT_RElt> r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06001A40 RID: 6720 RVA: 0x0003E9E8 File Offset: 0x0003CBE8
		// (set) Token: 0x06001A41 RID: 6721 RVA: 0x0003EDA0 File Offset: 0x0003CFA0
		[XmlIgnore]
		public string XmlText
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (StringWriter stringWriter = new StringWriter(stringBuilder))
				{
					if (this.rField != null && this.rField.Count > 0)
					{
						foreach (CT_RElt ct_RElt in this.rField)
						{
							stringWriter.Write("<r>");
							if (ct_RElt.rPr != null)
							{
								stringWriter.Write("<rPr>");
								if (ct_RElt.rPr.b != null && ct_RElt.rPr.b.val)
								{
									stringWriter.Write("<b/>");
								}
								if (ct_RElt.rPr.i != null && ct_RElt.rPr.i.val)
								{
									stringWriter.Write("<i/>");
								}
								if (ct_RElt.rPr.u != null)
								{
									stringWriter.Write("<u val=\"" + ct_RElt.rPr.u.val + "\"/>");
								}
								if (ct_RElt.rPr.color != null && ct_RElt.rPr.color.theme > 0U)
								{
									stringWriter.Write("<color theme=\"" + ct_RElt.rPr.color.theme + "\"/>");
								}
								if (ct_RElt.rPr.rFont != null)
								{
									stringWriter.Write("<rFont val=\"" + ct_RElt.rPr.rFont.val + "\"/>");
								}
								if (ct_RElt.rPr.family != null)
								{
									stringWriter.Write("<family val=\"" + ct_RElt.rPr.family.val + "\"/>");
								}
								if (ct_RElt.rPr.charset != null)
								{
									stringWriter.Write("<charset val=\"" + ct_RElt.rPr.charset.val + "\"/>");
								}
								if (ct_RElt.rPr.scheme != null)
								{
									stringWriter.Write("<scheme val=\"" + ct_RElt.rPr.scheme.val + "\"/>");
								}
								if (ct_RElt.rPr.sz != null)
								{
									stringWriter.Write("<sz val=\"" + ct_RElt.rPr.sz.val + "\"/>");
								}
								if (ct_RElt.rPr.vertAlign != null)
								{
									stringWriter.Write("<vertAlign val=\"" + ct_RElt.rPr.vertAlign.val + "\"/>");
								}
								stringWriter.Write("</rPr>");
							}
							if (ct_RElt.t != null)
							{
								stringWriter.Write("<t");
								if (ct_RElt.t.IndexOf(' ') >= 0)
								{
									stringWriter.Write(" xml:space=\"preserve\"");
								}
								stringWriter.Write(">");
								stringWriter.Write(XmlHelper.EncodeXml(ct_RElt.t));
								stringWriter.Write("</t>");
							}
							stringWriter.Write("</r>");
						}
					}
					if (this.t != null)
					{
						stringWriter.Write("<t");
						if (this.t.IndexOf(' ') >= 0)
						{
							stringWriter.Write(" xml:space=\"preserve\"");
						}
						stringWriter.Write(">");
						stringWriter.Write(XmlHelper.EncodeXml(this.t));
						stringWriter.Write("</t>");
					}
					this.xmltext = stringBuilder.ToString();
				}
				return this.xmltext;
			}
			set
			{
				this.xmltext = value;
			}
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x0003EDAC File Offset: 0x0003CFAC
		public CT_RElt AddNewR()
		{
			if (this.rField == null)
			{
				this.rField = new List<CT_RElt>();
			}
			CT_RElt ct_RElt = new CT_RElt();
			this.rField.Add(ct_RElt);
			return ct_RElt;
		}

		// Token: 0x06001A43 RID: 6723 RVA: 0x0003EDDF File Offset: 0x0003CFDF
		public int sizeOfRArray()
		{
			if (this.rField != null)
			{
				return this.r.Count;
			}
			return 0;
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x0003EDF6 File Offset: 0x0003CFF6
		public CT_RElt GetRArray(int index)
		{
			if (this.rField != null)
			{
				return this.rField[index];
			}
			return null;
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06001A45 RID: 6725 RVA: 0x0003EE0E File Offset: 0x0003D00E
		// (set) Token: 0x06001A46 RID: 6726 RVA: 0x0003EE16 File Offset: 0x0003D016
		[XmlElement("rPh")]
		public List<CT_PhoneticRun> rPh
		{
			get
			{
				return this.rPhField;
			}
			set
			{
				this.rPhField = value;
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06001A47 RID: 6727 RVA: 0x0003EE1F File Offset: 0x0003D01F
		// (set) Token: 0x06001A48 RID: 6728 RVA: 0x0003EE27 File Offset: 0x0003D027
		[XmlElement("phoneticPr")]
		public CT_PhoneticPr phoneticPr
		{
			get
			{
				return this.phoneticPrField;
			}
			set
			{
				this.phoneticPrField = value;
			}
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x0003EE30 File Offset: 0x0003D030
		public static CT_Rst Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_Rst ct_Rst = new CT_Rst();
			ct_Rst.r = new List<CT_RElt>();
			ct_Rst.rPh = new List<CT_PhoneticRun>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "phoneticPr")
				{
					ct_Rst.phoneticPr = CT_PhoneticPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "r")
				{
					ct_Rst.r.Add(CT_RElt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "rPh")
				{
					ct_Rst.rPh.Add(CT_PhoneticRun.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "t")
				{
					ct_Rst.t = xmlNode.InnerText.Replace("\r", "");
				}
			}
			return ct_Rst;
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x0003EF40 File Offset: 0x0003D140
		public int SizeOfRArray()
		{
			return this.r.Count;
		}

		// Token: 0x04000E03 RID: 3587
		private string tField;

		// Token: 0x04000E04 RID: 3588
		private List<CT_RElt> rField;

		// Token: 0x04000E05 RID: 3589
		private List<CT_PhoneticRun> rPhField;

		// Token: 0x04000E06 RID: 3590
		private CT_PhoneticPr phoneticPrField;

		// Token: 0x04000E07 RID: 3591
		private string xmltext;
	}
}
