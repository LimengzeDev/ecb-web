using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x0200017F RID: 383
	[Obsolete]
	public class ComboboxShape : AbstractShape
	{
		// Token: 0x06000B84 RID: 2948 RVA: 0x0002C29C File Offset: 0x0002A49C
		public ComboboxShape(HSSFSimpleShape hssfShape, int shapeId)
		{
			this.spContainer = this.CreateSpContainer(hssfShape, shapeId);
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0002C2B4 File Offset: 0x0002A4B4
		private EscherContainerRecord CreateSpContainer(HSSFSimpleShape shape, int shapeId)
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			EscherOptRecord escherOptRecord = new EscherOptRecord();
			EscherClientDataRecord escherClientDataRecord = new EscherClientDataRecord();
			escherContainerRecord.RecordId = -4092;
			escherContainerRecord.Options = 15;
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Options = 3218;
			escherSpRecord.ShapeId = shapeId;
			escherSpRecord.Flags = 2560;
			escherOptRecord.RecordId = -4085;
			escherOptRecord.AddEscherProperty(new EscherBoolProperty(127, 17039620));
			escherOptRecord.AddEscherProperty(new EscherBoolProperty(191, 524296));
			escherOptRecord.AddEscherProperty(new EscherBoolProperty(511, 524288));
			escherOptRecord.AddEscherProperty(new EscherSimpleProperty(959, 131072));
			HSSFClientAnchor hssfclientAnchor = (HSSFClientAnchor)shape.Anchor;
			hssfclientAnchor.AnchorType = (AnchorType)1;
			EscherRecord record = this.CreateAnchor(hssfclientAnchor);
			escherClientDataRecord.RecordId = -4079;
			escherClientDataRecord.Options = 0;
			escherContainerRecord.AddChildRecord(escherSpRecord);
			escherContainerRecord.AddChildRecord(escherOptRecord);
			escherContainerRecord.AddChildRecord(record);
			escherContainerRecord.AddChildRecord(escherClientDataRecord);
			return escherContainerRecord;
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x0002C3BF File Offset: 0x0002A5BF
		public override EscherContainerRecord SpContainer
		{
			get
			{
				return this.spContainer;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x0002C3C7 File Offset: 0x0002A5C7
		public override ObjRecord ObjRecord
		{
			get
			{
				return this.objRecord;
			}
		}

		// Token: 0x040007B1 RID: 1969
		private EscherContainerRecord spContainer;

		// Token: 0x040007B2 RID: 1970
		private ObjRecord objRecord;
	}
}
