using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000586 RID: 1414
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ExternalDefinedNames
	{
		// Token: 0x0600380F RID: 14351 RVA: 0x00087EAC File Offset: 0x000860AC
		public CT_ExternalDefinedNames()
		{
			this.definedNameField = new List<CT_ExternalDefinedName>();
		}

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x06003810 RID: 14352 RVA: 0x00087EBF File Offset: 0x000860BF
		// (set) Token: 0x06003811 RID: 14353 RVA: 0x00087ECC File Offset: 0x000860CC
		[XmlElement("definedName")]
		public CT_ExternalDefinedName[] definedName
		{
			get
			{
				return this.definedNameField.ToArray();
			}
			set
			{
				this.definedNameField.Clear();
				this.definedNameField.AddRange(value);
			}
		}

		// Token: 0x06003812 RID: 14354 RVA: 0x00087EE8 File Offset: 0x000860E8
		internal static CT_ExternalDefinedNames Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_ExternalDefinedNames ct_ExternalDefinedNames = new CT_ExternalDefinedNames();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode node2 = (XmlNode)obj;
				ct_ExternalDefinedNames.definedNameField.Add(CT_ExternalDefinedName.Parse(node2, namespaceManager));
			}
			return ct_ExternalDefinedNames;
		}

		// Token: 0x06003813 RID: 14355 RVA: 0x00087F54 File Offset: 0x00086154
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			foreach (CT_ExternalDefinedName ct_ExternalDefinedName in this.definedNameField)
			{
				ct_ExternalDefinedName.Write(sw, "definedName");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002372 RID: 9074
		private List<CT_ExternalDefinedName> definedNameField;
	}
}
