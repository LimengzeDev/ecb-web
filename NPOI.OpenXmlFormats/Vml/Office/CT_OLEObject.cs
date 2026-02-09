using System;
using System.ComponentModel;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005E9 RID: 1513
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public class CT_OLEObject
	{
		// Token: 0x1700172E RID: 5934
		// (get) Token: 0x06003D75 RID: 15733 RVA: 0x000905E8 File Offset: 0x0008E7E8
		// (set) Token: 0x06003D76 RID: 15734 RVA: 0x000905F0 File Offset: 0x0008E7F0
		public ST_OLELinkType LinkType
		{
			get
			{
				return this.linkTypeField;
			}
			set
			{
				this.linkTypeField = value;
			}
		}

		// Token: 0x1700172F RID: 5935
		// (get) Token: 0x06003D77 RID: 15735 RVA: 0x000905F9 File Offset: 0x0008E7F9
		// (set) Token: 0x06003D78 RID: 15736 RVA: 0x00090601 File Offset: 0x0008E801
		[XmlIgnore]
		public bool LinkTypeSpecified
		{
			get
			{
				return this.linkTypeFieldSpecified;
			}
			set
			{
				this.linkTypeFieldSpecified = value;
			}
		}

		// Token: 0x17001730 RID: 5936
		// (get) Token: 0x06003D79 RID: 15737 RVA: 0x0009060A File Offset: 0x0008E80A
		// (set) Token: 0x06003D7A RID: 15738 RVA: 0x00090612 File Offset: 0x0008E812
		public ST_TrueFalseBlank LockedField
		{
			get
			{
				return this.lockedFieldField;
			}
			set
			{
				this.lockedFieldField = value;
			}
		}

		// Token: 0x17001731 RID: 5937
		// (get) Token: 0x06003D7B RID: 15739 RVA: 0x0009061B File Offset: 0x0008E81B
		// (set) Token: 0x06003D7C RID: 15740 RVA: 0x00090623 File Offset: 0x0008E823
		[XmlIgnore]
		public bool LockedFieldSpecified
		{
			get
			{
				return this.lockedFieldFieldSpecified;
			}
			set
			{
				this.lockedFieldFieldSpecified = value;
			}
		}

		// Token: 0x17001732 RID: 5938
		// (get) Token: 0x06003D7D RID: 15741 RVA: 0x0009062C File Offset: 0x0008E82C
		// (set) Token: 0x06003D7E RID: 15742 RVA: 0x00090634 File Offset: 0x0008E834
		public string FieldCodes
		{
			get
			{
				return this.fieldCodesField;
			}
			set
			{
				this.fieldCodesField = value;
			}
		}

		// Token: 0x17001733 RID: 5939
		// (get) Token: 0x06003D7F RID: 15743 RVA: 0x0009063D File Offset: 0x0008E83D
		// (set) Token: 0x06003D80 RID: 15744 RVA: 0x00090645 File Offset: 0x0008E845
		[XmlAttribute]
		public ST_OLEType Type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x17001734 RID: 5940
		// (get) Token: 0x06003D81 RID: 15745 RVA: 0x0009064E File Offset: 0x0008E84E
		// (set) Token: 0x06003D82 RID: 15746 RVA: 0x00090656 File Offset: 0x0008E856
		[XmlIgnore]
		public bool TypeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x17001735 RID: 5941
		// (get) Token: 0x06003D83 RID: 15747 RVA: 0x0009065F File Offset: 0x0008E85F
		// (set) Token: 0x06003D84 RID: 15748 RVA: 0x00090667 File Offset: 0x0008E867
		[XmlAttribute]
		public string ProgID
		{
			get
			{
				return this.progIDField;
			}
			set
			{
				this.progIDField = value;
			}
		}

		// Token: 0x17001736 RID: 5942
		// (get) Token: 0x06003D85 RID: 15749 RVA: 0x00090670 File Offset: 0x0008E870
		// (set) Token: 0x06003D86 RID: 15750 RVA: 0x00090678 File Offset: 0x0008E878
		[XmlAttribute]
		public string ShapeID
		{
			get
			{
				return this.shapeIDField;
			}
			set
			{
				this.shapeIDField = value;
			}
		}

		// Token: 0x17001737 RID: 5943
		// (get) Token: 0x06003D87 RID: 15751 RVA: 0x00090681 File Offset: 0x0008E881
		// (set) Token: 0x06003D88 RID: 15752 RVA: 0x00090689 File Offset: 0x0008E889
		[XmlAttribute]
		public ST_OLEDrawAspect DrawAspect
		{
			get
			{
				return this.drawAspectField;
			}
			set
			{
				this.drawAspectField = value;
			}
		}

		// Token: 0x17001738 RID: 5944
		// (get) Token: 0x06003D89 RID: 15753 RVA: 0x00090692 File Offset: 0x0008E892
		// (set) Token: 0x06003D8A RID: 15754 RVA: 0x0009069A File Offset: 0x0008E89A
		[XmlIgnore]
		public bool DrawAspectSpecified
		{
			get
			{
				return this.drawAspectFieldSpecified;
			}
			set
			{
				this.drawAspectFieldSpecified = value;
			}
		}

		// Token: 0x17001739 RID: 5945
		// (get) Token: 0x06003D8B RID: 15755 RVA: 0x000906A3 File Offset: 0x0008E8A3
		// (set) Token: 0x06003D8C RID: 15756 RVA: 0x000906AB File Offset: 0x0008E8AB
		[XmlAttribute]
		public string ObjectID
		{
			get
			{
				return this.objectIDField;
			}
			set
			{
				this.objectIDField = value;
			}
		}

		// Token: 0x1700173A RID: 5946
		// (get) Token: 0x06003D8D RID: 15757 RVA: 0x000906B4 File Offset: 0x0008E8B4
		// (set) Token: 0x06003D8E RID: 15758 RVA: 0x000906BC File Offset: 0x0008E8BC
		[XmlAttribute]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x1700173B RID: 5947
		// (get) Token: 0x06003D8F RID: 15759 RVA: 0x000906C5 File Offset: 0x0008E8C5
		// (set) Token: 0x06003D90 RID: 15760 RVA: 0x000906CD File Offset: 0x0008E8CD
		[XmlAttribute]
		public ST_OLEUpdateMode UpdateMode
		{
			get
			{
				return this.updateModeField;
			}
			set
			{
				this.updateModeField = value;
			}
		}

		// Token: 0x1700173C RID: 5948
		// (get) Token: 0x06003D91 RID: 15761 RVA: 0x000906D6 File Offset: 0x0008E8D6
		// (set) Token: 0x06003D92 RID: 15762 RVA: 0x000906DE File Offset: 0x0008E8DE
		[XmlIgnore]
		public bool UpdateModeSpecified
		{
			get
			{
				return this.updateModeFieldSpecified;
			}
			set
			{
				this.updateModeFieldSpecified = value;
			}
		}

		// Token: 0x040026BE RID: 9918
		private ST_OLELinkType linkTypeField;

		// Token: 0x040026BF RID: 9919
		private bool linkTypeFieldSpecified;

		// Token: 0x040026C0 RID: 9920
		private ST_TrueFalseBlank lockedFieldField;

		// Token: 0x040026C1 RID: 9921
		private bool lockedFieldFieldSpecified;

		// Token: 0x040026C2 RID: 9922
		private string fieldCodesField;

		// Token: 0x040026C3 RID: 9923
		private ST_OLEType typeField;

		// Token: 0x040026C4 RID: 9924
		private bool typeFieldSpecified;

		// Token: 0x040026C5 RID: 9925
		private string progIDField;

		// Token: 0x040026C6 RID: 9926
		private string shapeIDField;

		// Token: 0x040026C7 RID: 9927
		private ST_OLEDrawAspect drawAspectField;

		// Token: 0x040026C8 RID: 9928
		private bool drawAspectFieldSpecified;

		// Token: 0x040026C9 RID: 9929
		private string objectIDField;

		// Token: 0x040026CA RID: 9930
		private string idField;

		// Token: 0x040026CB RID: 9931
		private ST_OLEUpdateMode updateModeField;

		// Token: 0x040026CC RID: 9932
		private bool updateModeFieldSpecified;
	}
}
