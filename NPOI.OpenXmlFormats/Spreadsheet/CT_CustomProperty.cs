using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000512 RID: 1298
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CustomProperty
	{
		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x0600338E RID: 13198 RVA: 0x00081AB8 File Offset: 0x0007FCB8
		// (set) Token: 0x0600338F RID: 13199 RVA: 0x00081AC0 File Offset: 0x0007FCC0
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

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x06003390 RID: 13200 RVA: 0x00081AC9 File Offset: 0x0007FCC9
		// (set) Token: 0x06003391 RID: 13201 RVA: 0x00081AD1 File Offset: 0x0007FCD1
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

		// Token: 0x06003392 RID: 13202 RVA: 0x00081ADC File Offset: 0x0007FCDC
		public static CT_CustomProperty Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_CustomProperty
			{
				name = XmlHelper.ReadString(node.Attributes["name"]),
				id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"])
			};
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x00081B30 File Offset: 0x0007FD30
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002102 RID: 8450
		private string nameField;

		// Token: 0x04002103 RID: 8451
		private string idField;
	}
}
