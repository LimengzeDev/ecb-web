using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x020001BB RID: 443
	public class TextboxShape : AbstractShape
	{
		// Token: 0x060010EC RID: 4332 RVA: 0x0002CEEC File Offset: 0x0002B0EC
		public TextboxShape(HSSFTextbox hssfShape, int shapeId)
		{
			this.spContainer = this.CreateSpContainer(hssfShape, shapeId);
			this.objRecord = this.CreateObjRecord(hssfShape, shapeId);
			this.textObjectRecord = this.CreateTextObjectRecord(hssfShape, shapeId);
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x0002CF20 File Offset: 0x0002B120
		private ObjRecord CreateObjRecord(HSSFTextbox hssfShape, int shapeId)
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

		// Token: 0x060010EE RID: 4334 RVA: 0x0002CF88 File Offset: 0x0002B188
		private EscherContainerRecord CreateSpContainer(HSSFTextbox hssfShape, int shapeId)
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			EscherOptRecord escherOptRecord = new EscherOptRecord();
			EscherRecord record = new EscherClientAnchorRecord();
			EscherClientDataRecord escherClientDataRecord = new EscherClientDataRecord();
			this.escherTextbox = new EscherTextboxRecord();
			escherContainerRecord.RecordId = -4092;
			escherContainerRecord.Options = 15;
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Options = (short)((int)EscherAggregate.ST_TEXTBOX << 4 | 2);
			escherSpRecord.ShapeId = shapeId;
			escherSpRecord.Flags = 2560;
			escherOptRecord.RecordId = -4085;
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(128, 0));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(129, hssfShape.MarginLeft));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(131, hssfShape.MarginRight));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(132, hssfShape.MarginBottom));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(130, hssfShape.MarginTop));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(133, 0));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(135, 0));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(959, 524288));
			this.AddStandardOptions(hssfShape, escherOptRecord);
			HSSFAnchor anchor = hssfShape.Anchor;
			record = this.CreateAnchor(anchor);
			escherClientDataRecord.RecordId = -4079;
			escherClientDataRecord.Options = 0;
			this.escherTextbox.RecordId = EscherTextboxRecord.RECORD_ID;
			this.escherTextbox.Options = 0;
			escherContainerRecord.AddChildRecord(escherSpRecord);
			escherContainerRecord.AddChildRecord(escherOptRecord);
			escherContainerRecord.AddChildRecord(record);
			escherContainerRecord.AddChildRecord(escherClientDataRecord);
			escherContainerRecord.AddChildRecord(this.escherTextbox);
			return escherContainerRecord;
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x0002D124 File Offset: 0x0002B324
		private TextObjectRecord CreateTextObjectRecord(HSSFTextbox hssfShape, int shapeId)
		{
			TextObjectRecord textObjectRecord = new TextObjectRecord();
			textObjectRecord.HorizontalTextAlignment = (int)hssfShape.HorizontalAlignment;
			textObjectRecord.VerticalTextAlignment = (int)hssfShape.VerticalAlignment;
			textObjectRecord.IsTextLocked = true;
			textObjectRecord.TextOrientation = 0;
			int numFormattingRuns = hssfShape.String.NumFormattingRuns;
			textObjectRecord.Str = hssfShape.String;
			return textObjectRecord;
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x0002D178 File Offset: 0x0002B378
		public override EscherContainerRecord SpContainer
		{
			get
			{
				return this.spContainer;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0002D180 File Offset: 0x0002B380
		public override ObjRecord ObjRecord
		{
			get
			{
				return this.objRecord;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x0002D188 File Offset: 0x0002B388
		public TextObjectRecord TextObjectRecord
		{
			get
			{
				return this.textObjectRecord;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0002D190 File Offset: 0x0002B390
		public EscherRecord EscherTextbox
		{
			get
			{
				return this.escherTextbox;
			}
		}

		// Token: 0x0400075C RID: 1884
		private EscherContainerRecord spContainer;

		// Token: 0x0400075D RID: 1885
		private TextObjectRecord textObjectRecord;

		// Token: 0x0400075E RID: 1886
		private ObjRecord objRecord;

		// Token: 0x0400075F RID: 1887
		private EscherTextboxRecord escherTextbox;
	}
}
