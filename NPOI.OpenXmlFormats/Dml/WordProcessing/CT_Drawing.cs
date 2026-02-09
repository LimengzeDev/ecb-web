using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x0200017F RID: 383
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Drawing
	{
		// Token: 0x06000EBE RID: 3774 RVA: 0x00020AC0 File Offset: 0x0001ECC0
		public static CT_Drawing Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Drawing ct_Drawing = new CT_Drawing();
			ct_Drawing.anchor = new List<CT_Anchor>();
			ct_Drawing.inline = new List<CT_Inline>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "anchor")
				{
					ct_Drawing.anchor.Add(CT_Anchor.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "inline")
				{
					ct_Drawing.inline.Add(CT_Inline.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Drawing;
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x00020B80 File Offset: 0x0001ED80
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.anchor != null)
			{
				foreach (CT_Anchor ct_Anchor in this.anchor)
				{
					ct_Anchor.Write(sw, "anchor");
				}
			}
			if (this.inline != null)
			{
				foreach (CT_Inline ct_Inline in this.inline)
				{
					ct_Inline.Write(sw, "inline");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x00020C5C File Offset: 0x0001EE5C
		// (set) Token: 0x06000EC1 RID: 3777 RVA: 0x00020C64 File Offset: 0x0001EE64
		public List<CT_Anchor> anchor
		{
			get
			{
				return this.anchorField;
			}
			set
			{
				this.anchorField = value;
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x00020C6D File Offset: 0x0001EE6D
		// (set) Token: 0x06000EC3 RID: 3779 RVA: 0x00020C75 File Offset: 0x0001EE75
		public List<CT_Inline> inline
		{
			get
			{
				return this.inlineField;
			}
			set
			{
				this.inlineField = value;
			}
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x00020C80 File Offset: 0x0001EE80
		public CT_Inline AddNewInline()
		{
			CT_Inline ct_Inline = new CT_Inline();
			if (this.inlineField == null)
			{
				this.inlineField = new List<CT_Inline>();
			}
			this.inlineField.Add(ct_Inline);
			return ct_Inline;
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x00020CB3 File Offset: 0x0001EEB3
		public List<CT_Anchor> GetAnchorList()
		{
			return this.anchor;
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x00020CBB File Offset: 0x0001EEBB
		public List<CT_Inline> GetInlineList()
		{
			return this.inline;
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x00020CC4 File Offset: 0x0001EEC4
		public CT_Inline GetInlineArray(int p)
		{
			CT_Inline result;
			lock (this)
			{
				result = this.inline[p];
			}
			return result;
		}

		// Token: 0x04000828 RID: 2088
		private List<CT_Anchor> anchorField;

		// Token: 0x04000829 RID: 2089
		private List<CT_Inline> inlineField;
	}
}
