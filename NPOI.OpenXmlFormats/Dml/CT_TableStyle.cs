using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000131 RID: 305
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_TableStyle
	{
		// Token: 0x06000BA2 RID: 2978 RVA: 0x0001A038 File Offset: 0x00018238
		public CT_TableStyle()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
			this.nwCellField = new CT_TablePartStyle();
			this.neCellField = new CT_TablePartStyle();
			this.firstRowField = new CT_TablePartStyle();
			this.swCellField = new CT_TablePartStyle();
			this.seCellField = new CT_TablePartStyle();
			this.lastRowField = new CT_TablePartStyle();
			this.firstColField = new CT_TablePartStyle();
			this.lastColField = new CT_TablePartStyle();
			this.band2VField = new CT_TablePartStyle();
			this.band1VField = new CT_TablePartStyle();
			this.band2HField = new CT_TablePartStyle();
			this.band1HField = new CT_TablePartStyle();
			this.wholeTblField = new CT_TablePartStyle();
			this.tblBgField = new CT_TableBackgroundStyle();
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x0001A0F0 File Offset: 0x000182F0
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x0001A0F8 File Offset: 0x000182F8
		[XmlElement(Order = 0)]
		public CT_TableBackgroundStyle tblBg
		{
			get
			{
				return this.tblBgField;
			}
			set
			{
				this.tblBgField = value;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x0001A101 File Offset: 0x00018301
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x0001A109 File Offset: 0x00018309
		[XmlElement(Order = 1)]
		public CT_TablePartStyle wholeTbl
		{
			get
			{
				return this.wholeTblField;
			}
			set
			{
				this.wholeTblField = value;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x0001A112 File Offset: 0x00018312
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x0001A11A File Offset: 0x0001831A
		[XmlElement(Order = 2)]
		public CT_TablePartStyle band1H
		{
			get
			{
				return this.band1HField;
			}
			set
			{
				this.band1HField = value;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x0001A123 File Offset: 0x00018323
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x0001A12B File Offset: 0x0001832B
		[XmlElement(Order = 3)]
		public CT_TablePartStyle band2H
		{
			get
			{
				return this.band2HField;
			}
			set
			{
				this.band2HField = value;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0001A134 File Offset: 0x00018334
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x0001A13C File Offset: 0x0001833C
		[XmlElement(Order = 4)]
		public CT_TablePartStyle band1V
		{
			get
			{
				return this.band1VField;
			}
			set
			{
				this.band1VField = value;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x0001A145 File Offset: 0x00018345
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x0001A14D File Offset: 0x0001834D
		[XmlElement(Order = 5)]
		public CT_TablePartStyle band2V
		{
			get
			{
				return this.band2VField;
			}
			set
			{
				this.band2VField = value;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x0001A156 File Offset: 0x00018356
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x0001A15E File Offset: 0x0001835E
		[XmlElement(Order = 6)]
		public CT_TablePartStyle lastCol
		{
			get
			{
				return this.lastColField;
			}
			set
			{
				this.lastColField = value;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x0001A167 File Offset: 0x00018367
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x0001A16F File Offset: 0x0001836F
		[XmlElement(Order = 7)]
		public CT_TablePartStyle firstCol
		{
			get
			{
				return this.firstColField;
			}
			set
			{
				this.firstColField = value;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x0001A178 File Offset: 0x00018378
		// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x0001A180 File Offset: 0x00018380
		[XmlElement(Order = 8)]
		public CT_TablePartStyle lastRow
		{
			get
			{
				return this.lastRowField;
			}
			set
			{
				this.lastRowField = value;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x0001A189 File Offset: 0x00018389
		// (set) Token: 0x06000BB6 RID: 2998 RVA: 0x0001A191 File Offset: 0x00018391
		[XmlElement(Order = 9)]
		public CT_TablePartStyle seCell
		{
			get
			{
				return this.seCellField;
			}
			set
			{
				this.seCellField = value;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x0001A19A File Offset: 0x0001839A
		// (set) Token: 0x06000BB8 RID: 3000 RVA: 0x0001A1A2 File Offset: 0x000183A2
		[XmlElement(Order = 10)]
		public CT_TablePartStyle swCell
		{
			get
			{
				return this.swCellField;
			}
			set
			{
				this.swCellField = value;
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x0001A1AB File Offset: 0x000183AB
		// (set) Token: 0x06000BBA RID: 3002 RVA: 0x0001A1B3 File Offset: 0x000183B3
		[XmlElement(Order = 11)]
		public CT_TablePartStyle firstRow
		{
			get
			{
				return this.firstRowField;
			}
			set
			{
				this.firstRowField = value;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x0001A1BC File Offset: 0x000183BC
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x0001A1C4 File Offset: 0x000183C4
		[XmlElement(Order = 12)]
		public CT_TablePartStyle neCell
		{
			get
			{
				return this.neCellField;
			}
			set
			{
				this.neCellField = value;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x0001A1CD File Offset: 0x000183CD
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x0001A1D5 File Offset: 0x000183D5
		[XmlElement(Order = 13)]
		public CT_TablePartStyle nwCell
		{
			get
			{
				return this.nwCellField;
			}
			set
			{
				this.nwCellField = value;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x0001A1DE File Offset: 0x000183DE
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x0001A1E6 File Offset: 0x000183E6
		[XmlElement(Order = 14)]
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

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x0001A1EF File Offset: 0x000183EF
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x0001A1F7 File Offset: 0x000183F7
		[XmlAttribute(DataType = "token")]
		public string styleId
		{
			get
			{
				return this.styleIdField;
			}
			set
			{
				this.styleIdField = value;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x0001A200 File Offset: 0x00018400
		// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x0001A208 File Offset: 0x00018408
		[XmlAttribute]
		public string styleName
		{
			get
			{
				return this.styleNameField;
			}
			set
			{
				this.styleNameField = value;
			}
		}

		// Token: 0x040005F7 RID: 1527
		private CT_TableBackgroundStyle tblBgField;

		// Token: 0x040005F8 RID: 1528
		private CT_TablePartStyle wholeTblField;

		// Token: 0x040005F9 RID: 1529
		private CT_TablePartStyle band1HField;

		// Token: 0x040005FA RID: 1530
		private CT_TablePartStyle band2HField;

		// Token: 0x040005FB RID: 1531
		private CT_TablePartStyle band1VField;

		// Token: 0x040005FC RID: 1532
		private CT_TablePartStyle band2VField;

		// Token: 0x040005FD RID: 1533
		private CT_TablePartStyle lastColField;

		// Token: 0x040005FE RID: 1534
		private CT_TablePartStyle firstColField;

		// Token: 0x040005FF RID: 1535
		private CT_TablePartStyle lastRowField;

		// Token: 0x04000600 RID: 1536
		private CT_TablePartStyle seCellField;

		// Token: 0x04000601 RID: 1537
		private CT_TablePartStyle swCellField;

		// Token: 0x04000602 RID: 1538
		private CT_TablePartStyle firstRowField;

		// Token: 0x04000603 RID: 1539
		private CT_TablePartStyle neCellField;

		// Token: 0x04000604 RID: 1540
		private CT_TablePartStyle nwCellField;

		// Token: 0x04000605 RID: 1541
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000606 RID: 1542
		private string styleIdField;

		// Token: 0x04000607 RID: 1543
		private string styleNameField;
	}
}
