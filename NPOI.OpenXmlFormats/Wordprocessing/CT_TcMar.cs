using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000674 RID: 1652
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TcMar
	{
		// Token: 0x060045D3 RID: 17875 RVA: 0x000A8E44 File Offset: 0x000A7044
		public static CT_TcMar Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TcMar ct_TcMar = new CT_TcMar();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "top")
				{
					ct_TcMar.top = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "left")
				{
					ct_TcMar.left = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bottom")
				{
					ct_TcMar.bottom = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "right")
				{
					ct_TcMar.right = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TcMar;
		}

		// Token: 0x060045D4 RID: 17876 RVA: 0x000A8F2C File Offset: 0x000A712C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.top != null)
			{
				this.top.Write(sw, "top");
			}
			if (this.left != null)
			{
				this.left.Write(sw, "left");
			}
			if (this.bottom != null)
			{
				this.bottom.Write(sw, "bottom");
			}
			if (this.right != null)
			{
				this.right.Write(sw, "right");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A7A RID: 6778
		// (get) Token: 0x060045D5 RID: 17877 RVA: 0x000A8FCA File Offset: 0x000A71CA
		// (set) Token: 0x060045D6 RID: 17878 RVA: 0x000A8FD2 File Offset: 0x000A71D2
		[XmlElement(Order = 0)]
		public CT_TblWidth top
		{
			get
			{
				return this.topField;
			}
			set
			{
				this.topField = value;
			}
		}

		// Token: 0x17001A7B RID: 6779
		// (get) Token: 0x060045D7 RID: 17879 RVA: 0x000A8FDB File Offset: 0x000A71DB
		// (set) Token: 0x060045D8 RID: 17880 RVA: 0x000A8FE3 File Offset: 0x000A71E3
		[XmlElement(Order = 1)]
		public CT_TblWidth left
		{
			get
			{
				return this.leftField;
			}
			set
			{
				this.leftField = value;
			}
		}

		// Token: 0x17001A7C RID: 6780
		// (get) Token: 0x060045D9 RID: 17881 RVA: 0x000A8FEC File Offset: 0x000A71EC
		// (set) Token: 0x060045DA RID: 17882 RVA: 0x000A8FF4 File Offset: 0x000A71F4
		[XmlElement(Order = 2)]
		public CT_TblWidth bottom
		{
			get
			{
				return this.bottomField;
			}
			set
			{
				this.bottomField = value;
			}
		}

		// Token: 0x17001A7D RID: 6781
		// (get) Token: 0x060045DB RID: 17883 RVA: 0x000A8FFD File Offset: 0x000A71FD
		// (set) Token: 0x060045DC RID: 17884 RVA: 0x000A9005 File Offset: 0x000A7205
		[XmlElement(Order = 3)]
		public CT_TblWidth right
		{
			get
			{
				return this.rightField;
			}
			set
			{
				this.rightField = value;
			}
		}

		// Token: 0x04002BE6 RID: 11238
		private CT_TblWidth topField;

		// Token: 0x04002BE7 RID: 11239
		private CT_TblWidth leftField;

		// Token: 0x04002BE8 RID: 11240
		private CT_TblWidth bottomField;

		// Token: 0x04002BE9 RID: 11241
		private CT_TblWidth rightField;
	}
}
