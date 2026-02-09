using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200026A RID: 618
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CellProtection
	{
		// Token: 0x06001A83 RID: 6787 RVA: 0x0003F447 File Offset: 0x0003D647
		public bool IsSetHidden()
		{
			return this.hiddenField;
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x0003F44F File Offset: 0x0003D64F
		public bool IsSetLocked()
		{
			return this.lockedField;
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x0003F458 File Offset: 0x0003D658
		public static CT_CellProtection Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_CellProtection
			{
				locked = XmlHelper.ReadBool(node.Attributes["locked"]),
				hidden = XmlHelper.ReadBool(node.Attributes["hidden"])
			};
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x0003F4A8 File Offset: 0x0003D6A8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "locked", this.locked);
			if (this.hidden)
			{
				XmlHelper.WriteAttribute(sw, "hidden", this.hidden);
			}
			sw.Write("/>");
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06001A87 RID: 6791 RVA: 0x0003F4FB File Offset: 0x0003D6FB
		// (set) Token: 0x06001A88 RID: 6792 RVA: 0x0003F503 File Offset: 0x0003D703
		[XmlAttribute]
		public bool locked
		{
			get
			{
				return this.lockedField;
			}
			set
			{
				this.lockedField = value;
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06001A89 RID: 6793 RVA: 0x0003F50C File Offset: 0x0003D70C
		// (set) Token: 0x06001A8A RID: 6794 RVA: 0x0003F514 File Offset: 0x0003D714
		[XmlAttribute]
		public bool hidden
		{
			get
			{
				return this.hiddenField;
			}
			set
			{
				this.hiddenField = value;
			}
		}

		// Token: 0x04000E2F RID: 3631
		private bool lockedField;

		// Token: 0x04000E30 RID: 3632
		private bool hiddenField;
	}
}
