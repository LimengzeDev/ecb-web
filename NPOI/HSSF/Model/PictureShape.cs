using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x0200018C RID: 396
	public class PictureShape : AbstractShape
	{
		// Token: 0x06000BEF RID: 3055 RVA: 0x0002E04A File Offset: 0x0002C24A
		public PictureShape(HSSFSimpleShape hssfShape, int shapeId)
		{
			this.spContainer = this.CreateSpContainer(hssfShape, shapeId);
			this.objRecord = this.CreateObjRecord(hssfShape, shapeId);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0002E070 File Offset: 0x0002C270
		private EscherContainerRecord CreateSpContainer(HSSFSimpleShape hssfShape, int shapeId)
		{
			HSSFPicture hssfpicture = (HSSFPicture)hssfShape;
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			EscherOptRecord escherOptRecord = new EscherOptRecord();
			EscherClientDataRecord escherClientDataRecord = new EscherClientDataRecord();
			escherContainerRecord.RecordId = -4092;
			escherContainerRecord.Options = 15;
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Options = 1202;
			escherSpRecord.ShapeId = shapeId;
			escherSpRecord.Flags = 2560;
			escherOptRecord.RecordId = -4085;
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(260, false, true, hssfpicture.PictureIndex));
			this.AddStandardOptions(hssfpicture, escherOptRecord);
			HSSFAnchor anchor = hssfpicture.Anchor;
			if (anchor.IsHorizontallyFlipped)
			{
				escherSpRecord.Flags |= 64;
			}
			if (anchor.IsVerticallyFlipped)
			{
				escherSpRecord.Flags |= 128;
			}
			EscherRecord record = this.CreateAnchor(anchor);
			escherClientDataRecord.RecordId = -4079;
			escherClientDataRecord.Options = 0;
			escherContainerRecord.AddChildRecord(escherSpRecord);
			escherContainerRecord.AddChildRecord(escherOptRecord);
			escherContainerRecord.AddChildRecord(record);
			escherContainerRecord.AddChildRecord(escherClientDataRecord);
			return escherContainerRecord;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0002E17C File Offset: 0x0002C37C
		private ObjRecord CreateObjRecord(HSSFShape hssfShape, int shapeId)
		{
			ObjRecord objRecord = new ObjRecord();
			CommonObjectDataSubRecord commonObjectDataSubRecord = new CommonObjectDataSubRecord();
			commonObjectDataSubRecord.ObjectType = (CommonObjectType)((HSSFSimpleShape)hssfShape).ShapeType;
			commonObjectDataSubRecord.ObjectId = this.GetCmoObjectId(shapeId);
			commonObjectDataSubRecord.IsLocked = true;
			commonObjectDataSubRecord.IsPrintable = true;
			commonObjectDataSubRecord.IsAutoFill = true;
			commonObjectDataSubRecord.IsAutoline = true;
			commonObjectDataSubRecord.Reserved2 = 0;
			EndSubRecord o = new EndSubRecord();
			objRecord.AddSubRecord(commonObjectDataSubRecord);
			objRecord.AddSubRecord(o);
			return objRecord;
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x0002E1EE File Offset: 0x0002C3EE
		public override EscherContainerRecord SpContainer
		{
			get
			{
				return this.spContainer;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x0002E1F6 File Offset: 0x0002C3F6
		public override ObjRecord ObjRecord
		{
			get
			{
				return this.objRecord;
			}
		}

		// Token: 0x040007CF RID: 1999
		private EscherContainerRecord spContainer;

		// Token: 0x040007D0 RID: 2000
		private ObjRecord objRecord;
	}
}
