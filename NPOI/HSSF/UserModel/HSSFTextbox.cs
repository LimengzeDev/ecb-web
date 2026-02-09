using System;
using NPOI.DDF;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200034F RID: 847
	[Serializable]
	public class HSSFTextbox : HSSFSimpleShape
	{
		// Token: 0x060020FB RID: 8443 RVA: 0x00070190 File Offset: 0x0006E390
		public HSSFTextbox(EscherContainerRecord spContainer, ObjRecord objRecord, TextObjectRecord textObjectRecord) : base(spContainer, objRecord, textObjectRecord)
		{
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x000701AB File Offset: 0x0006E3AB
		public HSSFTextbox(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
			this.HorizontalAlignment = HorizontalTextAlignment.Left;
			this.VerticalAlignment = VerticalTextAlignment.Top;
			this.String = new HSSFRichTextString("");
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x000701E4 File Offset: 0x0006E3E4
		protected override ObjRecord CreateObjRecord()
		{
			ObjRecord objRecord = new ObjRecord();
			CommonObjectDataSubRecord commonObjectDataSubRecord = new CommonObjectDataSubRecord();
			commonObjectDataSubRecord.ObjectType = CommonObjectType.Text;
			commonObjectDataSubRecord.IsLocked = true;
			commonObjectDataSubRecord.IsPrintable = true;
			commonObjectDataSubRecord.IsAutoFill = true;
			commonObjectDataSubRecord.IsAutoline = true;
			EndSubRecord o = new EndSubRecord();
			objRecord.AddSubRecord(commonObjectDataSubRecord);
			objRecord.AddSubRecord(o);
			return objRecord;
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x00070238 File Offset: 0x0006E438
		protected override EscherContainerRecord CreateSpContainer()
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			EscherOptRecord escherOptRecord = new EscherOptRecord();
			EscherClientDataRecord escherClientDataRecord = new EscherClientDataRecord();
			EscherTextboxRecord escherTextboxRecord = new EscherTextboxRecord();
			escherContainerRecord.RecordId = -4092;
			escherContainerRecord.Options = 15;
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Options = 3234;
			escherSpRecord.Flags = 2560;
			escherOptRecord.RecordId = -4085;
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(128, 0));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(133, 0));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(135, 0));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(959, 524288));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(129, 0));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(131, 0));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(130, 0));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(132, 0));
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(462, 0));
			escherOptRecord.SetEscherProperty(new EscherBoolProperty(511, 524296));
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(459, 9525));
			escherOptRecord.SetEscherProperty(new EscherRGBProperty(385, 134217737));
			escherOptRecord.SetEscherProperty(new EscherRGBProperty(448, 134217792));
			escherOptRecord.SetEscherProperty(new EscherBoolProperty(447, 65536));
			escherOptRecord.SetEscherProperty(new EscherBoolProperty(959, 524288));
			EscherRecord escherAnchor = base.Anchor.GetEscherAnchor();
			escherClientDataRecord.RecordId = -4079;
			escherClientDataRecord.Options = 0;
			escherTextboxRecord.RecordId = -4083;
			escherTextboxRecord.Options = 0;
			escherContainerRecord.AddChildRecord(escherSpRecord);
			escherContainerRecord.AddChildRecord(escherOptRecord);
			escherContainerRecord.AddChildRecord(escherAnchor);
			escherContainerRecord.AddChildRecord(escherClientDataRecord);
			escherContainerRecord.AddChildRecord(escherTextboxRecord);
			return escherContainerRecord;
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x00070418 File Offset: 0x0006E618
		internal override void AfterInsert(HSSFPatriarch patriarch)
		{
			EscherAggregate boundAggregate = patriarch.GetBoundAggregate();
			boundAggregate.AssociateShapeToObjRecord(base.GetEscherContainer().GetChildById(-4079), base.GetObjRecord());
			if (base.GetTextObjectRecord() != null)
			{
				boundAggregate.AssociateShapeToObjRecord(base.GetEscherContainer().GetChildById(-4083), base.GetTextObjectRecord());
			}
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x0007046C File Offset: 0x0006E66C
		internal override HSSFShape CloneShape()
		{
			TextObjectRecord textObjectRecord = (base.GetTextObjectRecord() == null) ? null : ((TextObjectRecord)base.GetTextObjectRecord().CloneViaReserialise());
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			byte[] data = base.GetEscherContainer().Serialize();
			escherContainerRecord.FillFields(data, 0, new DefaultEscherRecordFactory());
			ObjRecord objRecord = (ObjRecord)base.GetObjRecord().CloneViaReserialise();
			return new HSSFTextbox(escherContainerRecord, objRecord, textObjectRecord);
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x000704CE File Offset: 0x0006E6CE
		internal override void AfterRemove(HSSFPatriarch patriarch)
		{
			patriarch.GetBoundAggregate().RemoveShapeToObjRecord(base.GetEscherContainer().GetChildById(-4079));
			patriarch.GetBoundAggregate().RemoveShapeToObjRecord(base.GetEscherContainer().GetChildById(-4083));
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06002102 RID: 8450 RVA: 0x00070508 File Offset: 0x0006E708
		// (set) Token: 0x06002103 RID: 8451 RVA: 0x00070536 File Offset: 0x0006E736
		public int MarginLeft
		{
			get
			{
				EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)base.GetOptRecord().Lookup(129);
				if (escherSimpleProperty != null)
				{
					return escherSimpleProperty.PropertyValue;
				}
				return 0;
			}
			set
			{
				base.SetPropertyValue(new EscherSimpleProperty(129, value));
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06002104 RID: 8452 RVA: 0x0007054C File Offset: 0x0006E74C
		// (set) Token: 0x06002105 RID: 8453 RVA: 0x0007057A File Offset: 0x0006E77A
		public int MarginRight
		{
			get
			{
				EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)base.GetOptRecord().Lookup(131);
				if (escherSimpleProperty != null)
				{
					return escherSimpleProperty.PropertyValue;
				}
				return 0;
			}
			set
			{
				base.SetPropertyValue(new EscherSimpleProperty(131, value));
			}
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06002106 RID: 8454 RVA: 0x00070590 File Offset: 0x0006E790
		// (set) Token: 0x06002107 RID: 8455 RVA: 0x000705BE File Offset: 0x0006E7BE
		public int MarginTop
		{
			get
			{
				EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)base.GetOptRecord().Lookup(130);
				if (escherSimpleProperty != null)
				{
					return escherSimpleProperty.PropertyValue;
				}
				return 0;
			}
			set
			{
				base.SetPropertyValue(new EscherSimpleProperty(130, value));
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06002108 RID: 8456 RVA: 0x000705D4 File Offset: 0x0006E7D4
		// (set) Token: 0x06002109 RID: 8457 RVA: 0x00070602 File Offset: 0x0006E802
		public int MarginBottom
		{
			get
			{
				EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)base.GetOptRecord().Lookup(132);
				if (escherSimpleProperty != null)
				{
					return escherSimpleProperty.PropertyValue;
				}
				return 0;
			}
			set
			{
				base.SetPropertyValue(new EscherSimpleProperty(132, value));
			}
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x0600210A RID: 8458 RVA: 0x00070615 File Offset: 0x0006E815
		// (set) Token: 0x0600210B RID: 8459 RVA: 0x00070622 File Offset: 0x0006E822
		public HorizontalTextAlignment HorizontalAlignment
		{
			get
			{
				return base.GetTextObjectRecord().HorizontalTextAlignment;
			}
			set
			{
				base.GetTextObjectRecord().HorizontalTextAlignment = value;
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x00070630 File Offset: 0x0006E830
		// (set) Token: 0x0600210D RID: 8461 RVA: 0x0007063D File Offset: 0x0006E83D
		public VerticalTextAlignment VerticalAlignment
		{
			get
			{
				return base.GetTextObjectRecord().VerticalTextAlignment;
			}
			set
			{
				base.GetTextObjectRecord().VerticalTextAlignment = value;
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x0600210E RID: 8462 RVA: 0x0007064B File Offset: 0x0006E84B
		// (set) Token: 0x0600210F RID: 8463 RVA: 0x00070653 File Offset: 0x0006E853
		public override int ShapeType
		{
			get
			{
				return base.ShapeType;
			}
			set
			{
				throw new InvalidOperationException("Shape type can not be changed in " + base.GetType().Name);
			}
		}

		// Token: 0x0400118A RID: 4490
		public const short OBJECT_TYPE_TEXT = 6;

		// Token: 0x0400118B RID: 4491
		private HSSFRichTextString str = new HSSFRichTextString("");
	}
}
