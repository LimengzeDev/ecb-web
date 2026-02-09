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
	// Token: 0x020005E1 RID: 1505
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public class CT_Rules
	{
		// Token: 0x17001704 RID: 5892
		// (get) Token: 0x06003D20 RID: 15648 RVA: 0x0008FE00 File Offset: 0x0008E000
		// (set) Token: 0x06003D21 RID: 15649 RVA: 0x0008FE08 File Offset: 0x0008E008
		[XmlElement("r")]
		public List<CT_R> r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x17001705 RID: 5893
		// (get) Token: 0x06003D22 RID: 15650 RVA: 0x0008FE11 File Offset: 0x0008E011
		// (set) Token: 0x06003D23 RID: 15651 RVA: 0x0008FE19 File Offset: 0x0008E019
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

		// Token: 0x17001706 RID: 5894
		// (get) Token: 0x06003D24 RID: 15652 RVA: 0x0008FE22 File Offset: 0x0008E022
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x06003D25 RID: 15653 RVA: 0x0008FE30 File Offset: 0x0008E030
		public static CT_Rules Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Rules ct_Rules = new CT_Rules();
			if (node.Attributes["v:ext"] != null)
			{
				ct_Rules.ext = (ST_Ext)Enum.Parse(typeof(ST_Ext), node.Attributes["v:ext"].Value);
			}
			ct_Rules.r = new List<CT_R>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "r")
				{
					ct_Rules.r.Add(CT_R.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Rules;
		}

		// Token: 0x06003D26 RID: 15654 RVA: 0x0008FF00 File Offset: 0x0008E100
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<o:{0}", nodeName));
			if (this.ext != ST_Ext.NONE)
			{
				XmlHelper.WriteAttribute(sw, "v:ext", this.ext.ToString());
			}
			sw.Write(">");
			if (this.r != null)
			{
				foreach (CT_R ct_R in this.r)
				{
					ct_R.Write(sw, "r");
				}
			}
			sw.Write(string.Format("</o:{0}>", nodeName));
		}

		// Token: 0x04002691 RID: 9873
		private List<CT_R> rField;

		// Token: 0x04002692 RID: 9874
		private ST_Ext extField;
	}
}
