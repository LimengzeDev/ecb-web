using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005AA RID: 1450
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public class CT_Formulas
	{
		// Token: 0x17001551 RID: 5457
		// (get) Token: 0x06003976 RID: 14710 RVA: 0x0008AD20 File Offset: 0x00088F20
		// (set) Token: 0x06003977 RID: 14711 RVA: 0x0008AD28 File Offset: 0x00088F28
		[XmlElement("f", Form = XmlSchemaForm.Qualified, Namespace = "urn:schemas-microsoft-com:vml")]
		public List<CT_F> f
		{
			get
			{
				return this.fField;
			}
			set
			{
				this.fField = value;
			}
		}

		// Token: 0x17001552 RID: 5458
		// (get) Token: 0x06003978 RID: 14712 RVA: 0x0008AD31 File Offset: 0x00088F31
		[XmlIgnore]
		public bool fSpecified
		{
			get
			{
				return null != this.fField;
			}
		}

		// Token: 0x06003979 RID: 14713 RVA: 0x0008AD3F File Offset: 0x00088F3F
		public CT_F AddNewF()
		{
			if (this.fField == null)
			{
				this.fField = new List<CT_F>();
			}
			this.fField.Add(new CT_F());
			return this.fField[this.fField.Count - 1];
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x0008AD7C File Offset: 0x00088F7C
		public static CT_Formulas Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Formulas ct_Formulas = new CT_Formulas();
			ct_Formulas.f = new List<CT_F>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "f")
				{
					ct_Formulas.f.Add(CT_F.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Formulas;
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x0008AE0C File Offset: 0x0008900C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			sw.Write(">");
			if (this.f != null)
			{
				foreach (CT_F ct_F in this.f)
				{
					ct_F.Write(sw, "f");
				}
			}
			sw.Write(string.Format("</v:{0}>", nodeName));
		}

		// Token: 0x0400242E RID: 9262
		private List<CT_F> fField;
	}
}
