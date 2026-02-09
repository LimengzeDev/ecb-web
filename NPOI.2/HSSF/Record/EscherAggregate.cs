using System;
using System.Collections;
using System.Text;
using NPOI.DDF;
using NPOI.HSSF.Model;
using NPOI.HSSF.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003FA RID: 1018
	public class EscherAggregate : AbstractEscherHolderRecord
	{
		// Token: 0x0600248D RID: 9357 RVA: 0x0006DA37 File Offset: 0x0006BC37
		public EscherAggregate(DrawingManager2 drawingManager)
		{
			this.drawingManager = drawingManager;
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x0600248E RID: 9358 RVA: 0x0006DA5C File Offset: 0x0006BC5C
		public override short Sid
		{
			get
			{
				return 9876;
			}
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x0006DA63 File Offset: 0x0006BC63
		public IList Children(byte[] data, short size, int offset)
		{
			throw new InvalidOperationException("Should not reach here");
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x0006DA70 File Offset: 0x0006BC70
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[').Append(this.RecordName).Append(']' + newLine);
			foreach (object obj in base.EscherRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				stringBuilder.Append(escherRecord.ToString());
			}
			stringBuilder.Append("[/").Append(this.RecordName).Append(']' + newLine);
			return stringBuilder.ToString();
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x0006DB10 File Offset: 0x0006BD10
		public static EscherAggregate CreateAggregate(IList records, int locFirstDrawingRecord, DrawingManager2 drawingManager)
		{
			IList list = new ArrayList();
			EscherRecordFactory escherRecordFactory = new EscherAggregate.CustomEscherRecordFactory(ref list);
			EscherAggregate escherAggregate = new EscherAggregate(drawingManager);
			int num = locFirstDrawingRecord;
			int num2 = 0;
			while (num + 1 < records.Count && EscherAggregate.GetSid(records, num) == 236 && EscherAggregate.IsObjectRecord(records, num + 1))
			{
				num2 += ((DrawingRecord)records[num]).Data.Length;
				num += 2;
			}
			byte[] array = new byte[num2];
			int num3 = 0;
			num = locFirstDrawingRecord;
			while (num + 1 < records.Count && EscherAggregate.GetSid(records, num) == 236 && EscherAggregate.IsObjectRecord(records, num + 1))
			{
				DrawingRecord drawingRecord = (DrawingRecord)records[num];
				Array.Copy(drawingRecord.Data, 0, array, num3, drawingRecord.Data.Length);
				num3 += drawingRecord.Data.Length;
				num += 2;
			}
			int num4;
			for (int i = 0; i < num2; i += num4)
			{
				EscherRecord escherRecord = escherRecordFactory.CreateRecord(array, i);
				num4 = escherRecord.FillFields(array, i, escherRecordFactory);
				escherAggregate.AddEscherRecord(escherRecord);
			}
			num = locFirstDrawingRecord;
			int num5 = 0;
			escherAggregate.shapeToObj = new Hashtable();
			while (num + 1 < records.Count && EscherAggregate.GetSid(records, num) == 236 && EscherAggregate.IsObjectRecord(records, num + 1))
			{
				Record value = (Record)records[num + 1];
				escherAggregate.shapeToObj[list[num5++]] = value;
				num += 2;
			}
			return escherAggregate;
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x0006DC84 File Offset: 0x0006BE84
		public override int Serialize(int offset, byte[] data)
		{
			this.ConvertUserModelToRecords();
			IList escherRecords = base.EscherRecords;
			int escherRecordSize = this.GetEscherRecordSize(escherRecords);
			byte[] array = new byte[escherRecordSize];
			this.spEndingOffsets = new ArrayList();
			this.shapes = new ArrayList();
			int num = 0;
			foreach (object obj in escherRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				num += escherRecord.Serialize(num, array, new SerializationListener(ref this.spEndingOffsets, ref this.shapes));
			}
			this.shapes.Insert(0, null);
			this.spEndingOffsets.Insert(0, null);
			num = offset;
			for (int i = 1; i < this.shapes.Count; i++)
			{
				int num2 = (int)this.spEndingOffsets[i] - 1;
				int num3;
				if (i == 1)
				{
					num3 = 0;
				}
				else
				{
					num3 = (int)this.spEndingOffsets[i - 1];
				}
				DrawingRecord drawingRecord = new DrawingRecord();
				byte[] array2 = new byte[num2 - num3 + 1];
				Array.Copy(array, num3, array2, 0, array2.Length);
				drawingRecord.Data = array2;
				int num4 = drawingRecord.Serialize(num, data);
				num += num4;
				Record record = (Record)this.shapeToObj[this.shapes[i]];
				num4 = record.Serialize(num, data);
				num += num4;
			}
			for (int j = 0; j < this.tailRec.Count; j++)
			{
				Record record2 = (Record)this.tailRec[j];
				num += record2.Serialize(num, data);
			}
			int num5 = num - offset;
			if (num5 != this.RecordSize)
			{
				throw new RecordFormatException(num5 + " bytes written but RecordSize reports " + this.RecordSize);
			}
			return num5;
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x0006DE50 File Offset: 0x0006C050
		private int GetEscherRecordSize(IList records)
		{
			int num = 0;
			foreach (object obj in records)
			{
				num += ((EscherRecord)obj).RecordSize;
			}
			return num;
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06002494 RID: 9364 RVA: 0x0006DE84 File Offset: 0x0006C084
		public override int RecordSize
		{
			get
			{
				this.ConvertUserModelToRecords();
				IList escherRecords = base.EscherRecords;
				int escherRecordSize = this.GetEscherRecordSize(escherRecords);
				int num = escherRecordSize + this.shapeToObj.Count * 4;
				int num2 = 0;
				foreach (object obj in this.shapeToObj.Values)
				{
					Record record = (Record)obj;
					num2 += record.RecordSize;
				}
				int num3 = 0;
				foreach (object obj2 in this.tailRec)
				{
					Record record2 = (Record)obj2;
					num3 += record2.RecordSize;
				}
				return num + num2 + num3;
			}
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x0006DF28 File Offset: 0x0006C128
		public object AssoicateShapeToObjRecord(EscherRecord r, Record objRecord)
		{
			this.shapeToObj[r] = objRecord;
			return objRecord;
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06002496 RID: 9366 RVA: 0x0006DF45 File Offset: 0x0006C145
		// (set) Token: 0x06002497 RID: 9367 RVA: 0x0006DF4D File Offset: 0x0006C14D
		public HSSFPatriarch Patriarch
		{
			get
			{
				return this.patriarch;
			}
			set
			{
				this.patriarch = value;
			}
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x0006DF58 File Offset: 0x0006C158
		public void ConvertRecordsToUserModel()
		{
			if (this.patriarch == null)
			{
				throw new InvalidOperationException("Must call SetPatriarch() first");
			}
			EscherContainerRecord escherContainerRecord = base.GetEscherContainer();
			if (escherContainerRecord == null)
			{
				return;
			}
			escherContainerRecord = (EscherContainerRecord)escherContainerRecord.ChildContainers[0];
			IList childContainers = escherContainerRecord.ChildContainers;
			if (childContainers.Count == 0)
			{
				throw new InvalidOperationException("No child escher containers at the point that should hold the patriach data, and one container per top level shape!");
			}
			EscherContainerRecord escherContainerRecord2 = (EscherContainerRecord)childContainers[0];
			EscherSpgrRecord escherSpgrRecord = null;
			foreach (object obj in escherContainerRecord2.ChildRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				if (escherRecord is EscherSpgrRecord)
				{
					escherSpgrRecord = (EscherSpgrRecord)escherRecord;
					break;
				}
			}
			if (escherSpgrRecord != null)
			{
				this.patriarch.SetCoordinates(escherSpgrRecord.RectX1, escherSpgrRecord.RectY1, escherSpgrRecord.RectX2, escherSpgrRecord.RectY2);
			}
			for (int i = 1; i < childContainers.Count; i++)
			{
				EscherContainerRecord escherContainerRecord3 = (EscherContainerRecord)childContainers[i];
				if (escherContainerRecord3.ChildRecords.Count == 1 && escherContainerRecord3.ChildContainers.Count == 1)
				{
					HSSFShapeGroup hssfshapeGroup = new HSSFShapeGroup(null, new HSSFClientAnchor());
					this.patriarch.Children.Add(hssfshapeGroup);
					EscherContainerRecord shapeContainer = (EscherContainerRecord)escherContainerRecord3.GetChild(0);
					this.ConvertRecordsToUserModel(shapeContainer, hssfshapeGroup);
				}
				else if (escherContainerRecord3.HasChildOfType(-4083))
				{
					HSSFTextbox hssftextbox = new HSSFTextbox(null, new HSSFClientAnchor());
					this.patriarch.Children.Add(hssftextbox);
					this.ConvertRecordsToUserModel(escherContainerRecord3, hssftextbox);
				}
				else if (!escherContainerRecord3.HasChildOfType(-4079))
				{
					this.ConvertRecordsToUserModel(escherContainerRecord3, this.patriarch);
				}
			}
			this.drawingManager.GetDgg().FileIdClusters = new EscherDggRecord.FileIdCluster[0];
			EscherAggregate.log.Log(POILogger.WARN, "Not Processing objects into Patriarch!");
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x0006E120 File Offset: 0x0006C320
		private void ConvertRecordsToUserModel(EscherContainerRecord shapeContainer, object model)
		{
			foreach (object obj in shapeContainer.ChildRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				if (escherRecord is EscherSpgrRecord)
				{
					EscherSpgrRecord escherSpgrRecord = (EscherSpgrRecord)escherRecord;
					if (!(model is HSSFShapeGroup))
					{
						throw new InvalidOperationException("Got top level anchor but not Processing a Group");
					}
					HSSFShapeGroup hssfshapeGroup = (HSSFShapeGroup)model;
					hssfshapeGroup.SetCoordinates(escherSpgrRecord.RectX1, escherSpgrRecord.RectY1, escherSpgrRecord.RectX2, escherSpgrRecord.RectY2);
				}
				else if (escherRecord is EscherClientAnchorRecord)
				{
					EscherClientAnchorRecord escherClientAnchorRecord = (EscherClientAnchorRecord)escherRecord;
					if (!(model is HSSFShape))
					{
						throw new InvalidOperationException("Got top level anchor but not Processing a Group or shape");
					}
					HSSFShape hssfshape = (HSSFShape)model;
					hssfshape.Anchor.Dx1 = (int)escherClientAnchorRecord.Dx1;
					hssfshape.Anchor.Dx2 = (int)escherClientAnchorRecord.Dx2;
					hssfshape.Anchor.Dy1 = (int)escherClientAnchorRecord.Dy1;
					hssfshape.Anchor.Dy2 = (int)escherClientAnchorRecord.Dy2;
				}
				else if (escherRecord is EscherTextboxRecord)
				{
					EscherTextboxRecord escherTextboxRecord = (EscherTextboxRecord)escherRecord;
				}
				else if (!(escherRecord is EscherSpRecord))
				{
					EscherOptRecord escherOptRecord = escherRecord as EscherOptRecord;
				}
			}
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x0006E23A File Offset: 0x0006C43A
		public void Clear()
		{
			base.ClearEscherRecords();
			this.shapeToObj.Clear();
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x0600249B RID: 9371 RVA: 0x0006E24D File Offset: 0x0006C44D
		protected override string RecordName
		{
			get
			{
				return "ESCHERAGGREGATE";
			}
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x0006E254 File Offset: 0x0006C454
		private static bool IsObjectRecord(IList records, int loc)
		{
			return EscherAggregate.GetSid(records, loc) == 93 || EscherAggregate.GetSid(records, loc) == 438;
		}

		// Token: 0x0600249D RID: 9373 RVA: 0x0006E274 File Offset: 0x0006C474
		private void ConvertUserModelToRecords()
		{
			if (this.patriarch != null)
			{
				this.shapeToObj.Clear();
				this.tailRec.Clear();
				base.ClearEscherRecords();
				if (this.patriarch.Children.Count != 0)
				{
					this.ConvertPatriarch(this.patriarch);
					EscherContainerRecord escherContainerRecord = (EscherContainerRecord)base.GetEscherRecord(0);
					EscherContainerRecord escherParent = null;
					for (int i = 0; i < escherContainerRecord.ChildRecords.Count; i++)
					{
						if (escherContainerRecord.GetChild(i).RecordId == -4093)
						{
							escherParent = (EscherContainerRecord)escherContainerRecord.GetChild(i);
						}
					}
					this.ConvertShapes(this.patriarch, escherParent, this.shapeToObj);
					this.patriarch = null;
				}
			}
		}

		// Token: 0x0600249E RID: 9374 RVA: 0x0006E328 File Offset: 0x0006C528
		private void ConvertShapes(HSSFShapeContainer parent, EscherContainerRecord escherParent, Hashtable shapeToObj)
		{
			if (escherParent == null)
			{
				throw new ArgumentException("Parent record required");
			}
			IList children = parent.Children;
			foreach (object obj in children)
			{
				HSSFShape hssfshape = (HSSFShape)obj;
				if (hssfshape is HSSFShapeGroup)
				{
					this.ConvertGroup((HSSFShapeGroup)hssfshape, escherParent, shapeToObj);
				}
				else
				{
					AbstractShape abstractShape = AbstractShape.CreateShape(hssfshape, this.drawingManager.AllocateShapeId(this.drawingGroupId));
					shapeToObj[this.FindClientData(abstractShape.SpContainer)] = abstractShape.ObjRecord;
					if (abstractShape is TextboxShape)
					{
						EscherRecord escherTextbox = ((TextboxShape)abstractShape).EscherTextbox;
						shapeToObj[escherTextbox] = ((TextboxShape)abstractShape).TextObjectRecord;
						if (abstractShape is CommentShape)
						{
							CommentShape commentShape = (CommentShape)abstractShape;
							this.tailRec.Add(commentShape.NoteRecord);
						}
					}
					escherParent.AddChildRecord(abstractShape.SpContainer);
				}
			}
		}

		// Token: 0x0600249F RID: 9375 RVA: 0x0006E410 File Offset: 0x0006C610
		private void ConvertGroup(HSSFShapeGroup shape, EscherContainerRecord escherParent, Hashtable shapeToObj)
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherContainerRecord escherContainerRecord2 = new EscherContainerRecord();
			EscherSpgrRecord escherSpgrRecord = new EscherSpgrRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			EscherOptRecord escherOptRecord = new EscherOptRecord();
			EscherClientDataRecord escherClientDataRecord = new EscherClientDataRecord();
			escherContainerRecord.RecordId = -4093;
			escherContainerRecord.Options = 15;
			escherContainerRecord2.RecordId = -4092;
			escherContainerRecord2.Options = 15;
			escherSpgrRecord.RecordId = -4087;
			escherSpgrRecord.Options = 1;
			escherSpgrRecord.RectX1 = shape.X1;
			escherSpgrRecord.RectY1 = shape.Y1;
			escherSpgrRecord.RectX2 = shape.X2;
			escherSpgrRecord.RectY2 = shape.Y2;
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Options = 2;
			int num = this.drawingManager.AllocateShapeId(this.drawingGroupId);
			escherSpRecord.ShapeId = num;
			if (shape.Anchor is HSSFClientAnchor)
			{
				escherSpRecord.Flags = 513;
			}
			else
			{
				escherSpRecord.Flags = 515;
			}
			escherOptRecord.RecordId = -4085;
			escherOptRecord.Options = 35;
			escherOptRecord.AddEscherProperty(new EscherBoolProperty(127, 262148));
			escherOptRecord.AddEscherProperty(new EscherBoolProperty(959, 524288));
			EscherRecord record = ConvertAnchor.CreateAnchor(shape.Anchor);
			escherClientDataRecord.RecordId = -4079;
			escherClientDataRecord.Options = 0;
			escherContainerRecord.AddChildRecord(escherContainerRecord2);
			escherContainerRecord2.AddChildRecord(escherSpgrRecord);
			escherContainerRecord2.AddChildRecord(escherSpRecord);
			escherContainerRecord2.AddChildRecord(escherOptRecord);
			escherContainerRecord2.AddChildRecord(record);
			escherContainerRecord2.AddChildRecord(escherClientDataRecord);
			ObjRecord objRecord = new ObjRecord();
			CommonObjectDataSubRecord commonObjectDataSubRecord = new CommonObjectDataSubRecord();
			commonObjectDataSubRecord.ObjectType = CommonObjectType.GROUP;
			commonObjectDataSubRecord.ObjectId = (short)num;
			commonObjectDataSubRecord.IsLocked = true;
			commonObjectDataSubRecord.IsPrintable = true;
			commonObjectDataSubRecord.IsAutoFill = true;
			commonObjectDataSubRecord.IsAutoline = true;
			GroupMarkerSubRecord o = new GroupMarkerSubRecord();
			EndSubRecord o2 = new EndSubRecord();
			objRecord.AddSubRecord(commonObjectDataSubRecord);
			objRecord.AddSubRecord(o);
			objRecord.AddSubRecord(o2);
			shapeToObj[escherClientDataRecord] = objRecord;
			escherParent.AddChildRecord(escherContainerRecord);
			this.ConvertShapes(shape, escherContainerRecord, shapeToObj);
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x0006E60C File Offset: 0x0006C80C
		private EscherRecord FindClientData(EscherContainerRecord spContainer)
		{
			foreach (object obj in spContainer.ChildRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				if (escherRecord.RecordId == -4079)
				{
					return escherRecord;
				}
			}
			throw new ArgumentException("Can not Find client data record");
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x0006E654 File Offset: 0x0006C854
		private void ConvertPatriarch(HSSFPatriarch patriarch)
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherContainerRecord escherContainerRecord2 = new EscherContainerRecord();
			EscherContainerRecord escherContainerRecord3 = new EscherContainerRecord();
			EscherSpgrRecord escherSpgrRecord = new EscherSpgrRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			escherContainerRecord.RecordId = -4094;
			escherContainerRecord.Options = 15;
			EscherDgRecord escherDgRecord = this.drawingManager.CreateDgRecord();
			this.drawingGroupId = escherDgRecord.DrawingGroupId;
			escherContainerRecord2.RecordId = -4093;
			escherContainerRecord2.Options = 15;
			escherContainerRecord3.RecordId = -4092;
			escherContainerRecord3.Options = 15;
			escherSpgrRecord.RecordId = -4087;
			escherSpgrRecord.Options = 1;
			escherSpgrRecord.RectX1 = patriarch.X1;
			escherSpgrRecord.RectY1 = patriarch.Y1;
			escherSpgrRecord.RectX2 = patriarch.X2;
			escherSpgrRecord.RectY2 = patriarch.Y2;
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Options = 2;
			escherSpRecord.ShapeId = this.drawingManager.AllocateShapeId(escherDgRecord.DrawingGroupId);
			escherSpRecord.Flags = 5;
			escherContainerRecord.AddChildRecord(escherDgRecord);
			escherContainerRecord.AddChildRecord(escherContainerRecord2);
			escherContainerRecord2.AddChildRecord(escherContainerRecord3);
			escherContainerRecord3.AddChildRecord(escherSpgrRecord);
			escherContainerRecord3.AddChildRecord(escherSpRecord);
			base.AddEscherRecord(escherContainerRecord);
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x0006E77B File Offset: 0x0006C97B
		private static short GetSid(IList records, int loc)
		{
			return ((Record)records[loc]).Sid;
		}

		// Token: 0x04001156 RID: 4438
		public const short sid = 9876;

		// Token: 0x04001157 RID: 4439
		private static POILogger log = POILogFactory.GetLogger(typeof(EscherAggregate));

		// Token: 0x04001158 RID: 4440
		public static short ST_MIN = 0;

		// Token: 0x04001159 RID: 4441
		public static short ST_NOT_PRIMATIVE = EscherAggregate.ST_MIN;

		// Token: 0x0400115A RID: 4442
		public static short ST_RECTANGLE = 1;

		// Token: 0x0400115B RID: 4443
		public static short ST_ROUNDRECTANGLE = 2;

		// Token: 0x0400115C RID: 4444
		public static short ST_ELLIPSE = 3;

		// Token: 0x0400115D RID: 4445
		public static short ST_DIAMOND = 4;

		// Token: 0x0400115E RID: 4446
		public static short ST_ISOCELESTRIANGLE = 5;

		// Token: 0x0400115F RID: 4447
		public static short ST_RIGHTTRIANGLE = 6;

		// Token: 0x04001160 RID: 4448
		public static short ST_PARALLELOGRAM = 7;

		// Token: 0x04001161 RID: 4449
		public static short ST_TRAPEZOID = 8;

		// Token: 0x04001162 RID: 4450
		public static short ST_HEXAGON = 9;

		// Token: 0x04001163 RID: 4451
		public static short ST_OCTAGON = 10;

		// Token: 0x04001164 RID: 4452
		public static short ST_PLUS = 11;

		// Token: 0x04001165 RID: 4453
		public static short ST_STAR = 12;

		// Token: 0x04001166 RID: 4454
		public static short ST_ARROW = 13;

		// Token: 0x04001167 RID: 4455
		public static short ST_THICKARROW = 14;

		// Token: 0x04001168 RID: 4456
		public static short ST_HOMEPLATE = 15;

		// Token: 0x04001169 RID: 4457
		public static short ST_CUBE = 16;

		// Token: 0x0400116A RID: 4458
		public static short ST_BALLOON = 17;

		// Token: 0x0400116B RID: 4459
		public static short ST_SEAL = 18;

		// Token: 0x0400116C RID: 4460
		public static short ST_ARC = 19;

		// Token: 0x0400116D RID: 4461
		public static short ST_LINE = 20;

		// Token: 0x0400116E RID: 4462
		public static short ST_PLAQUE = 21;

		// Token: 0x0400116F RID: 4463
		public static short ST_CAN = 22;

		// Token: 0x04001170 RID: 4464
		public static short ST_DONUT = 23;

		// Token: 0x04001171 RID: 4465
		public static short ST_TEXTSIMPLE = 24;

		// Token: 0x04001172 RID: 4466
		public static short ST_TEXTOCTAGON = 25;

		// Token: 0x04001173 RID: 4467
		public static short ST_TEXTHEXAGON = 26;

		// Token: 0x04001174 RID: 4468
		public static short ST_TEXTCURVE = 27;

		// Token: 0x04001175 RID: 4469
		public static short ST_TEXTWAVE = 28;

		// Token: 0x04001176 RID: 4470
		public static short ST_TEXTRING = 29;

		// Token: 0x04001177 RID: 4471
		public static short ST_TEXTONCURVE = 30;

		// Token: 0x04001178 RID: 4472
		public static short ST_TEXTONRING = 31;

		// Token: 0x04001179 RID: 4473
		public static short ST_STRAIGHTCONNECTOR1 = 32;

		// Token: 0x0400117A RID: 4474
		public static short ST_BENTCONNECTOR2 = 33;

		// Token: 0x0400117B RID: 4475
		public static short ST_BENTCONNECTOR3 = 34;

		// Token: 0x0400117C RID: 4476
		public static short ST_BENTCONNECTOR4 = 35;

		// Token: 0x0400117D RID: 4477
		public static short ST_BENTCONNECTOR5 = 36;

		// Token: 0x0400117E RID: 4478
		public static short ST_CURVEDCONNECTOR2 = 37;

		// Token: 0x0400117F RID: 4479
		public static short ST_CURVEDCONNECTOR3 = 38;

		// Token: 0x04001180 RID: 4480
		public static short ST_CURVEDCONNECTOR4 = 39;

		// Token: 0x04001181 RID: 4481
		public static short ST_CURVEDCONNECTOR5 = 40;

		// Token: 0x04001182 RID: 4482
		public static short ST_CALLOUT1 = 41;

		// Token: 0x04001183 RID: 4483
		public static short ST_CALLOUT2 = 42;

		// Token: 0x04001184 RID: 4484
		public static short ST_CALLOUT3 = 43;

		// Token: 0x04001185 RID: 4485
		public static short ST_ACCENTCALLOUT1 = 44;

		// Token: 0x04001186 RID: 4486
		public static short ST_ACCENTCALLOUT2 = 45;

		// Token: 0x04001187 RID: 4487
		public static short ST_ACCENTCALLOUT3 = 46;

		// Token: 0x04001188 RID: 4488
		public static short ST_BORDERCALLOUT1 = 47;

		// Token: 0x04001189 RID: 4489
		public static short ST_BORDERCALLOUT2 = 48;

		// Token: 0x0400118A RID: 4490
		public static short ST_BORDERCALLOUT3 = 49;

		// Token: 0x0400118B RID: 4491
		public static short ST_ACCENTBORDERCALLOUT1 = 50;

		// Token: 0x0400118C RID: 4492
		public static short ST_ACCENTBORDERCALLOUT2 = 51;

		// Token: 0x0400118D RID: 4493
		public static short ST_ACCENTBORDERCALLOUT3 = 52;

		// Token: 0x0400118E RID: 4494
		public static short ST_RIBBON = 53;

		// Token: 0x0400118F RID: 4495
		public static short ST_RIBBON2 = 54;

		// Token: 0x04001190 RID: 4496
		public static short ST_CHEVRON = 55;

		// Token: 0x04001191 RID: 4497
		public static short ST_PENTAGON = 56;

		// Token: 0x04001192 RID: 4498
		public static short ST_NOSMOKING = 57;

		// Token: 0x04001193 RID: 4499
		public static short ST_SEAL8 = 58;

		// Token: 0x04001194 RID: 4500
		public static short ST_SEAL16 = 59;

		// Token: 0x04001195 RID: 4501
		public static short ST_SEAL32 = 60;

		// Token: 0x04001196 RID: 4502
		public static short ST_WEDGERECTCALLOUT = 61;

		// Token: 0x04001197 RID: 4503
		public static short ST_WEDGERRECTCALLOUT = 62;

		// Token: 0x04001198 RID: 4504
		public static short ST_WEDGEELLIPSECALLOUT = 63;

		// Token: 0x04001199 RID: 4505
		public static short ST_WAVE = 64;

		// Token: 0x0400119A RID: 4506
		public static short ST_FOLDEDCORNER = 65;

		// Token: 0x0400119B RID: 4507
		public static short ST_LEFTARROW = 66;

		// Token: 0x0400119C RID: 4508
		public static short ST_DOWNARROW = 67;

		// Token: 0x0400119D RID: 4509
		public static short ST_UPARROW = 68;

		// Token: 0x0400119E RID: 4510
		public static short ST_LEFTRIGHTARROW = 69;

		// Token: 0x0400119F RID: 4511
		public static short ST_UPDOWNARROW = 70;

		// Token: 0x040011A0 RID: 4512
		public static short ST_IRREGULARSEAL1 = 71;

		// Token: 0x040011A1 RID: 4513
		public static short ST_IRREGULARSEAL2 = 72;

		// Token: 0x040011A2 RID: 4514
		public static short ST_LIGHTNINGBOLT = 73;

		// Token: 0x040011A3 RID: 4515
		public static short ST_HEART = 74;

		// Token: 0x040011A4 RID: 4516
		public static short ST_PICTUREFRAME = 75;

		// Token: 0x040011A5 RID: 4517
		public static short ST_QUADARROW = 76;

		// Token: 0x040011A6 RID: 4518
		public static short ST_LEFTARROWCALLOUT = 77;

		// Token: 0x040011A7 RID: 4519
		public static short ST_RIGHTARROWCALLOUT = 78;

		// Token: 0x040011A8 RID: 4520
		public static short ST_UPARROWCALLOUT = 79;

		// Token: 0x040011A9 RID: 4521
		public static short ST_DOWNARROWCALLOUT = 80;

		// Token: 0x040011AA RID: 4522
		public static short ST_LEFTRIGHTARROWCALLOUT = 81;

		// Token: 0x040011AB RID: 4523
		public static short ST_UPDOWNARROWCALLOUT = 82;

		// Token: 0x040011AC RID: 4524
		public static short ST_QUADARROWCALLOUT = 83;

		// Token: 0x040011AD RID: 4525
		public static short ST_BEVEL = 84;

		// Token: 0x040011AE RID: 4526
		public static short ST_LEFTBRACKET = 85;

		// Token: 0x040011AF RID: 4527
		public static short ST_RIGHTBRACKET = 86;

		// Token: 0x040011B0 RID: 4528
		public static short ST_LEFTBRACE = 87;

		// Token: 0x040011B1 RID: 4529
		public static short ST_RIGHTBRACE = 88;

		// Token: 0x040011B2 RID: 4530
		public static short ST_LEFTUPARROW = 89;

		// Token: 0x040011B3 RID: 4531
		public static short ST_BENTUPARROW = 90;

		// Token: 0x040011B4 RID: 4532
		public static short ST_BENTARROW = 91;

		// Token: 0x040011B5 RID: 4533
		public static short ST_SEAL24 = 92;

		// Token: 0x040011B6 RID: 4534
		public static short ST_STRIPEDRIGHTARROW = 93;

		// Token: 0x040011B7 RID: 4535
		public static short ST_NOTCHEDRIGHTARROW = 94;

		// Token: 0x040011B8 RID: 4536
		public static short ST_BLOCKARC = 95;

		// Token: 0x040011B9 RID: 4537
		public static short ST_SMILEYFACE = 96;

		// Token: 0x040011BA RID: 4538
		public static short ST_VERTICALSCROLL = 97;

		// Token: 0x040011BB RID: 4539
		public static short ST_HORIZONTALSCROLL = 98;

		// Token: 0x040011BC RID: 4540
		public static short ST_CIRCULARARROW = 99;

		// Token: 0x040011BD RID: 4541
		public static short ST_NOTCHEDCIRCULARARROW = 100;

		// Token: 0x040011BE RID: 4542
		public static short ST_UTURNARROW = 101;

		// Token: 0x040011BF RID: 4543
		public static short ST_CURVEDRIGHTARROW = 102;

		// Token: 0x040011C0 RID: 4544
		public static short ST_CURVEDLEFTARROW = 103;

		// Token: 0x040011C1 RID: 4545
		public static short ST_CURVEDUPARROW = 104;

		// Token: 0x040011C2 RID: 4546
		public static short ST_CURVEDDOWNARROW = 105;

		// Token: 0x040011C3 RID: 4547
		public static short ST_CLOUDCALLOUT = 106;

		// Token: 0x040011C4 RID: 4548
		public static short ST_ELLIPSERIBBON = 107;

		// Token: 0x040011C5 RID: 4549
		public static short ST_ELLIPSERIBBON2 = 108;

		// Token: 0x040011C6 RID: 4550
		public static short ST_FLOWCHARTProcess = 109;

		// Token: 0x040011C7 RID: 4551
		public static short ST_FLOWCHARTDECISION = 110;

		// Token: 0x040011C8 RID: 4552
		public static short ST_FLOWCHARTINPUTOUTPUT = 111;

		// Token: 0x040011C9 RID: 4553
		public static short ST_FLOWCHARTPREDEFINEDProcess = 112;

		// Token: 0x040011CA RID: 4554
		public static short ST_FLOWCHARTINTERNALSTORAGE = 113;

		// Token: 0x040011CB RID: 4555
		public static short ST_FLOWCHARTDOCUMENT = 114;

		// Token: 0x040011CC RID: 4556
		public static short ST_FLOWCHARTMULTIDOCUMENT = 115;

		// Token: 0x040011CD RID: 4557
		public static short ST_FLOWCHARTTERMINATOR = 116;

		// Token: 0x040011CE RID: 4558
		public static short ST_FLOWCHARTPREPARATION = 117;

		// Token: 0x040011CF RID: 4559
		public static short ST_FLOWCHARTMANUALINPUT = 118;

		// Token: 0x040011D0 RID: 4560
		public static short ST_FLOWCHARTMANUALOPERATION = 119;

		// Token: 0x040011D1 RID: 4561
		public static short ST_FLOWCHARTCONNECTOR = 120;

		// Token: 0x040011D2 RID: 4562
		public static short ST_FLOWCHARTPUNCHEDCARD = 121;

		// Token: 0x040011D3 RID: 4563
		public static short ST_FLOWCHARTPUNCHEDTAPE = 122;

		// Token: 0x040011D4 RID: 4564
		public static short ST_FLOWCHARTSUMMINGJUNCTION = 123;

		// Token: 0x040011D5 RID: 4565
		public static short ST_FLOWCHARTOR = 124;

		// Token: 0x040011D6 RID: 4566
		public static short ST_FLOWCHARTCOLLATE = 125;

		// Token: 0x040011D7 RID: 4567
		public static short ST_FLOWCHARTSORT = 126;

		// Token: 0x040011D8 RID: 4568
		public static short ST_FLOWCHARTEXTRACT = 127;

		// Token: 0x040011D9 RID: 4569
		public static short ST_FLOWCHARTMERGE = 128;

		// Token: 0x040011DA RID: 4570
		public static short ST_FLOWCHARTOFFLINESTORAGE = 129;

		// Token: 0x040011DB RID: 4571
		public static short ST_FLOWCHARTONLINESTORAGE = 130;

		// Token: 0x040011DC RID: 4572
		public static short ST_FLOWCHARTMAGNETICTAPE = 131;

		// Token: 0x040011DD RID: 4573
		public static short ST_FLOWCHARTMAGNETICDISK = 132;

		// Token: 0x040011DE RID: 4574
		public static short ST_FLOWCHARTMAGNETICDRUM = 133;

		// Token: 0x040011DF RID: 4575
		public static short ST_FLOWCHARTDISPLAY = 134;

		// Token: 0x040011E0 RID: 4576
		public static short ST_FLOWCHARTDELAY = 135;

		// Token: 0x040011E1 RID: 4577
		public static short ST_TEXTPLAINTEXT = 136;

		// Token: 0x040011E2 RID: 4578
		public static short ST_TEXTSTOP = 137;

		// Token: 0x040011E3 RID: 4579
		public static short ST_TEXTTRIANGLE = 138;

		// Token: 0x040011E4 RID: 4580
		public static short ST_TEXTTRIANGLEINVERTED = 139;

		// Token: 0x040011E5 RID: 4581
		public static short ST_TEXTCHEVRON = 140;

		// Token: 0x040011E6 RID: 4582
		public static short ST_TEXTCHEVRONINVERTED = 141;

		// Token: 0x040011E7 RID: 4583
		public static short ST_TEXTRINGINSIDE = 142;

		// Token: 0x040011E8 RID: 4584
		public static short ST_TEXTRINGOUTSIDE = 143;

		// Token: 0x040011E9 RID: 4585
		public static short ST_TEXTARCHUPCURVE = 144;

		// Token: 0x040011EA RID: 4586
		public static short ST_TEXTARCHDOWNCURVE = 145;

		// Token: 0x040011EB RID: 4587
		public static short ST_TEXTCIRCLECURVE = 146;

		// Token: 0x040011EC RID: 4588
		public static short ST_TEXTBUTTONCURVE = 147;

		// Token: 0x040011ED RID: 4589
		public static short ST_TEXTARCHUPPOUR = 148;

		// Token: 0x040011EE RID: 4590
		public static short ST_TEXTARCHDOWNPOUR = 149;

		// Token: 0x040011EF RID: 4591
		public static short ST_TEXTCIRCLEPOUR = 150;

		// Token: 0x040011F0 RID: 4592
		public static short ST_TEXTBUTTONPOUR = 151;

		// Token: 0x040011F1 RID: 4593
		public static short ST_TEXTCURVEUP = 152;

		// Token: 0x040011F2 RID: 4594
		public static short ST_TEXTCURVEDOWN = 153;

		// Token: 0x040011F3 RID: 4595
		public static short ST_TEXTCASCADEUP = 154;

		// Token: 0x040011F4 RID: 4596
		public static short ST_TEXTCASCADEDOWN = 155;

		// Token: 0x040011F5 RID: 4597
		public static short ST_TEXTWAVE1 = 156;

		// Token: 0x040011F6 RID: 4598
		public static short ST_TEXTWAVE2 = 157;

		// Token: 0x040011F7 RID: 4599
		public static short ST_TEXTWAVE3 = 158;

		// Token: 0x040011F8 RID: 4600
		public static short ST_TEXTWAVE4 = 159;

		// Token: 0x040011F9 RID: 4601
		public static short ST_TEXTINFLATE = 160;

		// Token: 0x040011FA RID: 4602
		public static short ST_TEXTDEFLATE = 161;

		// Token: 0x040011FB RID: 4603
		public static short ST_TEXTINFLATEBOTTOM = 162;

		// Token: 0x040011FC RID: 4604
		public static short ST_TEXTDEFLATEBOTTOM = 163;

		// Token: 0x040011FD RID: 4605
		public static short ST_TEXTINFLATETOP = 164;

		// Token: 0x040011FE RID: 4606
		public static short ST_TEXTDEFLATETOP = 165;

		// Token: 0x040011FF RID: 4607
		public static short ST_TEXTDEFLATEINFLATE = 166;

		// Token: 0x04001200 RID: 4608
		public static short ST_TEXTDEFLATEINFLATEDEFLATE = 167;

		// Token: 0x04001201 RID: 4609
		public static short ST_TEXTFADERIGHT = 168;

		// Token: 0x04001202 RID: 4610
		public static short ST_TEXTFADELEFT = 169;

		// Token: 0x04001203 RID: 4611
		public static short ST_TEXTFADEUP = 170;

		// Token: 0x04001204 RID: 4612
		public static short ST_TEXTFADEDOWN = 171;

		// Token: 0x04001205 RID: 4613
		public static short ST_TEXTSLANTUP = 172;

		// Token: 0x04001206 RID: 4614
		public static short ST_TEXTSLANTDOWN = 173;

		// Token: 0x04001207 RID: 4615
		public static short ST_TEXTCANUP = 174;

		// Token: 0x04001208 RID: 4616
		public static short ST_TEXTCANDOWN = 175;

		// Token: 0x04001209 RID: 4617
		public static short ST_FLOWCHARTALTERNATEProcess = 176;

		// Token: 0x0400120A RID: 4618
		public static short ST_FLOWCHARTOFFPAGECONNECTOR = 177;

		// Token: 0x0400120B RID: 4619
		public static short ST_CALLOUT90 = 178;

		// Token: 0x0400120C RID: 4620
		public static short ST_ACCENTCALLOUT90 = 179;

		// Token: 0x0400120D RID: 4621
		public static short ST_BORDERCALLOUT90 = 180;

		// Token: 0x0400120E RID: 4622
		public static short ST_ACCENTBORDERCALLOUT90 = 181;

		// Token: 0x0400120F RID: 4623
		public static short ST_LEFTRIGHTUPARROW = 182;

		// Token: 0x04001210 RID: 4624
		public static short ST_SUN = 183;

		// Token: 0x04001211 RID: 4625
		public static short ST_MOON = 184;

		// Token: 0x04001212 RID: 4626
		public static short ST_BRACKETPAIR = 185;

		// Token: 0x04001213 RID: 4627
		public static short ST_BRACEPAIR = 186;

		// Token: 0x04001214 RID: 4628
		public static short ST_SEAL4 = 187;

		// Token: 0x04001215 RID: 4629
		public static short ST_DOUBLEWAVE = 188;

		// Token: 0x04001216 RID: 4630
		public static short ST_ACTIONBUTTONBLANK = 189;

		// Token: 0x04001217 RID: 4631
		public static short ST_ACTIONBUTTONHOME = 190;

		// Token: 0x04001218 RID: 4632
		public static short ST_ACTIONBUTTONHELP = 191;

		// Token: 0x04001219 RID: 4633
		public static short ST_ACTIONBUTTONINFORMATION = 192;

		// Token: 0x0400121A RID: 4634
		public static short ST_ACTIONBUTTONFORWARDNEXT = 193;

		// Token: 0x0400121B RID: 4635
		public static short ST_ACTIONBUTTONBACKPREVIOUS = 194;

		// Token: 0x0400121C RID: 4636
		public static short ST_ACTIONBUTTONEND = 195;

		// Token: 0x0400121D RID: 4637
		public static short ST_ACTIONBUTTONBEGINNING = 196;

		// Token: 0x0400121E RID: 4638
		public static short ST_ACTIONBUTTONRETURN = 197;

		// Token: 0x0400121F RID: 4639
		public static short ST_ACTIONBUTTONDOCUMENT = 198;

		// Token: 0x04001220 RID: 4640
		public static short ST_ACTIONBUTTONSOUND = 199;

		// Token: 0x04001221 RID: 4641
		public static short ST_ACTIONBUTTONMOVIE = 200;

		// Token: 0x04001222 RID: 4642
		public static short ST_HOSTCONTROL = 201;

		// Token: 0x04001223 RID: 4643
		public static short ST_TEXTBOX = 202;

		// Token: 0x04001224 RID: 4644
		public static short ST_NIL = 4095;

		// Token: 0x04001225 RID: 4645
		protected HSSFPatriarch patriarch;

		// Token: 0x04001226 RID: 4646
		private Hashtable shapeToObj = new Hashtable();

		// Token: 0x04001227 RID: 4647
		private DrawingManager2 drawingManager;

		// Token: 0x04001228 RID: 4648
		private short drawingGroupId;

		// Token: 0x04001229 RID: 4649
		private IList tailRec = new ArrayList();

		// Token: 0x0400122A RID: 4650
		private IList spEndingOffsets;

		// Token: 0x0400122B RID: 4651
		private IList shapes;

		// Token: 0x020003FB RID: 1019
		internal class CustomEscherRecordFactory : DefaultEscherRecordFactory
		{
			// Token: 0x060024A4 RID: 9380 RVA: 0x0006EE2A File Offset: 0x0006D02A
			public CustomEscherRecordFactory(ref IList shapeRecords)
			{
				this.shapeRecords = shapeRecords;
			}

			// Token: 0x060024A5 RID: 9381 RVA: 0x0006EE3C File Offset: 0x0006D03C
			public override EscherRecord CreateRecord(byte[] data, int offset)
			{
				EscherRecord escherRecord = base.CreateRecord(data, offset);
				if (escherRecord.RecordId == -4079 || escherRecord.RecordId == EscherTextboxRecord.RECORD_ID)
				{
					this.shapeRecords.Add(escherRecord);
				}
				return escherRecord;
			}

			// Token: 0x0400122C RID: 4652
			private IList shapeRecords;
		}
	}
}
