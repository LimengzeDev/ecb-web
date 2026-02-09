using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000351 RID: 849
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_AltChunk
	{
		// Token: 0x060022FF RID: 8959 RVA: 0x0005A320 File Offset: 0x00058520
		public static CT_AltChunk Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_AltChunk ct_AltChunk = new CT_AltChunk();
			ct_AltChunk.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "altChunkPr")
				{
					ct_AltChunk.altChunkPr = CT_AltChunkPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_AltChunk;
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x0005A3B8 File Offset: 0x000585B8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			if (this.altChunkPr != null)
			{
				this.altChunkPr.Write(sw, "altChunkPr");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06002301 RID: 8961 RVA: 0x0005A41C File Offset: 0x0005861C
		// (set) Token: 0x06002302 RID: 8962 RVA: 0x0005A424 File Offset: 0x00058624
		[XmlElement(Order = 0)]
		public CT_AltChunkPr altChunkPr
		{
			get
			{
				return this.altChunkPrField;
			}
			set
			{
				this.altChunkPrField = value;
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06002303 RID: 8963 RVA: 0x0005A42D File Offset: 0x0005862D
		// (set) Token: 0x06002304 RID: 8964 RVA: 0x0005A435 File Offset: 0x00058635
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x040013C3 RID: 5059
		private CT_AltChunkPr altChunkPrField;

		// Token: 0x040013C4 RID: 5060
		private string idField;
	}
}
