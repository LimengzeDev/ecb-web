using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000454 RID: 1108
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_PatternFillProperties
	{
		// Token: 0x06002C25 RID: 11301 RVA: 0x00074F4C File Offset: 0x0007314C
		public static CT_PatternFillProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PatternFillProperties ct_PatternFillProperties = new CT_PatternFillProperties();
			if (node.Attributes["prst"] != null)
			{
				ct_PatternFillProperties.prst = (ST_PresetPatternVal)Enum.Parse(typeof(ST_PresetPatternVal), node.Attributes["prst"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "fgClr")
				{
					ct_PatternFillProperties.fgClr = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bgClr")
				{
					ct_PatternFillProperties.bgClr = CT_Color.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PatternFillProperties;
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x0007502C File Offset: 0x0007322C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "prst", this.prst.ToString());
			sw.Write(">");
			if (this.fgClr != null)
			{
				this.fgClr.Write(sw, "fgClr");
			}
			if (this.bgClr != null)
			{
				this.bgClr.Write(sw, "bgClr");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x06002C28 RID: 11304 RVA: 0x000750BB File Offset: 0x000732BB
		// (set) Token: 0x06002C29 RID: 11305 RVA: 0x000750C3 File Offset: 0x000732C3
		[XmlElement(Order = 0)]
		public CT_Color fgClr
		{
			get
			{
				return this.fgClrField;
			}
			set
			{
				this.fgClrField = value;
			}
		}

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06002C2A RID: 11306 RVA: 0x000750CC File Offset: 0x000732CC
		// (set) Token: 0x06002C2B RID: 11307 RVA: 0x000750D4 File Offset: 0x000732D4
		[XmlElement(Order = 1)]
		public CT_Color bgClr
		{
			get
			{
				return this.bgClrField;
			}
			set
			{
				this.bgClrField = value;
			}
		}

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06002C2C RID: 11308 RVA: 0x000750DD File Offset: 0x000732DD
		// (set) Token: 0x06002C2D RID: 11309 RVA: 0x000750E5 File Offset: 0x000732E5
		[XmlAttribute]
		public ST_PresetPatternVal prst
		{
			get
			{
				return this.prstField;
			}
			set
			{
				this.prstField = value;
			}
		}

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06002C2E RID: 11310 RVA: 0x000750EE File Offset: 0x000732EE
		// (set) Token: 0x06002C2F RID: 11311 RVA: 0x000750F6 File Offset: 0x000732F6
		[XmlIgnore]
		public bool prstSpecified
		{
			get
			{
				return this.prstFieldSpecified;
			}
			set
			{
				this.prstFieldSpecified = value;
			}
		}

		// Token: 0x04001C19 RID: 7193
		private CT_Color fgClrField;

		// Token: 0x04001C1A RID: 7194
		private CT_Color bgClrField;

		// Token: 0x04001C1B RID: 7195
		private ST_PresetPatternVal prstField;

		// Token: 0x04001C1C RID: 7196
		private bool prstFieldSpecified;
	}
}
