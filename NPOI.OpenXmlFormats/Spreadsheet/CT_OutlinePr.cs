using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004DB RID: 1243
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_OutlinePr
	{
		// Token: 0x06003076 RID: 12406 RVA: 0x0007A5C0 File Offset: 0x000787C0
		public static CT_OutlinePr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_OutlinePr
			{
				applyStyles = XmlHelper.ReadBool(node.Attributes["applyStyles"]),
				summaryBelow = XmlHelper.ReadBool(node.Attributes["summaryBelow"]),
				summaryRight = XmlHelper.ReadBool(node.Attributes["summaryRight"]),
				showOutlineSymbols = XmlHelper.ReadBool(node.Attributes["showOutlineSymbols"])
			};
		}

		// Token: 0x06003077 RID: 12407 RVA: 0x0007A648 File Offset: 0x00078848
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "applyStyles", this.applyStyles);
			XmlHelper.WriteAttribute(sw, "summaryBelow", this.summaryBelow);
			XmlHelper.WriteAttribute(sw, "summaryRight", this.summaryRight);
			XmlHelper.WriteAttribute(sw, "showOutlineSymbols", this.showOutlineSymbols);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06003078 RID: 12408 RVA: 0x0007A6C6 File Offset: 0x000788C6
		public CT_OutlinePr()
		{
			this.applyStylesField = false;
			this.summaryBelowField = true;
			this.summaryRightField = true;
			this.showOutlineSymbolsField = true;
		}

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x06003079 RID: 12409 RVA: 0x0007A6EA File Offset: 0x000788EA
		// (set) Token: 0x0600307A RID: 12410 RVA: 0x0007A6F2 File Offset: 0x000788F2
		[DefaultValue(false)]
		public bool applyStyles
		{
			get
			{
				return this.applyStylesField;
			}
			set
			{
				this.applyStylesField = value;
			}
		}

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x0600307B RID: 12411 RVA: 0x0007A6FB File Offset: 0x000788FB
		// (set) Token: 0x0600307C RID: 12412 RVA: 0x0007A703 File Offset: 0x00078903
		[DefaultValue(true)]
		public bool summaryBelow
		{
			get
			{
				return this.summaryBelowField;
			}
			set
			{
				this.summaryBelowField = value;
			}
		}

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x0600307D RID: 12413 RVA: 0x0007A70C File Offset: 0x0007890C
		// (set) Token: 0x0600307E RID: 12414 RVA: 0x0007A714 File Offset: 0x00078914
		[DefaultValue(true)]
		public bool summaryRight
		{
			get
			{
				return this.summaryRightField;
			}
			set
			{
				this.summaryRightField = value;
			}
		}

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x0600307F RID: 12415 RVA: 0x0007A71D File Offset: 0x0007891D
		// (set) Token: 0x06003080 RID: 12416 RVA: 0x0007A725 File Offset: 0x00078925
		[DefaultValue(true)]
		public bool showOutlineSymbols
		{
			get
			{
				return this.showOutlineSymbolsField;
			}
			set
			{
				this.showOutlineSymbolsField = value;
			}
		}

		// Token: 0x04001F43 RID: 8003
		private bool applyStylesField;

		// Token: 0x04001F44 RID: 8004
		private bool summaryBelowField;

		// Token: 0x04001F45 RID: 8005
		private bool summaryRightField;

		// Token: 0x04001F46 RID: 8006
		private bool showOutlineSymbolsField;
	}
}
