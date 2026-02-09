using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001B6 RID: 438
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_Text1
	{
		// Token: 0x0600104D RID: 4173 RVA: 0x00023AEC File Offset: 0x00021CEC
		public static CT_Text1 Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Text1
			{
				space = XmlHelper.ReadString(node.Attributes["m:space"]),
				Value = XmlHelper.ReadString(node.Attributes["m:Value"]),
				textField = node.InnerText
			};
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x00023B48 File Offset: 0x00021D48
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:space", this.space);
			XmlHelper.WriteAttribute(sw, "m:Value", this.Value);
			sw.Write(">");
			if (this.textField != null)
			{
				sw.Write(XmlHelper.EncodeXml(this.textField));
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x00023BBD File Offset: 0x00021DBD
		// (set) Token: 0x06001050 RID: 4176 RVA: 0x00023BC5 File Offset: 0x00021DC5
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
		public string space
		{
			get
			{
				return this.spaceField;
			}
			set
			{
				this.spaceField = value;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x00023BCE File Offset: 0x00021DCE
		// (set) Token: 0x06001052 RID: 4178 RVA: 0x00023BD6 File Offset: 0x00021DD6
		[XmlText]
		public string Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x04000912 RID: 2322
		private string spaceField;

		// Token: 0x04000913 RID: 2323
		private string valueField;

		// Token: 0x04000914 RID: 2324
		private string textField;
	}
}
