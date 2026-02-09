using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000E4 RID: 228
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_AxDataSource
	{
		// Token: 0x06000893 RID: 2195 RVA: 0x000145F0 File Offset: 0x000127F0
		public static CT_AxDataSource Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_AxDataSource ct_AxDataSource = new CT_AxDataSource();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "numLit")
				{
					ct_AxDataSource.numLit = CT_NumData.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numRef")
				{
					ct_AxDataSource.numRef = CT_NumRef.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "strLit")
				{
					ct_AxDataSource.strLit = CT_StrData.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "strRef")
				{
					ct_AxDataSource.strRef = CT_StrRef.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "multiLvlStrRef")
				{
					ct_AxDataSource.multiLvlStrRef = CT_MultiLvlStrRef.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_AxDataSource;
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x000146FC File Offset: 0x000128FC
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
			if (this.strLit != null)
			{
				this.strLit.Write(sw, "strLit");
			}
			if (this.strRef != null)
			{
				this.strRef.Write(sw, "strRef");
			}
			if (this.multiLvlStrRef != null)
			{
				this.multiLvlStrRef.Write(sw, "multiLvlStrRef");
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x000147B3 File Offset: 0x000129B3
		public CT_NumRef AddNewNumRef()
		{
			this.numRefField = new CT_NumRef();
			return this.numRefField;
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x000147C6 File Offset: 0x000129C6
		public CT_NumData AddNewNumLit()
		{
			this.numLit = new CT_NumData();
			return this.numLit;
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x000147D9 File Offset: 0x000129D9
		// (set) Token: 0x06000898 RID: 2200 RVA: 0x000147E1 File Offset: 0x000129E1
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

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x000147EA File Offset: 0x000129EA
		// (set) Token: 0x0600089A RID: 2202 RVA: 0x000147F2 File Offset: 0x000129F2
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

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x000147FB File Offset: 0x000129FB
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x00014803 File Offset: 0x00012A03
		public CT_StrData strLit
		{
			get
			{
				return this.strLitField;
			}
			set
			{
				this.strLitField = value;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x0001480C File Offset: 0x00012A0C
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x00014814 File Offset: 0x00012A14
		public CT_StrRef strRef
		{
			get
			{
				return this.strRefField;
			}
			set
			{
				this.strRefField = value;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x0001481D File Offset: 0x00012A1D
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x00014825 File Offset: 0x00012A25
		public CT_MultiLvlStrRef multiLvlStrRef
		{
			get
			{
				return this.multiLvlStrRefField;
			}
			set
			{
				this.multiLvlStrRefField = value;
			}
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0001482E File Offset: 0x00012A2E
		public CT_StrRef AddNewStrRef()
		{
			this.strRef = new CT_StrRef();
			return this.strRef;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00014841 File Offset: 0x00012A41
		public CT_StrData AddNewStrLit()
		{
			this.strLit = new CT_StrData();
			return this.strLit;
		}

		// Token: 0x040004BE RID: 1214
		private CT_MultiLvlStrRef multiLvlStrRefField;

		// Token: 0x040004BF RID: 1215
		private CT_NumData numLitField;

		// Token: 0x040004C0 RID: 1216
		private CT_NumRef numRefField;

		// Token: 0x040004C1 RID: 1217
		private CT_StrData strLitField;

		// Token: 0x040004C2 RID: 1218
		private CT_StrRef strRefField;
	}
}
