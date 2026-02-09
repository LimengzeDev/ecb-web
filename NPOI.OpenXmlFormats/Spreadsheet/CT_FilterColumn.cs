using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000495 RID: 1173
	public class CT_FilterColumn
	{
		// Token: 0x06002E02 RID: 11778 RVA: 0x0007766C File Offset: 0x0007586C
		public CT_FilterColumn()
		{
			this.hiddenButtonField = false;
			this.showButtonField = true;
		}

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x06002E03 RID: 11779 RVA: 0x00077682 File Offset: 0x00075882
		// (set) Token: 0x06002E04 RID: 11780 RVA: 0x0007768A File Offset: 0x0007588A
		[XmlAttribute]
		public uint colId
		{
			get
			{
				return this.colIdField;
			}
			set
			{
				this.colIdField = value;
			}
		}

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06002E05 RID: 11781 RVA: 0x00077693 File Offset: 0x00075893
		// (set) Token: 0x06002E06 RID: 11782 RVA: 0x0007769B File Offset: 0x0007589B
		[XmlAttribute]
		[DefaultValue(false)]
		public bool hiddenButton
		{
			get
			{
				return this.hiddenButtonField;
			}
			set
			{
				this.hiddenButtonField = value;
			}
		}

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06002E07 RID: 11783 RVA: 0x000776A4 File Offset: 0x000758A4
		// (set) Token: 0x06002E08 RID: 11784 RVA: 0x000776AC File Offset: 0x000758AC
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showButton
		{
			get
			{
				return this.showButtonField;
			}
			set
			{
				this.showButtonField = value;
			}
		}

		// Token: 0x06002E09 RID: 11785 RVA: 0x000776B8 File Offset: 0x000758B8
		public static CT_FilterColumn Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_FilterColumn
			{
				colId = XmlHelper.ReadUInt(node.Attributes["colId"]),
				hiddenButton = XmlHelper.ReadBool(node.Attributes["hiddenButton"]),
				showButton = XmlHelper.ReadBool(node.Attributes["showButton"])
			};
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x00077724 File Offset: 0x00075924
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "colId", this.colId);
			XmlHelper.WriteAttribute(sw, "hiddenButton", this.hiddenButton);
			XmlHelper.WriteAttribute(sw, "showButton", this.showButton);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04001D8B RID: 7563
		private uint colIdField;

		// Token: 0x04001D8C RID: 7564
		private bool hiddenButtonField;

		// Token: 0x04001D8D RID: 7565
		private bool showButtonField;
	}
}
