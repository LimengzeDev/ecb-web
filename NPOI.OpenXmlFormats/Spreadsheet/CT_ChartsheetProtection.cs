using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000526 RID: 1318
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ChartsheetProtection
	{
		// Token: 0x06003452 RID: 13394 RVA: 0x0008397D File Offset: 0x00081B7D
		public CT_ChartsheetProtection()
		{
			this.contentField = false;
			this.objectsField = false;
		}

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x06003453 RID: 13395 RVA: 0x00083993 File Offset: 0x00081B93
		// (set) Token: 0x06003454 RID: 13396 RVA: 0x0008399B File Offset: 0x00081B9B
		public byte[] password
		{
			get
			{
				return this.passwordField;
			}
			set
			{
				this.passwordField = value;
			}
		}

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x06003455 RID: 13397 RVA: 0x000839A4 File Offset: 0x00081BA4
		// (set) Token: 0x06003456 RID: 13398 RVA: 0x000839AC File Offset: 0x00081BAC
		[DefaultValue(false)]
		public bool content
		{
			get
			{
				return this.contentField;
			}
			set
			{
				this.contentField = value;
			}
		}

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x06003457 RID: 13399 RVA: 0x000839B5 File Offset: 0x00081BB5
		// (set) Token: 0x06003458 RID: 13400 RVA: 0x000839BD File Offset: 0x00081BBD
		[DefaultValue(false)]
		public bool objects
		{
			get
			{
				return this.objectsField;
			}
			set
			{
				this.objectsField = value;
			}
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x000839C8 File Offset: 0x00081BC8
		public static CT_ChartsheetProtection Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ChartsheetProtection ct_ChartsheetProtection = new CT_ChartsheetProtection();
			if (node.Attributes["password"] != null)
			{
				ct_ChartsheetProtection.password = XmlHelper.ReadBytes(node.Attributes["password"]);
			}
			if (node.Attributes["content"] != null)
			{
				ct_ChartsheetProtection.content = XmlHelper.ReadBool(node.Attributes["content"]);
			}
			if (node.Attributes["objects"] != null)
			{
				ct_ChartsheetProtection.objects = XmlHelper.ReadBool(node.Attributes["objects"]);
			}
			return ct_ChartsheetProtection;
		}

		// Token: 0x0600345A RID: 13402 RVA: 0x00083A68 File Offset: 0x00081C68
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "password", this.password);
			if (this.content)
			{
				XmlHelper.WriteAttribute(sw, "content", this.content);
			}
			if (this.objects)
			{
				XmlHelper.WriteAttribute(sw, "objects", this.objects);
			}
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002159 RID: 8537
		private byte[] passwordField;

		// Token: 0x0400215A RID: 8538
		private bool contentField;

		// Token: 0x0400215B RID: 8539
		private bool objectsField;
	}
}
