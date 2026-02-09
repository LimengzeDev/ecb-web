using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005B9 RID: 1465
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[Serializable]
	public class CT_Textbox
	{
		// Token: 0x170015C6 RID: 5574
		// (get) Token: 0x06003A77 RID: 14967 RVA: 0x0008CC89 File Offset: 0x0008AE89
		// (set) Token: 0x06003A78 RID: 14968 RVA: 0x0008CC91 File Offset: 0x0008AE91
		public string ItemXml
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x170015C7 RID: 5575
		// (get) Token: 0x06003A79 RID: 14969 RVA: 0x0008CC9A File Offset: 0x0008AE9A
		// (set) Token: 0x06003A7A RID: 14970 RVA: 0x0008CCA2 File Offset: 0x0008AEA2
		[XmlAttribute]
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

		// Token: 0x170015C8 RID: 5576
		// (get) Token: 0x06003A7B RID: 14971 RVA: 0x0008CCAB File Offset: 0x0008AEAB
		// (set) Token: 0x06003A7C RID: 14972 RVA: 0x0008CCB3 File Offset: 0x0008AEB3
		[XmlAttribute]
		public string style
		{
			get
			{
				return this.styleField;
			}
			set
			{
				this.styleField = value;
			}
		}

		// Token: 0x170015C9 RID: 5577
		// (get) Token: 0x06003A7D RID: 14973 RVA: 0x0008CCBC File Offset: 0x0008AEBC
		// (set) Token: 0x06003A7E RID: 14974 RVA: 0x0008CCC4 File Offset: 0x0008AEC4
		[XmlAttribute]
		public string inset
		{
			get
			{
				return this.insetField;
			}
			set
			{
				this.insetField = value;
			}
		}

		// Token: 0x06003A7F RID: 14975 RVA: 0x0008CCD0 File Offset: 0x0008AED0
		public static CT_Textbox Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Textbox
			{
				id = XmlHelper.ReadString(node.Attributes["id"]),
				style = XmlHelper.ReadString(node.Attributes["style"]),
				inset = XmlHelper.ReadString(node.Attributes["inset"]),
				ItemXml = node.InnerXml
			};
		}

		// Token: 0x06003A80 RID: 14976 RVA: 0x0008CD48 File Offset: 0x0008AF48
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "id", this.id);
			XmlHelper.WriteAttribute(sw, "style", this.style);
			XmlHelper.WriteAttribute(sw, "inset", this.inset);
			sw.Write(">");
			if (this.ItemXml != null)
			{
				sw.Write(this.ItemXml);
			}
			sw.Write(string.Format("</v:{0}>", nodeName));
		}

		// Token: 0x040024C2 RID: 9410
		private string itemField;

		// Token: 0x040024C3 RID: 9411
		private string idField;

		// Token: 0x040024C4 RID: 9412
		private string styleField;

		// Token: 0x040024C5 RID: 9413
		private string insetField;
	}
}
