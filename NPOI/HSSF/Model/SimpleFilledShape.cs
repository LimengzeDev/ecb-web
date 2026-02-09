using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000196 RID: 406
	[Obsolete]
	public class SimpleFilledShape : AbstractShape
	{
		// Token: 0x06000CA3 RID: 3235 RVA: 0x00030CD4 File Offset: 0x0002EED4
		public SimpleFilledShape(HSSFSimpleShape hssfShape, int shapeId)
		{
			this.spContainer = this.CreateSpContainer(hssfShape, shapeId);
			this.objRecord = this.CreateObjRecord(hssfShape, shapeId);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00030CF8 File Offset: 0x0002EEF8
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

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00030DC0 File Offset: 0x0002EFC0
		private short objTypeToShapeType(int objType)
		{
			short result;
			if (objType == 3)
			{
				result = 3;
			}
			else
			{
				if (objType != 1)
				{
					throw new ArgumentException("Unable to handle an object of this type");
				}
				result = 1;
			}
			return result;
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00030DEC File Offset: 0x0002EFEC
		private ObjRecord CreateObjRecord(HSSFShape hssfShape, int shapeId)
		{
			ObjRecord objRecord = new ObjRecord();
			CommonObjectDataSubRecord commonObjectDataSubRecord = new CommonObjectDataSubRecord();
			commonObjectDataSubRecord.ObjectType = (CommonObjectType)((HSSFSimpleShape)hssfShape).ShapeType;
			commonObjectDataSubRecord.ObjectId = shapeId;
			commonObjectDataSubRecord.IsLocked = true;
			commonObjectDataSubRecord.IsPrintable = true;
			commonObjectDataSubRecord.IsAutoFill = true;
			commonObjectDataSubRecord.IsAutoline = true;
			EndSubRecord o = new EndSubRecord();
			objRecord.AddSubRecord(commonObjectDataSubRecord);
			objRecord.AddSubRecord(o);
			return objRecord;
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x00030E51 File Offset: 0x0002F051
		public override EscherContainerRecord SpContainer
		{
			get
			{
				return this.spContainer;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x00030E59 File Offset: 0x0002F059
		public override ObjRecord ObjRecord
		{
			get
			{
				return this.objRecord;
			}
		}

		// Token: 0x040007FC RID: 2044
		private EscherContainerRecord spContainer;

		// Token: 0x040007FD RID: 2045
		private ObjRecord objRecord;
	}
}
