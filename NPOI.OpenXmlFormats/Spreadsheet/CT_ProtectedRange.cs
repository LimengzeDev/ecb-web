using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004F0 RID: 1264
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ProtectedRange
	{
		// Token: 0x060031D9 RID: 12761 RVA: 0x0007D760 File Offset: 0x0007B960
		public static CT_ProtectedRange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_ProtectedRange
			{
				password = XmlHelper.ReadBytes(node.Attributes["password"]),
				name = XmlHelper.ReadString(node.Attributes["name"]),
				securityDescriptor = XmlHelper.ReadString(node.Attributes["securityDescriptor"]),
				sqref = XmlHelper.ReadString(node.Attributes["sqref"])
			};
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x0007D7E8 File Offset: 0x0007B9E8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "password", this.password);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "securityDescriptor", this.securityDescriptor);
			if (this.sqref != null)
			{
				XmlHelper.WriteAttribute(sw, "sqref", XmlHelper.EncodeXml(this.sqref));
			}
			sw.Write("/>");
		}

		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x060031DC RID: 12764 RVA: 0x0007D86A File Offset: 0x0007BA6A
		// (set) Token: 0x060031DD RID: 12765 RVA: 0x0007D872 File Offset: 0x0007BA72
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

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x060031DE RID: 12766 RVA: 0x0007D87B File Offset: 0x0007BA7B
		// (set) Token: 0x060031DF RID: 12767 RVA: 0x0007D883 File Offset: 0x0007BA83
		public string sqref
		{
			get
			{
				return this.sqrefField;
			}
			set
			{
				this.sqrefField = value;
			}
		}

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x060031E0 RID: 12768 RVA: 0x0007D88C File Offset: 0x0007BA8C
		// (set) Token: 0x060031E1 RID: 12769 RVA: 0x0007D894 File Offset: 0x0007BA94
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

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x060031E2 RID: 12770 RVA: 0x0007D89D File Offset: 0x0007BA9D
		// (set) Token: 0x060031E3 RID: 12771 RVA: 0x0007D8A5 File Offset: 0x0007BAA5
		public string securityDescriptor
		{
			get
			{
				return this.securityDescriptorField;
			}
			set
			{
				this.securityDescriptorField = value;
			}
		}

		// Token: 0x04001FEB RID: 8171
		private byte[] passwordField;

		// Token: 0x04001FEC RID: 8172
		private string sqrefField;

		// Token: 0x04001FED RID: 8173
		private string nameField;

		// Token: 0x04001FEE RID: 8174
		private string securityDescriptorField;
	}
}
