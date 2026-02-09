using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x020000DC RID: 220
	public class PictureShape : AbstractShape
	{
		// Token: 0x06000730 RID: 1840 RVA: 0x00010C98 File Offset: 0x0000EE98
		public PictureShape(HSSFSimpleShape hssfShape, int shapeId)
		{
			this.spContainer = this.CreateSpContainer(hssfShape, shapeId);
			this.objRecord = this.CreateObjRecord(hssfShape, shapeId);
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00010CBC File Offset: 0x0000EEBC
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
			escherSpRecord.Options = (short)((int)EscherAggregate.ST_PICTUREFRAME << 4 | 2);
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

		// Token: 0x06000732 RID: 1842 RVA: 0x00010DD0 File Offset: 0x0000EFD0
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
			commonObjectDataSubRecord.Reserved2 = 0;
			EndSubRecord o = new EndSubRecord();
			objRecord.AddSubRecord(commonObjectDataSubRecord);
			objRecord.AddSubRecord(o);
			return objRecord;
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x00010E3D File Offset: 0x0000F03D
		public override EscherContainerRecord SpContainer
		{
			get
			{
				return this.spContainer;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x00010E45 File Offset: 0x0000F045
		public override ObjRecord ObjRecord
		{
			get
			{
				return this.objRecord;
			}
		}

		// Token: 0x04000330 RID: 816
		private EscherContainerRecord spContainer;

		// Token: 0x04000331 RID: 817
		private ObjRecord objRecord;
	}
}
