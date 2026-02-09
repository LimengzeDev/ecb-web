using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000284 RID: 644
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PatternFill
	{
		// Token: 0x06001CEF RID: 7407 RVA: 0x0004510F File Offset: 0x0004330F
		public bool IsSetPatternType()
		{
			return this.patternTypeField != ST_PatternType.none;
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x0004511D File Offset: 0x0004331D
		public CT_Color AddNewFgColor()
		{
			this.fgColorField = new CT_Color();
			return this.fgColorField;
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x00045130 File Offset: 0x00043330
		public CT_Color AddNewBgColor()
		{
			this.bgColorField = new CT_Color();
			return this.bgColorField;
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x00045143 File Offset: 0x00043343
		public void UnsetPatternType()
		{
			this.patternTypeField = ST_PatternType.none;
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x0004514C File Offset: 0x0004334C
		public void UnsetFgColor()
		{
			this.fgColorField = null;
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x00045155 File Offset: 0x00043355
		public void UnsetBgColor()
		{
			this.bgColorField = null;
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x00045160 File Offset: 0x00043360
		public static CT_PatternFill Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PatternFill ct_PatternFill = new CT_PatternFill();
			if (node.Attributes["patternType"] != null)
			{
				ct_PatternFill.patternType = (ST_PatternType)Enum.Parse(typeof(ST_PatternType), node.Attributes["patternType"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "fgColor")
				{
					ct_PatternFill.fgColor = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bgColor")
				{
					ct_PatternFill.bgColor = CT_Color.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PatternFill;
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x00045240 File Offset: 0x00043440
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "patternType", this.patternType.ToString());
			if (this.fgColor == null && this.bgColor == null)
			{
				sw.Write("/>");
				return;
			}
			sw.Write(">");
			if (this.fgColor != null)
			{
				this.fgColor.Write(sw, "fgColor");
			}
			if (this.bgColor != null)
			{
				this.bgColor.Write(sw, "bgColor");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06001CF7 RID: 7415 RVA: 0x000452E3 File Offset: 0x000434E3
		// (set) Token: 0x06001CF8 RID: 7416 RVA: 0x000452EB File Offset: 0x000434EB
		[XmlElement]
		public CT_Color fgColor
		{
			get
			{
				return this.fgColorField;
			}
			set
			{
				this.fgColorField = value;
			}
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x000452F4 File Offset: 0x000434F4
		public bool IsSetBgColor()
		{
			return this.bgColorField != null;
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x00045302 File Offset: 0x00043502
		public bool IsSetFgColor()
		{
			return this.fgColorField != null;
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06001CFB RID: 7419 RVA: 0x00045310 File Offset: 0x00043510
		// (set) Token: 0x06001CFC RID: 7420 RVA: 0x00045318 File Offset: 0x00043518
		[XmlElement]
		public CT_Color bgColor
		{
			get
			{
				return this.bgColorField;
			}
			set
			{
				this.bgColorField = value;
			}
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06001CFD RID: 7421 RVA: 0x00045321 File Offset: 0x00043521
		// (set) Token: 0x06001CFE RID: 7422 RVA: 0x00045329 File Offset: 0x00043529
		[XmlAttribute]
		public ST_PatternType patternType
		{
			get
			{
				return this.patternTypeField;
			}
			set
			{
				this.patternTypeField = value;
			}
		}

		// Token: 0x04000ED7 RID: 3799
		private CT_Color fgColorField;

		// Token: 0x04000ED8 RID: 3800
		private CT_Color bgColorField;

		// Token: 0x04000ED9 RID: 3801
		private ST_PatternType patternTypeField;
	}
}
