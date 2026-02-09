using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000514 RID: 1300
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_IgnoredErrors
	{
		// Token: 0x0600339B RID: 13211 RVA: 0x00081C2C File Offset: 0x0007FE2C
		public static CT_IgnoredErrors Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_IgnoredErrors ct_IgnoredErrors = new CT_IgnoredErrors();
			ct_IgnoredErrors.ignoredError = new List<CT_IgnoredError>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_IgnoredErrors.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ignoredError")
				{
					ct_IgnoredErrors.ignoredError.Add(CT_IgnoredError.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_IgnoredErrors;
		}

		// Token: 0x0600339C RID: 13212 RVA: 0x00081CDC File Offset: 0x0007FEDC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.ignoredError != null)
			{
				foreach (CT_IgnoredError ct_IgnoredError in this.ignoredError)
				{
					ct_IgnoredError.Write(sw, "ignoredError");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x0600339D RID: 13213 RVA: 0x00081D84 File Offset: 0x0007FF84
		// (set) Token: 0x0600339E RID: 13214 RVA: 0x00081D8C File Offset: 0x0007FF8C
		public List<CT_IgnoredError> ignoredError
		{
			get
			{
				return this.ignoredErrorField;
			}
			set
			{
				this.ignoredErrorField = value;
			}
		}

		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x0600339F RID: 13215 RVA: 0x00081D95 File Offset: 0x0007FF95
		// (set) Token: 0x060033A0 RID: 13216 RVA: 0x00081D9D File Offset: 0x0007FF9D
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x04002105 RID: 8453
		private List<CT_IgnoredError> ignoredErrorField;

		// Token: 0x04002106 RID: 8454
		private CT_ExtensionList extLstField;
	}
}
