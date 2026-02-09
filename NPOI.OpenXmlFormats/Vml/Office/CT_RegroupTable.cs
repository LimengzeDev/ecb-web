using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005DF RID: 1503
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public class CT_RegroupTable
	{
		// Token: 0x06003D0F RID: 15631 RVA: 0x0008FB10 File Offset: 0x0008DD10
		public static CT_RegroupTable Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RegroupTable ct_RegroupTable = new CT_RegroupTable();
			if (node.Attributes["v:ext"] != null)
			{
				ct_RegroupTable.ext = (ST_Ext)Enum.Parse(typeof(ST_Ext), node.Attributes["v:ext"].Value);
			}
			ct_RegroupTable.entry = new List<CT_Entry>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "entry")
				{
					ct_RegroupTable.entry.Add(CT_Entry.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_RegroupTable;
		}

		// Token: 0x06003D10 RID: 15632 RVA: 0x0008FBE0 File Offset: 0x0008DDE0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<o:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "v:ext", this.ext.ToString());
			sw.Write(">");
			if (this.entry != null)
			{
				foreach (CT_Entry ct_Entry in this.entry)
				{
					ct_Entry.Write(sw, "entry");
				}
			}
			sw.Write(string.Format("</o:{0}>", nodeName));
		}

		// Token: 0x170016FD RID: 5885
		// (get) Token: 0x06003D11 RID: 15633 RVA: 0x0008FC88 File Offset: 0x0008DE88
		// (set) Token: 0x06003D12 RID: 15634 RVA: 0x0008FC90 File Offset: 0x0008DE90
		[XmlElement("entry")]
		public List<CT_Entry> entry
		{
			get
			{
				return this.entryField;
			}
			set
			{
				this.entryField = value;
			}
		}

		// Token: 0x170016FE RID: 5886
		// (get) Token: 0x06003D13 RID: 15635 RVA: 0x0008FC99 File Offset: 0x0008DE99
		// (set) Token: 0x06003D14 RID: 15636 RVA: 0x0008FCA1 File Offset: 0x0008DEA1
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "urn:schemas-microsoft-com:vml")]
		public ST_Ext ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x170016FF RID: 5887
		// (get) Token: 0x06003D15 RID: 15637 RVA: 0x0008FCAA File Offset: 0x0008DEAA
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x0400268D RID: 9869
		private List<CT_Entry> entryField;

		// Token: 0x0400268E RID: 9870
		private ST_Ext extField;
	}
}
