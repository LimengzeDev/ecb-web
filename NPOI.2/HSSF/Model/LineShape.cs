using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000402 RID: 1026
	public class LineShape : AbstractShape
	{
		// Token: 0x0600250A RID: 9482 RVA: 0x00070188 File Offset: 0x0006E388
		public LineShape(HSSFSimpleShape hssfShape, int shapeId)
		{
			this.spContainer = this.CreateSpContainer(hssfShape, shapeId);
			this.objRecord = this.CreateObjRecord(hssfShape, shapeId);
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x000701AC File Offset: 0x0006E3AC
		private EscherContainerRecord CreateSpContainer(HSSFSimpleShape hssfShape, int shapeId)
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			EscherOptRecord escherOptRecord = new EscherOptRecord();
			EscherRecord record = new EscherClientAnchorRecord();
			EscherClientDataRecord escherClientDataRecord = new EscherClientDataRecord();
			escherContainerRecord.RecordId = -4092;
			escherContainerRecord.Options = 15;
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Options = (short)((int)EscherAggregate.ST_LINE << 4 | 2);
			escherSpRecord.ShapeId = shapeId;
			escherSpRecord.Flags = 2560;
			escherOptRecord.RecordId = -4085;
			escherOptRecord.AddEscherProperty(new EscherShapePathProperty(324, 4));
			escherOptRecord.AddEscherProperty(new EscherBoolProperty(511, 1048592));
			this.AddStandardOptions(hssfShape, escherOptRecord);
			HSSFAnchor anchor = hssfShape.Anchor;
			if (anchor.IsHorizontallyFlipped)
			{
				escherSpRecord.Flags |= 64;
			}
			if (anchor.IsVerticallyFlipped)
			{
				escherSpRecord.Flags |= 128;
			}
			record = this.CreateAnchor(anchor);
			escherClientDataRecord.RecordId = -4079;
			escherClientDataRecord.Options = 0;
			escherContainerRecord.AddChildRecord(escherSpRecord);
			escherContainerRecord.AddChildRecord(escherOptRecord);
			escherContainerRecord.AddChildRecord(record);
			escherContainerRecord.AddChildRecord(escherClientDataRecord);
			return escherContainerRecord;
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x000702D0 File Offset: 0x0006E4D0
		private ObjRecord CreateObjRecord(HSSFShape hssfShape, int shapeId)
		{
			ObjRecord objRecord = new ObjRecord();
			CommonObjectDataSubRecord commonObjectDataSubRecord = new CommonObjectDataSubRecord();
			commonObjectDataSubRecord.ObjectType = (CommonObjectType)((HSSFSimpleShape)hssfShape).ShapeType;
			commonObjectDataSubRecord.ObjectId = (short)shapeId;
			commonObjectDataSubRecord.IsLocked = true;
			commonObjectDataSubRecord.IsPrintable = true;
			commonObjectDataSubRecord.IsAutoFill = true;
			commonObjectDataSubRecord.IsAutoline = true;
			EndSubRecord o = new EndSubRecord();
			objRecord.AddSubRecord(commonObjectDataSubRecord);
			objRecord.AddSubRecord(o);
			return objRecord;
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x0600250D RID: 9485 RVA: 0x00070336 File Offset: 0x0006E536
		public override EscherContainerRecord SpContainer
		{
			get
			{
				return this.spContainer;
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x0600250E RID: 9486 RVA: 0x0007033E File Offset: 0x0006E53E
		public override ObjRecord ObjRecord
		{
			get
			{
				return this.objRecord;
			}
		}

		// Token: 0x04001257 RID: 4695
		private EscherContainerRecord spContainer;

		// Token: 0x04001258 RID: 4696
		private ObjRecord objRecord;
	}
}
