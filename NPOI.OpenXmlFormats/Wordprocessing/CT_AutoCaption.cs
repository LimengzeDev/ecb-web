using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200064C RID: 1612
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_AutoCaption
	{
		// Token: 0x0600440E RID: 17422 RVA: 0x000A2258 File Offset: 0x000A0458
		public static CT_AutoCaption Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_AutoCaption
			{
				name = XmlHelper.ReadString(node.Attributes["w:name"]),
				caption = XmlHelper.ReadString(node.Attributes["w:caption"])
			};
		}

		// Token: 0x0600440F RID: 17423 RVA: 0x000A22A8 File Offset: 0x000A04A8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:name", this.name);
			XmlHelper.WriteAttribute(sw, "w:caption", this.caption);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x170019F0 RID: 6640
		// (get) Token: 0x06004410 RID: 17424 RVA: 0x000A2304 File Offset: 0x000A0504
		// (set) Token: 0x06004411 RID: 17425 RVA: 0x000A230C File Offset: 0x000A050C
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

		// Token: 0x170019F1 RID: 6641
		// (get) Token: 0x06004412 RID: 17426 RVA: 0x000A2315 File Offset: 0x000A0515
		// (set) Token: 0x06004413 RID: 17427 RVA: 0x000A231D File Offset: 0x000A051D
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string caption
		{
			get
			{
				return this.captionField;
			}
			set
			{
				this.captionField = value;
			}
		}

		// Token: 0x04002B11 RID: 11025
		private string nameField;

		// Token: 0x04002B12 RID: 11026
		private string captionField;
	}
}
