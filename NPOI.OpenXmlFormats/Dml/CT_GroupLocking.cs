using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000419 RID: 1049
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_GroupLocking
	{
		// Token: 0x060028C1 RID: 10433 RVA: 0x0006DC6C File Offset: 0x0006BE6C
		public CT_GroupLocking()
		{
			this.noGrpField = false;
			this.noUngrpField = false;
			this.noSelectField = false;
			this.noRotField = false;
			this.noChangeAspectField = false;
			this.noMoveField = false;
			this.noResizeField = false;
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x0006DCA8 File Offset: 0x0006BEA8
		public static CT_GroupLocking Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GroupLocking ct_GroupLocking = new CT_GroupLocking();
			ct_GroupLocking.noGrp = XmlHelper.ReadBool(node.Attributes["noGrp"]);
			ct_GroupLocking.noUngrp = XmlHelper.ReadBool(node.Attributes["noUngrp"]);
			ct_GroupLocking.noSelect = XmlHelper.ReadBool(node.Attributes["noSelect"]);
			ct_GroupLocking.noRot = XmlHelper.ReadBool(node.Attributes["noRot"]);
			ct_GroupLocking.noChangeAspect = XmlHelper.ReadBool(node.Attributes["noChangeAspect"]);
			ct_GroupLocking.noMove = XmlHelper.ReadBool(node.Attributes["noMove"]);
			ct_GroupLocking.noResize = XmlHelper.ReadBool(node.Attributes["noResize"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_GroupLocking.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GroupLocking;
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x0006DDE4 File Offset: 0x0006BFE4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "noGrp", this.noGrp);
			XmlHelper.WriteAttribute(sw, "noUngrp", this.noUngrp);
			XmlHelper.WriteAttribute(sw, "noSelect", this.noSelect);
			XmlHelper.WriteAttribute(sw, "noRot", this.noRot);
			XmlHelper.WriteAttribute(sw, "noChangeAspect", this.noChangeAspect);
			XmlHelper.WriteAttribute(sw, "noMove", this.noMove);
			XmlHelper.WriteAttribute(sw, "noResize", this.noResize);
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x060028C4 RID: 10436 RVA: 0x0006DEAE File Offset: 0x0006C0AE
		// (set) Token: 0x060028C5 RID: 10437 RVA: 0x0006DEB6 File Offset: 0x0006C0B6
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

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x060028C6 RID: 10438 RVA: 0x0006DEBF File Offset: 0x0006C0BF
		// (set) Token: 0x060028C7 RID: 10439 RVA: 0x0006DEC7 File Offset: 0x0006C0C7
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

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x060028C8 RID: 10440 RVA: 0x0006DED0 File Offset: 0x0006C0D0
		// (set) Token: 0x060028C9 RID: 10441 RVA: 0x0006DED8 File Offset: 0x0006C0D8
		[XmlAttribute]
		[DefaultValue(false)]
		public bool noUngrp
		{
			get
			{
				return this.noUngrpField;
			}
			set
			{
				this.noUngrpField = value;
			}
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x060028CA RID: 10442 RVA: 0x0006DEE1 File Offset: 0x0006C0E1
		// (set) Token: 0x060028CB RID: 10443 RVA: 0x0006DEE9 File Offset: 0x0006C0E9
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

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x060028CC RID: 10444 RVA: 0x0006DEF2 File Offset: 0x0006C0F2
		// (set) Token: 0x060028CD RID: 10445 RVA: 0x0006DEFA File Offset: 0x0006C0FA
		[DefaultValue(false)]
		[XmlAttribute]
		public bool noRot
		{
			get
			{
				return this.noRotField;
			}
			set
			{
				this.noRotField = value;
			}
		}

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x060028CE RID: 10446 RVA: 0x0006DF03 File Offset: 0x0006C103
		// (set) Token: 0x060028CF RID: 10447 RVA: 0x0006DF0B File Offset: 0x0006C10B
		[XmlAttribute]
		[DefaultValue(false)]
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

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x060028D0 RID: 10448 RVA: 0x0006DF14 File Offset: 0x0006C114
		// (set) Token: 0x060028D1 RID: 10449 RVA: 0x0006DF1C File Offset: 0x0006C11C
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

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x060028D2 RID: 10450 RVA: 0x0006DF25 File Offset: 0x0006C125
		// (set) Token: 0x060028D3 RID: 10451 RVA: 0x0006DF2D File Offset: 0x0006C12D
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

		// Token: 0x04001AA4 RID: 6820
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001AA5 RID: 6821
		private bool noGrpField;

		// Token: 0x04001AA6 RID: 6822
		private bool noUngrpField;

		// Token: 0x04001AA7 RID: 6823
		private bool noSelectField;

		// Token: 0x04001AA8 RID: 6824
		private bool noRotField;

		// Token: 0x04001AA9 RID: 6825
		private bool noChangeAspectField;

		// Token: 0x04001AAA RID: 6826
		private bool noMoveField;

		// Token: 0x04001AAB RID: 6827
		private bool noResizeField;
	}
}
