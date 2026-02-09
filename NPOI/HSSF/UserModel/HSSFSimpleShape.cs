using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200007A RID: 122
	[Serializable]
	public class HSSFSimpleShape : HSSFShape
	{
		// Token: 0x060002F4 RID: 756 RVA: 0x0000BC72 File Offset: 0x00009E72
		public HSSFSimpleShape(EscherContainerRecord spContainer, ObjRecord objRecord, TextObjectRecord textObjectRecord) : base(spContainer, objRecord)
		{
			this._textObjectRecord = textObjectRecord;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000BC83 File Offset: 0x00009E83
		public HSSFSimpleShape(EscherContainerRecord spContainer, ObjRecord objRecord) : base(spContainer, objRecord)
		{
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000BC8D File Offset: 0x00009E8D
		public HSSFSimpleShape(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
			this._textObjectRecord = this.CreateTextObjRecord();
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000BCA4 File Offset: 0x00009EA4
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000BCD0 File Offset: 0x00009ED0
		public virtual int ShapeType
		{
			get
			{
				EscherSpRecord escherSpRecord = (EscherSpRecord)base.GetEscherContainer().GetChildById(-4086);
				return (int)escherSpRecord.ShapeType;
			}
			set
			{
				CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)base.GetObjRecord().SubRecords[0];
				commonObjectDataSubRecord.ObjectType = CommonObjectType.MicrosoftOfficeDrawing;
				EscherSpRecord escherSpRecord = (EscherSpRecord)base.GetEscherContainer().GetChildById(-4086);
				escherSpRecord.ShapeType = (short)value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000BD1C File Offset: 0x00009F1C
		// (set) Token: 0x060002FA RID: 762 RVA: 0x0000BD4A File Offset: 0x00009F4A
		public int WrapText
		{
			get
			{
				EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)base.GetOptRecord().Lookup(133);
				if (escherSimpleProperty != null)
				{
					return escherSimpleProperty.PropertyValue;
				}
				return 0;
			}
			set
			{
				base.SetPropertyValue(new EscherSimpleProperty(133, false, false, value));
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000BD5F File Offset: 0x00009F5F
		protected internal TextObjectRecord GetTextObjectRecord()
		{
			return this._textObjectRecord;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000BD68 File Offset: 0x00009F68
		protected virtual TextObjectRecord CreateTextObjRecord()
		{
			return new TextObjectRecord
			{
				HorizontalTextAlignment = HorizontalTextAlignment.Center,
				VerticalTextAlignment = VerticalTextAlignment.Center,
				IsTextLocked = true,
				TextOrientation = TextOrientation.None,
				Str = new HSSFRichTextString("")
			};
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000BDA8 File Offset: 0x00009FA8
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0000BDB8 File Offset: 0x00009FB8
		public virtual IRichTextString String
		{
			get
			{
				return this._textObjectRecord.Str;
			}
			set
			{
				if (this.ShapeType == 0 || this.ShapeType == 20)
				{
					throw new InvalidOperationException("Cannot set text for shape type: " + this.ShapeType);
				}
				HSSFRichTextString hssfrichTextString = (HSSFRichTextString)value;
				if (hssfrichTextString.NumFormattingRuns == 0)
				{
					hssfrichTextString.ApplyFont(0);
				}
				TextObjectRecord orCreateTextObjRecord = this.GetOrCreateTextObjRecord();
				orCreateTextObjRecord.Str = hssfrichTextString;
				if (value.String != null)
				{
					base.SetPropertyValue(new EscherSimpleProperty(128, value.String.GetHashCode()));
				}
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000BE3C File Offset: 0x0000A03C
		internal override HSSFShape CloneShape()
		{
			TextObjectRecord textObjectRecord = null;
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			byte[] data = base.GetEscherContainer().Serialize();
			escherContainerRecord.FillFields(data, 0, new DefaultEscherRecordFactory());
			ObjRecord objRecord = (ObjRecord)base.GetObjRecord().CloneViaReserialise();
			if (this.GetTextObjectRecord() != null && this.String != null && this.String.String != null)
			{
				textObjectRecord = (TextObjectRecord)this.GetTextObjectRecord().CloneViaReserialise();
			}
			return new HSSFSimpleShape(escherContainerRecord, objRecord, textObjectRecord);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000BEB4 File Offset: 0x0000A0B4
		internal override void AfterInsert(HSSFPatriarch patriarch)
		{
			EscherAggregate boundAggregate = patriarch.GetBoundAggregate();
			boundAggregate.AssociateShapeToObjRecord(base.GetEscherContainer().GetChildById(-4079), base.GetObjRecord());
			if (this.GetTextObjectRecord() != null)
			{
				boundAggregate.AssociateShapeToObjRecord(base.GetEscherContainer().GetChildById(-4083), this.GetTextObjectRecord());
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000BF08 File Offset: 0x0000A108
		internal override void AfterRemove(HSSFPatriarch patriarch)
		{
			patriarch.GetBoundAggregate().RemoveShapeToObjRecord(base.GetEscherContainer().GetChildById(-4079));
			if (base.GetEscherContainer().GetChildById(-4083) != null)
			{
				patriarch.GetBoundAggregate().RemoveShapeToObjRecord(base.GetEscherContainer().GetChildById(-4083));
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000BF60 File Offset: 0x0000A160
		protected override EscherContainerRecord CreateSpContainer()
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			escherContainerRecord.RecordId = -4092;
			escherContainerRecord.Options = 15;
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Flags = 2560;
			escherSpRecord.Version = 2;
			EscherClientDataRecord escherClientDataRecord = new EscherClientDataRecord();
			escherClientDataRecord.RecordId = -4079;
			escherClientDataRecord.Options = 0;
			EscherOptRecord escherOptRecord = new EscherOptRecord();
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(462, 0));
			escherOptRecord.SetEscherProperty(new EscherBoolProperty(511, 524296));
			escherOptRecord.SetEscherProperty(new EscherRGBProperty(385, 134217737));
			escherOptRecord.SetEscherProperty(new EscherRGBProperty(448, 134217792));
			escherOptRecord.SetEscherProperty(new EscherBoolProperty(447, 65536));
			escherOptRecord.SetEscherProperty(new EscherBoolProperty(511, 524296));
			escherOptRecord.SetEscherProperty(new EscherShapePathProperty(324, 4));
			escherOptRecord.SetEscherProperty(new EscherBoolProperty(959, 524288));
			escherOptRecord.RecordId = -4085;
			EscherTextboxRecord escherTextboxRecord = new EscherTextboxRecord();
			escherTextboxRecord.RecordId = -4083;
			escherTextboxRecord.Options = 0;
			escherContainerRecord.AddChildRecord(escherSpRecord);
			escherContainerRecord.AddChildRecord(escherOptRecord);
			escherContainerRecord.AddChildRecord(base.Anchor.GetEscherAnchor());
			escherContainerRecord.AddChildRecord(escherClientDataRecord);
			escherContainerRecord.AddChildRecord(escherTextboxRecord);
			return escherContainerRecord;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000C0BC File Offset: 0x0000A2BC
		protected override ObjRecord CreateObjRecord()
		{
			ObjRecord objRecord = new ObjRecord();
			CommonObjectDataSubRecord commonObjectDataSubRecord = new CommonObjectDataSubRecord();
			commonObjectDataSubRecord.IsLocked = true;
			commonObjectDataSubRecord.IsPrintable = true;
			commonObjectDataSubRecord.IsAutoFill = true;
			commonObjectDataSubRecord.IsAutoline = true;
			EndSubRecord o = new EndSubRecord();
			objRecord.AddSubRecord(commonObjectDataSubRecord);
			objRecord.AddSubRecord(o);
			return objRecord;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000C108 File Offset: 0x0000A308
		private TextObjectRecord GetOrCreateTextObjRecord()
		{
			if (this.GetTextObjectRecord() == null)
			{
				this._textObjectRecord = this.CreateTextObjRecord();
			}
			if ((EscherTextboxRecord)base.GetEscherContainer().GetChildById(-4083) == null)
			{
				EscherTextboxRecord escherTextboxRecord = new EscherTextboxRecord();
				escherTextboxRecord.RecordId = -4083;
				escherTextboxRecord.Options = 0;
				base.GetEscherContainer().AddChildRecord(escherTextboxRecord);
				base.Patriarch.GetBoundAggregate().AssociateShapeToObjRecord(escherTextboxRecord, this._textObjectRecord);
			}
			return this._textObjectRecord;
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000C183 File Offset: 0x0000A383
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000C18B File Offset: 0x0000A38B
		public bool FlipVertical { get; set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000C194 File Offset: 0x0000A394
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0000C19C File Offset: 0x0000A39C
		public bool FlipHorizontal { get; set; }

		// Token: 0x04000209 RID: 521
		public const short OBJECT_TYPE_LINE = 20;

		// Token: 0x0400020A RID: 522
		public const short OBJECT_TYPE_RECTANGLE = 1;

		// Token: 0x0400020B RID: 523
		public const short OBJECT_TYPE_OVAL = 3;

		// Token: 0x0400020C RID: 524
		public const short OBJECT_TYPE_ARC = 19;

		// Token: 0x0400020D RID: 525
		public const short OBJECT_TYPE_PICTURE = 75;

		// Token: 0x0400020E RID: 526
		public const short OBJECT_TYPE_COMBO_BOX = 201;

		// Token: 0x0400020F RID: 527
		public const short OBJECT_TYPE_COMMENT = 202;

		// Token: 0x04000210 RID: 528
		public const short OBJECT_TYPE_MICROSOFT_OFFICE_DRAWING = 30;

		// Token: 0x04000211 RID: 529
		public const int WRAP_SQUARE = 0;

		// Token: 0x04000212 RID: 530
		public const int WRAP_BY_POINTS = 1;

		// Token: 0x04000213 RID: 531
		public const int WRAP_NONE = 2;

		// Token: 0x04000214 RID: 532
		private TextObjectRecord _textObjectRecord;
	}
}
