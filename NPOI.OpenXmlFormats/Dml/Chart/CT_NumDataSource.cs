using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000E0 RID: 224
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_NumDataSource
	{
		// Token: 0x0600086A RID: 2154 RVA: 0x00013E84 File Offset: 0x00012084
		public static CT_NumDataSource Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NumDataSource ct_NumDataSource = new CT_NumDataSource();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "numLit")
				{
					ct_NumDataSource.numLit = CT_NumData.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numRef")
				{
					ct_NumDataSource.numRef = CT_NumRef.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_NumDataSource;
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00013F24 File Offset: 0x00012124
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.numLit != null)
			{
				this.numLit.Write(sw, "numLit");
			}
			if (this.numRef != null)
			{
				this.numRef.Write(sw, "numRef");
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00013F90 File Offset: 0x00012190
		public CT_NumRef AddNewNumRef()
		{
			this.numRefField = new CT_NumRef();
			return this.numRefField;
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x00013FA3 File Offset: 0x000121A3
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x00013FAB File Offset: 0x000121AB
		public CT_NumData numLit
		{
			get
			{
				return this.numLitField;
			}
			set
			{
				this.numLitField = value;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x00013FB4 File Offset: 0x000121B4
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x00013FBC File Offset: 0x000121BC
		public CT_NumRef numRef
		{
			get
			{
				return this.numRefField;
			}
			set
			{
				this.numRefField = value;
			}
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x00013FC5 File Offset: 0x000121C5
		public CT_NumData AddNewNumLit()
		{
			this.numLit = new CT_NumData();
			return this.numLit;
		}

		// Token: 0x040004B2 RID: 1202
		private CT_NumData numLitField;

		// Token: 0x040004B3 RID: 1203
		private CT_NumRef numRefField;
	}
}
