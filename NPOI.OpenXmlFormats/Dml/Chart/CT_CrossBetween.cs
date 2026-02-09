using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000C2 RID: 194
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_CrossBetween
	{
		// Token: 0x06000740 RID: 1856 RVA: 0x00010DE8 File Offset: 0x0000EFE8
		public static CT_CrossBetween Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CrossBetween ct_CrossBetween = new CT_CrossBetween();
			if (node.Attributes["val"] != null)
			{
				ct_CrossBetween.val = (ST_CrossBetween)Enum.Parse(typeof(ST_CrossBetween), node.Attributes["val"].Value);
			}
			return ct_CrossBetween;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00010E44 File Offset: 0x0000F044
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00010E99 File Offset: 0x0000F099
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x00010EA1 File Offset: 0x0000F0A1
		[XmlAttribute]
		public ST_CrossBetween val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x04000414 RID: 1044
		private ST_CrossBetween valField;
	}
}
