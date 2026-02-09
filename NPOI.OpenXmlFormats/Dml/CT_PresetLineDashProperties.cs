using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200016A RID: 362
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_PresetLineDashProperties
	{
		// Token: 0x06000E27 RID: 3623 RVA: 0x0001F450 File Offset: 0x0001D650
		public static CT_PresetLineDashProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PresetLineDashProperties ct_PresetLineDashProperties = new CT_PresetLineDashProperties();
			if (node.Attributes["val"] != null)
			{
				ct_PresetLineDashProperties.val = (ST_PresetLineDashVal)Enum.Parse(typeof(ST_PresetLineDashVal), node.Attributes["val"].Value);
			}
			return ct_PresetLineDashProperties;
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0001F4AC File Offset: 0x0001D6AC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0001F501 File Offset: 0x0001D701
		// (set) Token: 0x06000E2A RID: 3626 RVA: 0x0001F509 File Offset: 0x0001D709
		[XmlAttribute]
		public ST_PresetLineDashVal val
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

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x0001F512 File Offset: 0x0001D712
		// (set) Token: 0x06000E2C RID: 3628 RVA: 0x0001F51A File Offset: 0x0001D71A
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

		// Token: 0x04000752 RID: 1874
		private ST_PresetLineDashVal valField;

		// Token: 0x04000753 RID: 1875
		private bool valFieldSpecified;
	}
}
