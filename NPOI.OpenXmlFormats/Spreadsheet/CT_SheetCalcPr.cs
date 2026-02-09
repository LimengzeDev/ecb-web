using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004EE RID: 1262
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SheetCalcPr
	{
		// Token: 0x060031AF RID: 12719 RVA: 0x0007D20C File Offset: 0x0007B40C
		public static CT_SheetCalcPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SheetCalcPr
			{
				fullCalcOnLoad = XmlHelper.ReadBool(node.Attributes["fullCalcOnLoad"])
			};
		}

		// Token: 0x060031B0 RID: 12720 RVA: 0x0007D240 File Offset: 0x0007B440
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "fullCalcOnLoad", this.fullCalcOnLoad);
			sw.Write("/>");
		}

		// Token: 0x060031B1 RID: 12721 RVA: 0x0007D26F File Offset: 0x0007B46F
		public CT_SheetCalcPr()
		{
			this.fullCalcOnLoadField = false;
		}

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x060031B2 RID: 12722 RVA: 0x0007D27E File Offset: 0x0007B47E
		// (set) Token: 0x060031B3 RID: 12723 RVA: 0x0007D286 File Offset: 0x0007B486
		[DefaultValue(false)]
		public bool fullCalcOnLoad
		{
			get
			{
				return this.fullCalcOnLoadField;
			}
			set
			{
				this.fullCalcOnLoadField = value;
			}
		}

		// Token: 0x04001FD9 RID: 8153
		private bool fullCalcOnLoadField;
	}
}
