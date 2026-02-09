using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200029C RID: 668
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_OnOff
	{
		// Token: 0x06001E6F RID: 7791 RVA: 0x00048778 File Offset: 0x00046978
		public static CT_OnOff Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OnOff ct_OnOff = new CT_OnOff();
			if (node.Attributes["w:val"] != null)
			{
				ct_OnOff.valField = XmlHelper.ReadBool(node.Attributes["w:val"]);
			}
			else
			{
				ct_OnOff.valField = true;
			}
			return ct_OnOff;
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x000487C7 File Offset: 0x000469C7
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			if (!this.valField)
			{
				XmlHelper.WriteAttribute(sw, "w:val", this.valField, true);
			}
			sw.Write("/>");
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06001E71 RID: 7793 RVA: 0x000487FF File Offset: 0x000469FF
		// (set) Token: 0x06001E72 RID: 7794 RVA: 0x00048807 File Offset: 0x00046A07
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public bool val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
				this.valFieldSpecified = true;
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06001E73 RID: 7795 RVA: 0x00048817 File Offset: 0x00046A17
		// (set) Token: 0x06001E74 RID: 7796 RVA: 0x0004881F File Offset: 0x00046A1F
		[XmlIgnore]
		public bool valSpecified
		{
			get
			{
				return this.valFieldSpecified;
			}
			set
			{
				this.valFieldSpecified = value;
			}
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x00048828 File Offset: 0x00046A28
		public void UnSetVal()
		{
			this.val = false;
			this.valFieldSpecified = false;
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x00048838 File Offset: 0x00046A38
		public bool IsSetVal()
		{
			return this.valFieldSpecified;
		}

		// Token: 0x04000F85 RID: 3973
		private bool valField;

		// Token: 0x04000F86 RID: 3974
		private bool valFieldSpecified;
	}
}
