using System;
using System.Collections.Generic;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.POIFS.FileSystem;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200007C RID: 124
	public class HSSFShapeFactory
	{
		// Token: 0x06000310 RID: 784 RVA: 0x0000C38C File Offset: 0x0000A58C
		public static void CreateShapeTree(EscherContainerRecord container, EscherAggregate agg, HSSFShapeContainer out1, DirectoryNode root)
		{
			if (container.RecordId == -4093)
			{
				ObjRecord objRecord = null;
				EscherClientDataRecord escherClientDataRecord = (EscherClientDataRecord)((EscherContainerRecord)container.GetChild(0)).GetChildById(-4079);
				if (escherClientDataRecord != null)
				{
					objRecord = (ObjRecord)agg.GetShapeToObjMapping()[escherClientDataRecord];
				}
				HSSFShapeGroup hssfshapeGroup = new HSSFShapeGroup(container, objRecord);
				IList<EscherContainerRecord> childContainers = container.ChildContainers;
				for (int i = 0; i < childContainers.Count; i++)
				{
					EscherContainerRecord container2 = childContainers[i];
					if (i != 0)
					{
						HSSFShapeFactory.CreateShapeTree(container2, agg, hssfshapeGroup, root);
					}
				}
				out1.AddShape(hssfshapeGroup);
				return;
			}
			if (container.RecordId == -4092)
			{
				Dictionary<EscherRecord, Record> shapeToObjMapping = agg.GetShapeToObjMapping();
				ObjRecord objRecord2 = null;
				TextObjectRecord textObjectRecord = null;
				foreach (EscherRecord escherRecord in container.ChildRecords)
				{
					short recordId = escherRecord.RecordId;
					if (recordId != -4083)
					{
						if (recordId == -4079)
						{
							objRecord2 = (ObjRecord)shapeToObjMapping[escherRecord];
						}
					}
					else
					{
						textObjectRecord = (TextObjectRecord)shapeToObjMapping[escherRecord];
					}
				}
				if (HSSFShapeFactory.IsEmbeddedObject(objRecord2))
				{
					HSSFObjectData shape = new HSSFObjectData(container, objRecord2, root);
					out1.AddShape(shape);
					return;
				}
				CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)objRecord2.SubRecords[0];
				CommonObjectType objectType = commonObjectDataSubRecord.ObjectType;
				HSSFShape shape2;
				if (objectType <= CommonObjectType.Picture)
				{
					switch (objectType)
					{
					case CommonObjectType.Line:
						shape2 = new HSSFSimpleShape(container, objRecord2);
						goto IL_23C;
					case CommonObjectType.Rectangle:
						shape2 = new HSSFSimpleShape(container, objRecord2, textObjectRecord);
						goto IL_23C;
					default:
						switch (objectType)
						{
						case CommonObjectType.Text:
							shape2 = new HSSFTextbox(container, objRecord2, textObjectRecord);
							goto IL_23C;
						case CommonObjectType.Picture:
							shape2 = new HSSFPicture(container, objRecord2);
							goto IL_23C;
						}
						break;
					}
				}
				else
				{
					if (objectType == CommonObjectType.ComboBox)
					{
						shape2 = new HSSFCombobox(container, objRecord2);
						goto IL_23C;
					}
					if (objectType == CommonObjectType.Comment)
					{
						shape2 = new HSSFComment(container, objRecord2, textObjectRecord, agg.GetNoteRecordByObj(objRecord2));
						goto IL_23C;
					}
					if (objectType == CommonObjectType.MicrosoftOfficeDrawing)
					{
						EscherOptRecord escherOptRecord = (EscherOptRecord)container.GetChildById(-4085);
						EscherProperty escherProperty = escherOptRecord.Lookup(325);
						if (escherProperty != null)
						{
							shape2 = new HSSFPolygon(container, objRecord2, textObjectRecord);
							goto IL_23C;
						}
						shape2 = new HSSFSimpleShape(container, objRecord2, textObjectRecord);
						goto IL_23C;
					}
				}
				shape2 = new HSSFSimpleShape(container, objRecord2, textObjectRecord);
				IL_23C:
				out1.AddShape(shape2);
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000C5F0 File Offset: 0x0000A7F0
		private static bool IsEmbeddedObject(ObjRecord obj)
		{
			foreach (SubRecord subRecord in obj.SubRecords)
			{
				if (subRecord is EmbeddedObjectRefSubRecord)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000217 RID: 535
		private const short OBJECT_TYPE_LINE = 1;

		// Token: 0x04000218 RID: 536
		private const short OBJECT_TYPE_RECTANGLE = 2;

		// Token: 0x04000219 RID: 537
		private const short OBJECT_TYPE_OVAL = 3;

		// Token: 0x0400021A RID: 538
		private const short OBJECT_TYPE_ARC = 4;

		// Token: 0x0400021B RID: 539
		private const short OBJECT_TYPE_PICTURE = 8;
	}
}
