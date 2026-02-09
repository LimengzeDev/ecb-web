using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200007B RID: 123
	public class HSSFCombobox : HSSFSimpleShape
	{
		// Token: 0x06000309 RID: 777 RVA: 0x0000C1A5 File Offset: 0x0000A3A5
		public HSSFCombobox(EscherContainerRecord spContainer, ObjRecord objRecord) : base(spContainer, objRecord)
		{
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000C1B0 File Offset: 0x0000A3B0
		public HSSFCombobox(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
			base.ShapeType = 201;
			CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)base.GetObjRecord().SubRecords[0];
			commonObjectDataSubRecord.ObjectType = CommonObjectType.ComboBox;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000C1EF File Offset: 0x0000A3EF
		protected override TextObjectRecord CreateTextObjRecord()
		{
			return null;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000C1F4 File Offset: 0x0000A3F4
		protected override EscherContainerRecord CreateSpContainer()
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			EscherOptRecord escherOptRecord = new EscherOptRecord();
			EscherClientDataRecord escherClientDataRecord = new EscherClientDataRecord();
			escherContainerRecord.RecordId = -4092;
			escherContainerRecord.Options = 15;
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Options = 3218;
			escherSpRecord.Flags = 2560;
			escherOptRecord.RecordId = -4085;
			escherOptRecord.AddEscherProperty(new EscherBoolProperty(127, 17039620));
			escherOptRecord.AddEscherProperty(new EscherBoolProperty(191, 524296));
			escherOptRecord.AddEscherProperty(new EscherBoolProperty(511, 524288));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(959, 131072));
			HSSFClientAnchor hssfclientAnchor = (HSSFClientAnchor)base.Anchor;
			hssfclientAnchor.AnchorType = (AnchorType)1;
			EscherRecord escherAnchor = hssfclientAnchor.GetEscherAnchor();
			escherClientDataRecord.RecordId = -4079;
			escherClientDataRecord.Options = 0;
			escherContainerRecord.AddChildRecord(escherSpRecord);
			escherContainerRecord.AddChildRecord(escherOptRecord);
			escherContainerRecord.AddChildRecord(escherAnchor);
			escherContainerRecord.AddChildRecord(escherClientDataRecord);
			return escherContainerRecord;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000C2F8 File Offset: 0x0000A4F8
		protected override ObjRecord CreateObjRecord()
		{
			ObjRecord objRecord = new ObjRecord();
			CommonObjectDataSubRecord commonObjectDataSubRecord = new CommonObjectDataSubRecord();
			commonObjectDataSubRecord.ObjectType = CommonObjectType.ComboBox;
			commonObjectDataSubRecord.IsLocked = true;
			commonObjectDataSubRecord.IsPrintable = false;
			commonObjectDataSubRecord.IsAutoFill = true;
			commonObjectDataSubRecord.IsAutoline = false;
			FtCblsSubRecord o = new FtCblsSubRecord();
			LbsDataSubRecord o2 = LbsDataSubRecord.CreateAutoFilterInstance();
			EndSubRecord o3 = new EndSubRecord();
			objRecord.AddSubRecord(commonObjectDataSubRecord);
			objRecord.AddSubRecord(o);
			objRecord.AddSubRecord(o2);
			objRecord.AddSubRecord(o3);
			return objRecord;
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000C366 File Offset: 0x0000A566
		// (set) Token: 0x0600030F RID: 783 RVA: 0x0000C36E File Offset: 0x0000A56E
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
	}
}
