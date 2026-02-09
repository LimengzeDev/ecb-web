using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003B8 RID: 952
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_OfficeArtExtension
	{
		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x060025F6 RID: 9718 RVA: 0x0006654B File Offset: 0x0006474B
		// (set) Token: 0x060025F7 RID: 9719 RVA: 0x00066553 File Offset: 0x00064753
		[XmlText]
		public string Any
		{
			get
			{
				return this.anyField;
			}
			set
			{
				this.anyField = value;
			}
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x060025F8 RID: 9720 RVA: 0x0006655C File Offset: 0x0006475C
		// (set) Token: 0x060025F9 RID: 9721 RVA: 0x00066564 File Offset: 0x00064764
		[XmlAttribute(DataType = "token")]
		public string uri
		{
			get
			{
				return this.uriField;
			}
			set
			{
				this.uriField = value;
			}
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x060025FA RID: 9722 RVA: 0x0006656D File Offset: 0x0006476D
		// (set) Token: 0x060025FB RID: 9723 RVA: 0x00066575 File Offset: 0x00064775
		public bool uriSpecified
		{
			get
			{
				return this.uriSpecifiedField;
			}
			set
			{
				this.uriSpecifiedField = value;
			}
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x00066580 File Offset: 0x00064780
		public static CT_OfficeArtExtension Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_OfficeArtExtension
			{
				uri = XmlHelper.ReadString(node.Attributes["uri"]),
				Any = node.InnerXml.Replace(" xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\"", "")
			};
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x000665D0 File Offset: 0x000647D0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "uri", this.uri);
			sw.Write(">");
			if (!string.IsNullOrEmpty(this.anyField))
			{
				sw.Write(this.anyField);
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x04001775 RID: 6005
		private string anyField;

		// Token: 0x04001776 RID: 6006
		private string uriField;

		// Token: 0x04001777 RID: 6007
		private bool uriSpecifiedField;
	}
}
