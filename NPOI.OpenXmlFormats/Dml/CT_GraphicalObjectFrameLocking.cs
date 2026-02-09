using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000411 RID: 1041
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_GraphicalObjectFrameLocking
	{
		// Token: 0x06002856 RID: 10326 RVA: 0x0006CBCE File Offset: 0x0006ADCE
		public CT_GraphicalObjectFrameLocking()
		{
			this.noGrpField = false;
			this.noDrilldownField = false;
			this.noSelectField = false;
			this.noChangeAspectField = false;
			this.noMoveField = false;
			this.noResizeField = false;
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x0006CC00 File Offset: 0x0006AE00
		public static CT_GraphicalObjectFrameLocking Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GraphicalObjectFrameLocking ct_GraphicalObjectFrameLocking = new CT_GraphicalObjectFrameLocking();
			ct_GraphicalObjectFrameLocking.noGrp = XmlHelper.ReadBool(node.Attributes["noGrp"]);
			ct_GraphicalObjectFrameLocking.noDrilldown = XmlHelper.ReadBool(node.Attributes["noDrilldown"]);
			ct_GraphicalObjectFrameLocking.noSelect = XmlHelper.ReadBool(node.Attributes["noSelect"]);
			ct_GraphicalObjectFrameLocking.noChangeAspect = XmlHelper.ReadBool(node.Attributes["noChangeAspect"]);
			ct_GraphicalObjectFrameLocking.noMove = XmlHelper.ReadBool(node.Attributes["noMove"]);
			ct_GraphicalObjectFrameLocking.noResize = XmlHelper.ReadBool(node.Attributes["noResize"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_GraphicalObjectFrameLocking.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GraphicalObjectFrameLocking;
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x0006CD20 File Offset: 0x0006AF20
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "noGrp", this.noGrp, false);
			XmlHelper.WriteAttribute(sw, "noDrilldown", this.noDrilldown, false);
			XmlHelper.WriteAttribute(sw, "noSelect", this.noSelect, false);
			XmlHelper.WriteAttribute(sw, "noChangeAspect", this.noChangeAspect, false);
			XmlHelper.WriteAttribute(sw, "noMove", this.noMove, false);
			XmlHelper.WriteAttribute(sw, "noResize", this.noResize, false);
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06002859 RID: 10329 RVA: 0x0006CDDF File Offset: 0x0006AFDF
		// (set) Token: 0x0600285A RID: 10330 RVA: 0x0006CDE7 File Offset: 0x0006AFE7
		[XmlElement(Order = 0)]
		public CT_OfficeArtExtensionList extLst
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

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x0600285B RID: 10331 RVA: 0x0006CDF0 File Offset: 0x0006AFF0
		// (set) Token: 0x0600285C RID: 10332 RVA: 0x0006CDF8 File Offset: 0x0006AFF8
		[XmlAttribute]
		[DefaultValue(false)]
		public bool noGrp
		{
			get
			{
				return this.noGrpField;
			}
			set
			{
				this.noGrpField = value;
			}
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x0600285D RID: 10333 RVA: 0x0006CE01 File Offset: 0x0006B001
		// (set) Token: 0x0600285E RID: 10334 RVA: 0x0006CE09 File Offset: 0x0006B009
		[XmlAttribute]
		[DefaultValue(false)]
		public bool noDrilldown
		{
			get
			{
				return this.noDrilldownField;
			}
			set
			{
				this.noDrilldownField = value;
			}
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x0600285F RID: 10335 RVA: 0x0006CE12 File Offset: 0x0006B012
		// (set) Token: 0x06002860 RID: 10336 RVA: 0x0006CE1A File Offset: 0x0006B01A
		[DefaultValue(false)]
		[XmlAttribute]
		public bool noSelect
		{
			get
			{
				return this.noSelectField;
			}
			set
			{
				this.noSelectField = value;
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06002861 RID: 10337 RVA: 0x0006CE23 File Offset: 0x0006B023
		// (set) Token: 0x06002862 RID: 10338 RVA: 0x0006CE2B File Offset: 0x0006B02B
		[DefaultValue(false)]
		[XmlAttribute]
		public bool noChangeAspect
		{
			get
			{
				return this.noChangeAspectField;
			}
			set
			{
				this.noChangeAspectField = value;
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06002863 RID: 10339 RVA: 0x0006CE34 File Offset: 0x0006B034
		// (set) Token: 0x06002864 RID: 10340 RVA: 0x0006CE3C File Offset: 0x0006B03C
		[XmlAttribute]
		[DefaultValue(false)]
		public bool noMove
		{
			get
			{
				return this.noMoveField;
			}
			set
			{
				this.noMoveField = value;
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06002865 RID: 10341 RVA: 0x0006CE45 File Offset: 0x0006B045
		// (set) Token: 0x06002866 RID: 10342 RVA: 0x0006CE4D File Offset: 0x0006B04D
		[XmlAttribute]
		[DefaultValue(false)]
		public bool noResize
		{
			get
			{
				return this.noResizeField;
			}
			set
			{
				this.noResizeField = value;
			}
		}

		// Token: 0x04001A7C RID: 6780
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001A7D RID: 6781
		private bool noGrpField;

		// Token: 0x04001A7E RID: 6782
		private bool noDrilldownField;

		// Token: 0x04001A7F RID: 6783
		private bool noSelectField;

		// Token: 0x04001A80 RID: 6784
		private bool noChangeAspectField;

		// Token: 0x04001A81 RID: 6785
		private bool noMoveField;

		// Token: 0x04001A82 RID: 6786
		private bool noResizeField;
	}
}
