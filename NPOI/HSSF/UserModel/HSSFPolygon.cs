using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003AE RID: 942
	public class HSSFPolygon : HSSFSimpleShape
	{
		// Token: 0x0600240E RID: 9230 RVA: 0x000750A0 File Offset: 0x000732A0
		public HSSFPolygon(EscherContainerRecord spContainer, ObjRecord objRecord, TextObjectRecord _textObjectRecord) : base(spContainer, objRecord, _textObjectRecord)
		{
		}

		// Token: 0x0600240F RID: 9231 RVA: 0x000750AB File Offset: 0x000732AB
		public HSSFPolygon(EscherContainerRecord spContainer, ObjRecord objRecord) : base(spContainer, objRecord)
		{
		}

		// Token: 0x06002410 RID: 9232 RVA: 0x000750B5 File Offset: 0x000732B5
		public HSSFPolygon(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
		}

		// Token: 0x06002411 RID: 9233 RVA: 0x000750BF File Offset: 0x000732BF
		protected override TextObjectRecord CreateTextObjRecord()
		{
			return null;
		}

		// Token: 0x06002412 RID: 9234 RVA: 0x000750C4 File Offset: 0x000732C4
		protected override EscherContainerRecord CreateSpContainer()
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			EscherOptRecord escherOptRecord = new EscherOptRecord();
			EscherClientDataRecord escherClientDataRecord = new EscherClientDataRecord();
			escherContainerRecord.RecordId = -4092;
			escherContainerRecord.Options = 15;
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Options = 2;
			if (base.Parent == null)
			{
				escherSpRecord.Flags = 2560;
			}
			else
			{
				escherSpRecord.Flags = 2562;
			}
			escherOptRecord.RecordId = -4085;
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(4, false, false, 0));
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(322, false, false, 100));
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(323, false, false, 100));
			escherOptRecord.SetEscherProperty(new EscherShapePathProperty(324, 4));
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(383, false, false, 65537));
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(464, false, false, 0));
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(465, false, false, 0));
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(471, false, false, 0));
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(462, 0));
			escherOptRecord.SetEscherProperty(new EscherBoolProperty(511, 524296));
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(459, 9525));
			escherOptRecord.SetEscherProperty(new EscherRGBProperty(385, 134217737));
			escherOptRecord.SetEscherProperty(new EscherRGBProperty(448, 134217792));
			escherOptRecord.SetEscherProperty(new EscherBoolProperty(447, 1));
			escherOptRecord.SetEscherProperty(new EscherBoolProperty(959, 524288));
			EscherRecord escherAnchor = base.Anchor.GetEscherAnchor();
			escherClientDataRecord.RecordId = -4079;
			escherClientDataRecord.Options = 0;
			escherContainerRecord.AddChildRecord(escherSpRecord);
			escherContainerRecord.AddChildRecord(escherOptRecord);
			escherContainerRecord.AddChildRecord(escherAnchor);
			escherContainerRecord.AddChildRecord(escherClientDataRecord);
			return escherContainerRecord;
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x0007529C File Offset: 0x0007349C
		protected override ObjRecord CreateObjRecord()
		{
			ObjRecord objRecord = new ObjRecord();
			CommonObjectDataSubRecord commonObjectDataSubRecord = new CommonObjectDataSubRecord();
			commonObjectDataSubRecord.ObjectType = CommonObjectType.MicrosoftOfficeDrawing;
			commonObjectDataSubRecord.IsLocked = true;
			commonObjectDataSubRecord.IsPrintable = true;
			commonObjectDataSubRecord.IsAutoFill = true;
			commonObjectDataSubRecord.IsAutoline = true;
			EndSubRecord o = new EndSubRecord();
			objRecord.AddSubRecord(commonObjectDataSubRecord);
			objRecord.AddSubRecord(o);
			return objRecord;
		}

		// Token: 0x06002414 RID: 9236 RVA: 0x000752EE File Offset: 0x000734EE
		internal override void AfterRemove(HSSFPatriarch patriarch)
		{
			patriarch.GetBoundAggregate().RemoveShapeToObjRecord(base.GetEscherContainer().GetChildById(-4079));
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06002415 RID: 9237 RVA: 0x0007530C File Offset: 0x0007350C
		public int[] XPoints
		{
			get
			{
				EscherArrayProperty escherArrayProperty = (EscherArrayProperty)base.GetOptRecord().Lookup(325);
				if (escherArrayProperty == null)
				{
					return new int[0];
				}
				int[] array = new int[escherArrayProperty.NumberOfElementsInArray - 1];
				for (int i = 0; i < escherArrayProperty.NumberOfElementsInArray - 1; i++)
				{
					byte[] element = escherArrayProperty.GetElement(i);
					short @short = LittleEndian.GetShort(element, 0);
					array[i] = (int)@short;
				}
				return array;
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06002416 RID: 9238 RVA: 0x00075374 File Offset: 0x00073574
		public int[] YPoints
		{
			get
			{
				EscherArrayProperty escherArrayProperty = (EscherArrayProperty)base.GetOptRecord().Lookup(325);
				if (escherArrayProperty == null)
				{
					return new int[0];
				}
				int[] array = new int[escherArrayProperty.NumberOfElementsInArray - 1];
				for (int i = 0; i < escherArrayProperty.NumberOfElementsInArray - 1; i++)
				{
					byte[] element = escherArrayProperty.GetElement(i);
					short @short = LittleEndian.GetShort(element, 2);
					array[i] = (int)@short;
				}
				return array;
			}
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x000753DC File Offset: 0x000735DC
		public void SetPoints(int[] xPoints, int[] yPoints)
		{
			if (xPoints.Length != yPoints.Length)
			{
				HSSFPolygon.logger.Log(7, "xPoint.Length must be equal to yPoints.Length");
				return;
			}
			if (xPoints.Length == 0)
			{
				HSSFPolygon.logger.Log(7, "HSSFPolygon must have at least one point");
			}
			EscherArrayProperty escherArrayProperty = new EscherArrayProperty(325, false, new byte[0]);
			escherArrayProperty.NumberOfElementsInArray = xPoints.Length + 1;
			escherArrayProperty.NumberOfElementsInMemory = xPoints.Length + 1;
			escherArrayProperty.SizeOfElements = -16;
			byte[] array;
			for (int i = 0; i < xPoints.Length; i++)
			{
				array = new byte[4];
				LittleEndian.PutShort(array, 0, (short)xPoints[i]);
				LittleEndian.PutShort(array, 2, (short)yPoints[i]);
				escherArrayProperty.SetElement(i, array);
			}
			int index = xPoints.Length;
			array = new byte[4];
			LittleEndian.PutShort(array, 0, (short)xPoints[0]);
			LittleEndian.PutShort(array, 2, (short)yPoints[0]);
			escherArrayProperty.SetElement(index, array);
			base.SetPropertyValue(escherArrayProperty);
			EscherArrayProperty escherArrayProperty2 = new EscherArrayProperty(326, false, null);
			escherArrayProperty2.SizeOfElements = 2;
			escherArrayProperty2.NumberOfElementsInArray = xPoints.Length * 2 + 4;
			escherArrayProperty2.NumberOfElementsInMemory = xPoints.Length * 2 + 4;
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
			for (int j = 0; j < xPoints.Length; j++)
			{
				EscherArrayProperty escherArrayProperty3 = escherArrayProperty2;
				int index2 = 2 + j * 2;
				byte[] array2 = new byte[2];
				array2[0] = 1;
				escherArrayProperty3.SetElement(index2, array2);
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
			base.SetPropertyValue(escherArrayProperty2);
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x000755AD File Offset: 0x000737AD
		public void SetPolygonDrawArea(int width, int height)
		{
			base.SetPropertyValue(new EscherSimpleProperty(322, width));
			base.SetPropertyValue(new EscherSimpleProperty(323, height));
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06002419 RID: 9241 RVA: 0x000755D4 File Offset: 0x000737D4
		public int DrawAreaWidth
		{
			get
			{
				EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)base.GetOptRecord().Lookup(322);
				if (escherSimpleProperty != null)
				{
					return escherSimpleProperty.PropertyValue;
				}
				return 100;
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x0600241A RID: 9242 RVA: 0x00075604 File Offset: 0x00073804
		public int DrawAreaHeight
		{
			get
			{
				EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)base.GetOptRecord().Lookup(323);
				if (escherSimpleProperty != null)
				{
					return escherSimpleProperty.PropertyValue;
				}
				return 100;
			}
		}

		// Token: 0x0400126C RID: 4716
		private static POILogger logger = POILogFactory.GetLogger(typeof(HSSFPolygon));

		// Token: 0x0400126D RID: 4717
		public new static short OBJECT_TYPE_MICROSOFT_OFFICE_DRAWING = 30;
	}
}
