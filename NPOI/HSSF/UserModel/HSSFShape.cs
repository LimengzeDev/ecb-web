using System;
using System.IO;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000079 RID: 121
	[Serializable]
	public abstract class HSSFShape
	{
		// Token: 0x060002CE RID: 718 RVA: 0x0000B5B0 File Offset: 0x000097B0
		public HSSFShape(EscherContainerRecord spContainer, ObjRecord objRecord)
		{
			this._escherContainer = spContainer;
			this._objRecord = objRecord;
			this._optRecord = (EscherOptRecord)spContainer.GetChildById(-4085);
			this.anchor = HSSFAnchor.CreateAnchorFromEscher(spContainer);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000B614 File Offset: 0x00009814
		public HSSFShape(HSSFShape parent, HSSFAnchor anchor)
		{
			this.parent = parent;
			this.anchor = anchor;
			this._escherContainer = this.CreateSpContainer();
			this._optRecord = (EscherOptRecord)this._escherContainer.GetChildById(-4085);
			this._objRecord = this.CreateObjRecord();
		}

		// Token: 0x060002D0 RID: 720
		protected abstract EscherContainerRecord CreateSpContainer();

		// Token: 0x060002D1 RID: 721
		protected abstract ObjRecord CreateObjRecord();

		// Token: 0x060002D2 RID: 722
		internal abstract void AfterRemove(HSSFPatriarch patriarch);

		// Token: 0x060002D3 RID: 723
		internal abstract void AfterInsert(HSSFPatriarch patriarch);

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000B689 File Offset: 0x00009889
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x0000B6A8 File Offset: 0x000098A8
		public virtual int ShapeId
		{
			get
			{
				return ((EscherSpRecord)this._escherContainer.GetChildById(-4086)).ShapeId;
			}
			set
			{
				EscherSpRecord escherSpRecord = (EscherSpRecord)this._escherContainer.GetChildById(-4086);
				escherSpRecord.ShapeId = value;
				CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)this._objRecord.SubRecords[0];
				commonObjectDataSubRecord.ObjectId = (int)((short)(value % 1024));
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0000B6F7 File Offset: 0x000098F7
		// (set) Token: 0x060002D7 RID: 727 RVA: 0x0000B6FF File Offset: 0x000098FF
		public HSSFShape Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x0000B708 File Offset: 0x00009908
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x0000B710 File Offset: 0x00009910
		public HSSFAnchor Anchor
		{
			get
			{
				return this.anchor;
			}
			set
			{
				int num = -1;
				if (this.parent == null)
				{
					if (value is HSSFChildAnchor)
					{
						throw new ArgumentException("Must use client anchors for shapes directly attached to sheet.");
					}
					EscherClientAnchorRecord escherClientAnchorRecord = (EscherClientAnchorRecord)this._escherContainer.GetChildById(-4080);
					if (escherClientAnchorRecord != null)
					{
						for (int i = 0; i < this._escherContainer.ChildRecords.Count; i++)
						{
							if (this._escherContainer.GetChild(i).RecordId == -4080 && i != this._escherContainer.ChildRecords.Count - 1)
							{
								num = (int)this._escherContainer.GetChild(i + 1).RecordId;
							}
						}
						this._escherContainer.RemoveChildRecord(escherClientAnchorRecord);
					}
				}
				else
				{
					if (value is HSSFClientAnchor)
					{
						throw new ArgumentException("Must use child anchors for shapes attached to Groups.");
					}
					EscherChildAnchorRecord escherChildAnchorRecord = (EscherChildAnchorRecord)this._escherContainer.GetChildById(-4081);
					if (escherChildAnchorRecord != null)
					{
						for (int i = 0; i < this._escherContainer.ChildRecords.Count; i++)
						{
							if (this._escherContainer.GetChild(i).RecordId == -4081 && i != this._escherContainer.ChildRecords.Count - 1)
							{
								num = (int)this._escherContainer.GetChild(i + 1).RecordId;
							}
						}
						this._escherContainer.RemoveChildRecord(escherChildAnchorRecord);
					}
				}
				if (-1 == num)
				{
					this._escherContainer.AddChildRecord(value.GetEscherAnchor());
				}
				else
				{
					this._escherContainer.AddChildBefore(value.GetEscherAnchor(), num);
				}
				this.anchor = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002DA RID: 730 RVA: 0x0000B890 File Offset: 0x00009A90
		// (set) Token: 0x060002DB RID: 731 RVA: 0x0000B8C2 File Offset: 0x00009AC2
		public int LineStyleColor
		{
			get
			{
				EscherRGBProperty escherRGBProperty = (EscherRGBProperty)this._optRecord.Lookup(448);
				if (escherRGBProperty != null)
				{
					return escherRGBProperty.RgbColor;
				}
				return 134217792;
			}
			set
			{
				this.SetPropertyValue(new EscherRGBProperty(448, value));
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000B8D5 File Offset: 0x00009AD5
		internal EscherContainerRecord GetEscherContainer()
		{
			return this._escherContainer;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000B8E0 File Offset: 0x00009AE0
		public void SetLineStyleColor(int red, int green, int blue)
		{
			int rgbColor = blue << 16 | green << 8 | red;
			this.SetPropertyValue(new EscherRGBProperty(448, rgbColor));
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000B909 File Offset: 0x00009B09
		protected void SetPropertyValue(EscherProperty property)
		{
			this._optRecord.SetEscherProperty(property);
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0000B918 File Offset: 0x00009B18
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000B94A File Offset: 0x00009B4A
		public int FillColor
		{
			get
			{
				EscherRGBProperty escherRGBProperty = (EscherRGBProperty)this._optRecord.Lookup(385);
				if (escherRGBProperty != null)
				{
					return escherRGBProperty.RgbColor;
				}
				return 134217737;
			}
			set
			{
				this.SetPropertyValue(new EscherRGBProperty(385, value));
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000B960 File Offset: 0x00009B60
		public void SetFillColor(int red, int green, int blue)
		{
			int rgbColor = blue << 16 | green << 8 | red;
			this.SetPropertyValue(new EscherRGBProperty(385, rgbColor));
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000B98C File Offset: 0x00009B8C
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x0000B9BE File Offset: 0x00009BBE
		public int LineWidth
		{
			get
			{
				EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)this._optRecord.Lookup(459);
				if (escherSimpleProperty != null)
				{
					return escherSimpleProperty.PropertyValue;
				}
				return 9525;
			}
			set
			{
				this.SetPropertyValue(new EscherSimpleProperty(459, value));
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x0000B9D4 File Offset: 0x00009BD4
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x0000BA04 File Offset: 0x00009C04
		public LineStyle LineStyle
		{
			get
			{
				EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)this._optRecord.Lookup(462);
				if (escherSimpleProperty == null)
				{
					return LineStyle.None;
				}
				return (LineStyle)escherSimpleProperty.PropertyValue;
			}
			set
			{
				this.SetPropertyValue(new EscherSimpleProperty(462, (int)value));
				if (this.LineStyle != LineStyle.Solid)
				{
					this.SetPropertyValue(new EscherSimpleProperty(471, 0));
					if (this.LineStyle == LineStyle.None)
					{
						this.SetPropertyValue(new EscherBoolProperty(511, 524288));
						return;
					}
					this.SetPropertyValue(new EscherBoolProperty(511, 524296));
				}
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x0000BA70 File Offset: 0x00009C70
		// (set) Token: 0x060002E7 RID: 743 RVA: 0x0000BAA5 File Offset: 0x00009CA5
		public bool IsNoFill
		{
			get
			{
				EscherBoolProperty escherBoolProperty = (EscherBoolProperty)this._optRecord.Lookup(447);
				return escherBoolProperty == null || escherBoolProperty.PropertyValue == 1114112;
			}
			set
			{
				this.SetPropertyValue(new EscherBoolProperty(447, value ? 1114112 : 65536));
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000BAC8 File Offset: 0x00009CC8
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x0000BB00 File Offset: 0x00009D00
		public bool IsFlipVertical
		{
			get
			{
				EscherSpRecord escherSpRecord = (EscherSpRecord)this.GetEscherContainer().GetChildById(-4086);
				return (escherSpRecord.Flags & 128) != 0;
			}
			set
			{
				EscherSpRecord escherSpRecord = (EscherSpRecord)this.GetEscherContainer().GetChildById(-4086);
				if (value)
				{
					escherSpRecord.Flags |= 128;
					return;
				}
				escherSpRecord.Flags &= 2147483519;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000BB4C File Offset: 0x00009D4C
		// (set) Token: 0x060002EB RID: 747 RVA: 0x0000BB80 File Offset: 0x00009D80
		public bool IsFlipHorizontal
		{
			get
			{
				EscherSpRecord escherSpRecord = (EscherSpRecord)this.GetEscherContainer().GetChildById(-4086);
				return (escherSpRecord.Flags & 64) != 0;
			}
			set
			{
				EscherSpRecord escherSpRecord = (EscherSpRecord)this.GetEscherContainer().GetChildById(-4086);
				if (value)
				{
					escherSpRecord.Flags |= 64;
					return;
				}
				escherSpRecord.Flags &= 2147483583;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060002EC RID: 748 RVA: 0x0000BBC8 File Offset: 0x00009DC8
		// (set) Token: 0x060002ED RID: 749 RVA: 0x0000BC3C File Offset: 0x00009E3C
		public int RotationDegree
		{
			get
			{
				int result;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)this.GetOptRecord().Lookup(4);
					if (escherSimpleProperty == null)
					{
						result = 0;
					}
					else
					{
						try
						{
							LittleEndian.PutInt(escherSimpleProperty.PropertyValue, memoryStream);
							result = (int)LittleEndian.GetShort(memoryStream.ToArray(), 2);
						}
						catch (IOException)
						{
							result = 0;
						}
					}
				}
				return result;
			}
			set
			{
				this.SetPropertyValue(new EscherSimpleProperty(4, value << 16));
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060002EE RID: 750 RVA: 0x0000BC4E File Offset: 0x00009E4E
		public virtual int CountOfAllChildren
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060002EF RID: 751
		internal abstract HSSFShape CloneShape();

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000BC51 File Offset: 0x00009E51
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000BC59 File Offset: 0x00009E59
		public HSSFPatriarch Patriarch
		{
			get
			{
				return this._patriarch;
			}
			set
			{
				this._patriarch = value;
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000BC62 File Offset: 0x00009E62
		protected internal ObjRecord GetObjRecord()
		{
			return this._objRecord;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000BC6A File Offset: 0x00009E6A
		protected internal EscherOptRecord GetOptRecord()
		{
			return this._optRecord;
		}

		// Token: 0x040001EA RID: 490
		public const int LINEWIDTH_ONE_PT = 12700;

		// Token: 0x040001EB RID: 491
		public const int LINEWIDTH_DEFAULT = 9525;

		// Token: 0x040001EC RID: 492
		public const int LINESTYLE__COLOR_DEFAULT = 134217792;

		// Token: 0x040001ED RID: 493
		public const int FILL__FILLCOLOR_DEFAULT = 134217737;

		// Token: 0x040001EE RID: 494
		public const bool NO_FILL_DEFAULT = true;

		// Token: 0x040001EF RID: 495
		public const int LINESTYLE_SOLID = 0;

		// Token: 0x040001F0 RID: 496
		public const int LINESTYLE_DASHSYS = 1;

		// Token: 0x040001F1 RID: 497
		public const int LINESTYLE_DOTSYS = 2;

		// Token: 0x040001F2 RID: 498
		public const int LINESTYLE_DASHDOTSYS = 3;

		// Token: 0x040001F3 RID: 499
		public const int LINESTYLE_DASHDOTDOTSYS = 4;

		// Token: 0x040001F4 RID: 500
		public const int LINESTYLE_DOTGEL = 5;

		// Token: 0x040001F5 RID: 501
		public const int LINESTYLE_DASHGEL = 6;

		// Token: 0x040001F6 RID: 502
		public const int LINESTYLE_LONGDASHGEL = 7;

		// Token: 0x040001F7 RID: 503
		public const int LINESTYLE_DASHDOTGEL = 8;

		// Token: 0x040001F8 RID: 504
		public const int LINESTYLE_LONGDASHDOTGEL = 9;

		// Token: 0x040001F9 RID: 505
		public const int LINESTYLE_LONGDASHDOTDOTGEL = 10;

		// Token: 0x040001FA RID: 506
		public const int LINESTYLE_NONE = -1;

		// Token: 0x040001FB RID: 507
		public const int LINESTYLE_DEFAULT = -1;

		// Token: 0x040001FC RID: 508
		public const int NO_FILLHITTEST_TRUE = 1114112;

		// Token: 0x040001FD RID: 509
		public const int NO_FILLHITTEST_FALSE = 65536;

		// Token: 0x040001FE RID: 510
		private HSSFShape parent;

		// Token: 0x040001FF RID: 511
		[NonSerialized]
		protected HSSFAnchor anchor;

		// Token: 0x04000200 RID: 512
		[NonSerialized]
		protected internal HSSFPatriarch _patriarch;

		// Token: 0x04000201 RID: 513
		private EscherContainerRecord _escherContainer;

		// Token: 0x04000202 RID: 514
		private ObjRecord _objRecord;

		// Token: 0x04000203 RID: 515
		private EscherOptRecord _optRecord;

		// Token: 0x04000204 RID: 516
		private int lineStyleColor = 134217792;

		// Token: 0x04000205 RID: 517
		private int fillColor = 134217737;

		// Token: 0x04000206 RID: 518
		private int lineWidth = 9525;

		// Token: 0x04000207 RID: 519
		private LineStyle lineStyle;

		// Token: 0x04000208 RID: 520
		private bool noFill;
	}
}
