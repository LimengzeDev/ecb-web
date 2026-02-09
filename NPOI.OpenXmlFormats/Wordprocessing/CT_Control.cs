using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200038B RID: 907
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Control
	{
		// Token: 0x06002478 RID: 9336 RVA: 0x00060710 File Offset: 0x0005E910
		public static CT_Control Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Control
			{
				name = XmlHelper.ReadString(node.Attributes["w:name"]),
				shapeid = XmlHelper.ReadString(node.Attributes["w:shapeid"]),
				id = XmlHelper.ReadString(node.Attributes["r:id"])
			};
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x0006077C File Offset: 0x0005E97C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:name", this.name);
			XmlHelper.WriteAttribute(sw, "w:shapeid", this.shapeid);
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x0600247A RID: 9338 RVA: 0x000607E9 File Offset: 0x0005E9E9
		// (set) Token: 0x0600247B RID: 9339 RVA: 0x000607F1 File Offset: 0x0005E9F1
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

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x0600247C RID: 9340 RVA: 0x000607FA File Offset: 0x0005E9FA
		// (set) Token: 0x0600247D RID: 9341 RVA: 0x00060802 File Offset: 0x0005EA02
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string shapeid
		{
			get
			{
				return this.shapeidField;
			}
			set
			{
				this.shapeidField = value;
			}
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x0600247E RID: 9342 RVA: 0x0006080B File Offset: 0x0005EA0B
		// (set) Token: 0x0600247F RID: 9343 RVA: 0x00060813 File Offset: 0x0005EA13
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

		// Token: 0x04001530 RID: 5424
		private string nameField;

		// Token: 0x04001531 RID: 5425
		private string shapeidField;

		// Token: 0x04001532 RID: 5426
		private string idField;
	}
}
