using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004AC RID: 1196
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Extension
	{
		// Token: 0x06002E9D RID: 11933 RVA: 0x00078468 File Offset: 0x00076668
		public static CT_Extension Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Extension
			{
				uri = XmlHelper.ReadString(node.Attributes["uri"]),
				Any = node.InnerXml
			};
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x000784A8 File Offset: 0x000766A8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "uri", this.uri);
			sw.Write(">");
			if (this.Any != null)
			{
				sw.Write(this.Any);
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x06002E9F RID: 11935 RVA: 0x00078507 File Offset: 0x00076707
		// (set) Token: 0x06002EA0 RID: 11936 RVA: 0x0007850F File Offset: 0x0007670F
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

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x00078518 File Offset: 0x00076718
		// (set) Token: 0x06002EA2 RID: 11938 RVA: 0x00078520 File Offset: 0x00076720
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

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x00078529 File Offset: 0x00076729
		[XmlIgnore]
		public bool uriSpecified
		{
			get
			{
				return null != this.uriField;
			}
		}

		// Token: 0x04001E1E RID: 7710
		private string anyField;

		// Token: 0x04001E1F RID: 7711
		private string uriField;
	}
}
