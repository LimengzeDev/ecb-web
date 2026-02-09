using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000180 RID: 384
	[Obsolete]
	public class TextboxShape : AbstractShape
	{
		// Token: 0x06000B88 RID: 2952 RVA: 0x0002C3CF File Offset: 0x0002A5CF
		public TextboxShape(HSSFTextbox hssfShape, int shapeId)
		{
			this.spContainer = this.CreateSpContainer(hssfShape, shapeId);
			this.objRecord = this.CreateObjRecord(hssfShape, shapeId);
			this.textObjectRecord = this.CreateTextObjectRecord(hssfShape, shapeId);
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0002C404 File Offset: 0x0002A604
		private ObjRecord CreateObjRecord(HSSFTextbox hssfShape, int shapeId)
		{
			ObjRecord objRecord = new ObjRecord();
			CommonObjectDataSubRecord commonObjectDataSubRecord = new CommonObjectDataSubRecord();
			commonObjectDataSubRecord.ObjectType = (CommonObjectType)((HSSFSimpleShape)hssfShape).ShapeType;
			commonObjectDataSubRecord.ObjectId = this.GetCmoObjectId(shapeId);
			commonObjectDataSubRecord.IsLocked = true;
			commonObjectDataSubRecord.IsPrintable = true;
			commonObjectDataSubRecord.IsAutoFill = true;
			commonObjectDataSubRecord.IsAutoline = true;
			EndSubRecord o = new EndSubRecord();
			objRecord.AddSubRecord(commonObjectDataSubRecord);
			objRecord.AddSubRecord(o);
			return objRecord;
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0002C470 File Offset: 0x0002A670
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
			escherSpRecord.Options = 3234;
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
			this.escherTextbox.RecordId = -4083;
			this.escherTextbox.Options = 0;
			escherContainerRecord.AddChildRecord(escherSpRecord);
			escherContainerRecord.AddChildRecord(escherOptRecord);
			escherContainerRecord.AddChildRecord(record);
			escherContainerRecord.AddChildRecord(escherClientDataRecord);
			escherContainerRecord.AddChildRecord(this.escherTextbox);
			return escherContainerRecord;
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0002C608 File Offset: 0x0002A808
		private TextObjectRecord CreateTextObjectRecord(HSSFTextbox hssfShape, int shapeId)
		{
			TextObjectRecord textObjectRecord = new TextObjectRecord();
			textObjectRecord.HorizontalTextAlignment = hssfShape.HorizontalAlignment;
			textObjectRecord.VerticalTextAlignment = hssfShape.VerticalAlignment;
			textObjectRecord.IsTextLocked = true;
			textObjectRecord.TextOrientation = TextOrientation.None;
			int numFormattingRuns = hssfShape.String.NumFormattingRuns;
			textObjectRecord.Str = hssfShape.String;
			return textObjectRecord;
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x0002C65C File Offset: 0x0002A85C
		public override EscherContainerRecord SpContainer
		{
			get
			{
				return this.spContainer;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x0002C664 File Offset: 0x0002A864
		public override ObjRecord ObjRecord
		{
			get
			{
				return this.objRecord;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x0002C66C File Offset: 0x0002A86C
		public TextObjectRecord TextObjectRecord
		{
			get
			{
				return this.textObjectRecord;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x0002C674 File Offset: 0x0002A874
		public EscherRecord EscherTextbox
		{
			get
			{
				return this.escherTextbox;
			}
		}

		// Token: 0x040007B3 RID: 1971
		private EscherContainerRecord spContainer;

		// Token: 0x040007B4 RID: 1972
		private TextObjectRecord textObjectRecord;

		// Token: 0x040007B5 RID: 1973
		private ObjRecord objRecord;

		// Token: 0x040007B6 RID: 1974
		private EscherTextboxRecord escherTextbox;
	}
}
