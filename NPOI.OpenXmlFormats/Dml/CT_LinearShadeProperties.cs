using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200044D RID: 1101
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_LinearShadeProperties
	{
		// Token: 0x06002BDA RID: 11226 RVA: 0x000746B4 File Offset: 0x000728B4
		public static CT_LinearShadeProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_LinearShadeProperties
			{
				ang = XmlHelper.ReadInt(node.Attributes["ang"]),
				scaled = XmlHelper.ReadBool(node.Attributes["scaled"])
			};
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x00074704 File Offset: 0x00072904
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "ang", this.ang);
			XmlHelper.WriteAttribute(sw, "scaled", this.scaled);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x06002BDC RID: 11228 RVA: 0x00074760 File Offset: 0x00072960
		// (set) Token: 0x06002BDD RID: 11229 RVA: 0x00074768 File Offset: 0x00072968
		[XmlAttribute]
		public int ang
		{
			get
			{
				return this.angField;
			}
			set
			{
				this.angField = value;
			}
		}

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06002BDE RID: 11230 RVA: 0x00074771 File Offset: 0x00072971
		// (set) Token: 0x06002BDF RID: 11231 RVA: 0x00074779 File Offset: 0x00072979
		[XmlIgnore]
		public bool angSpecified
		{
			get
			{
				return this.angFieldSpecified;
			}
			set
			{
				this.angFieldSpecified = value;
			}
		}

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06002BE0 RID: 11232 RVA: 0x00074782 File Offset: 0x00072982
		// (set) Token: 0x06002BE1 RID: 11233 RVA: 0x0007478A File Offset: 0x0007298A
		[XmlAttribute]
		public bool scaled
		{
			get
			{
				return this.scaledField;
			}
			set
			{
				this.scaledField = value;
			}
		}

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x06002BE2 RID: 11234 RVA: 0x00074793 File Offset: 0x00072993
		// (set) Token: 0x06002BE3 RID: 11235 RVA: 0x0007479B File Offset: 0x0007299B
		[XmlIgnore]
		public bool scaledSpecified
		{
			get
			{
				return this.scaledFieldSpecified;
			}
			set
			{
				this.scaledFieldSpecified = value;
			}
		}

		// Token: 0x04001BF4 RID: 7156
		private int angField;

		// Token: 0x04001BF5 RID: 7157
		private bool angFieldSpecified;

		// Token: 0x04001BF6 RID: 7158
		private bool scaledField;

		// Token: 0x04001BF7 RID: 7159
		private bool scaledFieldSpecified;
	}
}
