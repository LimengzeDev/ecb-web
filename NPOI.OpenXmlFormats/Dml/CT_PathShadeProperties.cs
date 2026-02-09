using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200044E RID: 1102
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_PathShadeProperties
	{
		// Token: 0x06002BE6 RID: 11238 RVA: 0x000747B4 File Offset: 0x000729B4
		public static CT_PathShadeProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PathShadeProperties ct_PathShadeProperties = new CT_PathShadeProperties();
			if (node.Attributes["path"] != null)
			{
				ct_PathShadeProperties.path = (ST_PathShadeType)Enum.Parse(typeof(ST_PathShadeType), node.Attributes["path"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "fillToRect")
				{
					ct_PathShadeProperties.fillToRect = CT_RelativeRect.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PathShadeProperties;
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x00074874 File Offset: 0x00072A74
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "path", this.path.ToString());
			sw.Write(">");
			if (this.fillToRect != null)
			{
				this.fillToRect.Write(sw, "fillToRect");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06002BE8 RID: 11240 RVA: 0x000748E2 File Offset: 0x00072AE2
		// (set) Token: 0x06002BE9 RID: 11241 RVA: 0x000748EA File Offset: 0x00072AEA
		[XmlElement(Order = 0)]
		public CT_RelativeRect fillToRect
		{
			get
			{
				return this.fillToRectField;
			}
			set
			{
				this.fillToRectField = value;
			}
		}

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06002BEA RID: 11242 RVA: 0x000748F3 File Offset: 0x00072AF3
		// (set) Token: 0x06002BEB RID: 11243 RVA: 0x000748FB File Offset: 0x00072AFB
		[XmlAttribute]
		public ST_PathShadeType path
		{
			get
			{
				return this.pathField;
			}
			set
			{
				this.pathField = value;
			}
		}

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06002BEC RID: 11244 RVA: 0x00074904 File Offset: 0x00072B04
		// (set) Token: 0x06002BED RID: 11245 RVA: 0x0007490C File Offset: 0x00072B0C
		[XmlIgnore]
		public bool pathSpecified
		{
			get
			{
				return this.pathFieldSpecified;
			}
			set
			{
				this.pathFieldSpecified = value;
			}
		}

		// Token: 0x04001BF8 RID: 7160
		private CT_RelativeRect fillToRectField;

		// Token: 0x04001BF9 RID: 7161
		private ST_PathShadeType pathField;

		// Token: 0x04001BFA RID: 7162
		private bool pathFieldSpecified;
	}
}
