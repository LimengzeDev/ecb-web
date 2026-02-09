using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002BE RID: 702
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Attr
	{
		// Token: 0x06001F2E RID: 7982 RVA: 0x0004B590 File Offset: 0x00049790
		public static CT_Attr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Attr
			{
				uri = XmlHelper.ReadString(node.Attributes["w:uri"]),
				name = XmlHelper.ReadString(node.Attributes["w:name"]),
				val = XmlHelper.ReadString(node.Attributes["w:val"])
			};
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x0004B5FC File Offset: 0x000497FC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:uri", this.uri);
			XmlHelper.WriteAttribute(sw, "w:name", this.name);
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06001F30 RID: 7984 RVA: 0x0004B669 File Offset: 0x00049869
		// (set) Token: 0x06001F31 RID: 7985 RVA: 0x0004B671 File Offset: 0x00049871
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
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

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06001F32 RID: 7986 RVA: 0x0004B67A File Offset: 0x0004987A
		// (set) Token: 0x06001F33 RID: 7987 RVA: 0x0004B682 File Offset: 0x00049882
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06001F34 RID: 7988 RVA: 0x0004B68B File Offset: 0x0004988B
		// (set) Token: 0x06001F35 RID: 7989 RVA: 0x0004B693 File Offset: 0x00049893
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x04000FD6 RID: 4054
		private string uriField;

		// Token: 0x04000FD7 RID: 4055
		private string nameField;

		// Token: 0x04000FD8 RID: 4056
		private string valField;
	}
}
