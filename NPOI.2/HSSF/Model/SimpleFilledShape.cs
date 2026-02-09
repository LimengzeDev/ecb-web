using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x0200022A RID: 554
	public class SimpleFilledShape : AbstractShape
	{
		// Token: 0x06001458 RID: 5208 RVA: 0x00036E50 File Offset: 0x00035050
		public SimpleFilledShape(HSSFSimpleShape hssfShape, int shapeId)
		{
			this.spContainer = this.CreateSpContainer(hssfShape, shapeId);
			this.objRecord = this.CreateObjRecord(hssfShape, shapeId);
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x00036E74 File Offset: 0x00035074
		private EscherContainerRecord CreateSpContainer(HSSFSimpleShape hssfShape, int shapeId)
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			EscherOptRecord escherOptRecord = new EscherOptRecord();
			EscherClientDataRecord escherClientDataRecord = new EscherClientDataRecord();
			escherContainerRecord.RecordId = -4092;
			escherContainerRecord.Options = 15;
			escherSpRecord.RecordId = -4086;
			short num = this.objTypeToShapeType(hssfShape.ShapeType);
			escherSpRecord.Options = (short)((int)num << 4 | 2);
			escherSpRecord.ShapeId = shapeId;
			escherSpRecord.Flags = 2560;
			escherOptRecord.RecordId = -4085;
			this.AddStandardOptions(hssfShape, escherOptRecord);
			EscherRecord record = this.CreateAnchor(hssfShape.Anchor);
			escherClientDataRecord.RecordId = -4079;
			escherClientDataRecord.Options = 0;
			escherContainerRecord.AddChildRecord(escherSpRecord);
			escherContainerRecord.AddChildRecord(escherOptRecord);
			escherContainerRecord.AddChildRecord(record);
			escherContainerRecord.AddChildRecord(escherClientDataRecord);
			return escherContainerRecord;
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x00036F3C File Offset: 0x0003513C
		private short objTypeToShapeType(int objType)
		{
			short result;
			if (objType == 3)
			{
				result = EscherAggregate.ST_ELLIPSE;
			}
			else
			{
				if (objType != 2)
				{
					throw new ArgumentException("Unable to handle an object of this type");
				}
				result = EscherAggregate.ST_RECTANGLE;
			}
			return result;
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x00036F70 File Offset: 0x00035170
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

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x00036FD6 File Offset: 0x000351D6
		public override EscherContainerRecord SpContainer
		{
			get
			{
				return this.spContainer;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x00036FDE File Offset: 0x000351DE
		public override ObjRecord ObjRecord
		{
			get
			{
				return this.objRecord;
			}
		}

		// Token: 0x04000912 RID: 2322
		private EscherContainerRecord spContainer;

		// Token: 0x04000913 RID: 2323
		private ObjRecord objRecord;
	}
}
