using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000312 RID: 786
	public class PolygonShape : AbstractShape
	{
		// Token: 0x06001D13 RID: 7443 RVA: 0x00052DFC File Offset: 0x00050FFC
		public PolygonShape(HSSFPolygon hssfShape, int shapeId)
		{
			this.spContainer = this.CreateSpContainer(hssfShape, shapeId);
			this.objRecord = this.CreateObjRecord(hssfShape, shapeId);
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x00052E20 File Offset: 0x00051020
		private EscherContainerRecord CreateSpContainer(HSSFPolygon hssfShape, int shapeId)
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			EscherOptRecord escherOptRecord = new EscherOptRecord();
			EscherClientDataRecord escherClientDataRecord = new EscherClientDataRecord();
			escherContainerRecord.RecordId = -4092;
			escherContainerRecord.Options = 15;
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Options = (short)((int)EscherAggregate.ST_DONUT << 4 | 2);
			escherSpRecord.ShapeId = shapeId;
			if (hssfShape.Parent == null)
			{
				escherSpRecord.Flags = 2560;
			}
			else
			{
				escherSpRecord.Flags = 2562;
			}
			escherOptRecord.RecordId = -4085;
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(4, false, false, 0));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(322, false, false, hssfShape.DrawAreaWidth));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(323, false, false, hssfShape.DrawAreaHeight));
			escherOptRecord.AddEscherProperty(new EscherShapePathProperty(324, 4));
			EscherArrayProperty escherArrayProperty = new EscherArrayProperty(325, false, new byte[0]);
			escherArrayProperty.NumberOfElementsInArray = hssfShape.XPoints.Length + 1;
			escherArrayProperty.NumberOfElementsInMemory = hssfShape.XPoints.Length + 1;
			escherArrayProperty.SizeOfElements = -16;
			for (int i = 0; i < hssfShape.XPoints.Length; i++)
			{
				byte[] array = new byte[4];
				LittleEndian.PutShort(array, 0, (short)hssfShape.XPoints[i]);
				LittleEndian.PutShort(array, 2, (short)hssfShape.YPoints[i]);
				escherArrayProperty.SetElement(i, array);
			}
			int index = hssfShape.XPoints.Length;
			byte[] array2 = new byte[4];
			LittleEndian.PutShort(array2, 0, (short)hssfShape.XPoints[0]);
			LittleEndian.PutShort(array2, 2, (short)hssfShape.YPoints[0]);
			escherArrayProperty.SetElement(index, array2);
			escherOptRecord.AddEscherProperty(escherArrayProperty);
			EscherArrayProperty escherArrayProperty2 = new EscherArrayProperty(326, false, null);
			escherArrayProperty2.SizeOfElements = 2;
			escherArrayProperty2.NumberOfElementsInArray = hssfShape.XPoints.Length * 2 + 4;
			escherArrayProperty2.NumberOfElementsInMemory = hssfShape.XPoints.Length * 2 + 4;
			escherArrayProperty2.SetElement(0, new byte[]
			{
				0,
				64
			});
			escherArrayProperty2.SetElement(1, new byte[]
			{
				0,
				172
			});
			for (int j = 0; j < hssfShape.XPoints.Length; j++)
			{
				EscherArrayProperty escherArrayProperty3 = escherArrayProperty2;
				int index2 = 2 + j * 2;
				byte[] array3 = new byte[2];
				array3[0] = 1;
				escherArrayProperty3.SetElement(index2, array3);
				escherArrayProperty2.SetElement(3 + j * 2, new byte[]
				{
					0,
					172
				});
			}
			escherArrayProperty2.SetElement(escherArrayProperty2.NumberOfElementsInArray - 2, new byte[]
			{
				1,
				96
			});
			escherArrayProperty2.SetElement(escherArrayProperty2.NumberOfElementsInArray - 1, new byte[]
			{
				0,
				128
			});
			escherOptRecord.AddEscherProperty(escherArrayProperty2);
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(383, false, false, 65537));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(464, false, false, 0));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(465, false, false, 0));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(471, false, false, 0));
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

		// Token: 0x06001D15 RID: 7445 RVA: 0x00053178 File Offset: 0x00051378
		private ObjRecord CreateObjRecord(HSSFShape hssfShape, int shapeId)
		{
			ObjRecord objRecord = new ObjRecord();
			CommonObjectDataSubRecord commonObjectDataSubRecord = new CommonObjectDataSubRecord();
			commonObjectDataSubRecord.ObjectType = CommonObjectType.MICROSOFT_OFFICE_DRAWING;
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

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06001D16 RID: 7446 RVA: 0x000531D2 File Offset: 0x000513D2
		public override EscherContainerRecord SpContainer
		{
			get
			{
				return this.spContainer;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06001D17 RID: 7447 RVA: 0x000531DA File Offset: 0x000513DA
		public override ObjRecord ObjRecord
		{
			get
			{
				return this.objRecord;
			}
		}

		// Token: 0x04000DDC RID: 3548
		private EscherContainerRecord spContainer;

		// Token: 0x04000DDD RID: 3549
		private ObjRecord objRecord;
	}
}
