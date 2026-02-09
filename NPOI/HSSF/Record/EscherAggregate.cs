using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NPOI.DDF;
using NPOI.HSSF.Model;
using NPOI.HSSF.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000256 RID: 598
	public class EscherAggregate : AbstractEscherHolderRecord
	{
		// Token: 0x06001596 RID: 5526 RVA: 0x0004DDCC File Offset: 0x0004BFCC
		public EscherAggregate(bool createDefaultTree)
		{
			if (createDefaultTree)
			{
				this.BuildBaseTree();
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001597 RID: 5527 RVA: 0x0004DDF3 File Offset: 0x0004BFF3
		public override short Sid
		{
			get
			{
				return 9876;
			}
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x0004DDFC File Offset: 0x0004BFFC
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[').Append(this.RecordName).Append(']' + newLine);
			foreach (object obj in base.EscherRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				stringBuilder.Append(escherRecord.ToString() + newLine);
			}
			stringBuilder.Append("[/").Append(this.RecordName).Append(']' + newLine);
			return stringBuilder.ToString();
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x0004DEA4 File Offset: 0x0004C0A4
		public string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append("<").Append(this.RecordName).Append(">\n");
			foreach (object obj in base.EscherRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				stringBuilder.Append(escherRecord.ToXml(tab + "\t"));
			}
			stringBuilder.Append(tab).Append("</").Append(this.RecordName).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x0004DF4A File Offset: 0x0004C14A
		private static bool IsDrawingLayerRecord(short sid)
		{
			return sid == 236 || sid == 60 || sid == 93 || sid == 438;
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x0004DF68 File Offset: 0x0004C168
		public static EscherAggregate CreateAggregate(List<RecordBase> records, int locFirstDrawingRecord)
		{
			List<EscherRecord> list = new List<EscherRecord>();
			IEscherRecordFactory escherRecordFactory = new EscherAggregate.CustomEscherRecordFactory(list);
			MemoryStream memoryStream = new MemoryStream();
			EscherAggregate escherAggregate = new EscherAggregate(false);
			int i = locFirstDrawingRecord;
			while (i + 1 < records.Count && EscherAggregate.IsDrawingLayerRecord(EscherAggregate.GetSid(records, i)))
			{
				try
				{
					if (EscherAggregate.GetSid(records, i) != 236 && EscherAggregate.GetSid(records, i) != 60)
					{
						i++;
						continue;
					}
					if (EscherAggregate.GetSid(records, i) == 236)
					{
						byte[] data = ((DrawingRecord)records[i]).Data;
						memoryStream.Write(data, 0, data.Length);
					}
					else
					{
						byte[] data2 = ((ContinueRecord)records[i]).Data;
						memoryStream.Write(data2, 0, data2.Length);
					}
				}
				catch (IOException ex)
				{
					throw new RuntimeException("Couldn't get data from drawing/continue records", ex);
				}
				i++;
			}
			int j = 0;
			byte[] array = memoryStream.ToArray();
			while (j < array.Length)
			{
				EscherRecord escherRecord = escherRecordFactory.CreateRecord(array, j);
				int num = escherRecord.FillFields(array, j, escherRecordFactory);
				escherAggregate.AddEscherRecord(escherRecord);
				j += num;
			}
			i = locFirstDrawingRecord + 1;
			int num2 = 0;
			while (i < records.Count)
			{
				if (!EscherAggregate.IsDrawingLayerRecord(EscherAggregate.GetSid(records, i)))
				{
					break;
				}
				if (!EscherAggregate.IsObjectRecord(records, i))
				{
					i++;
				}
				else
				{
					Record value = (Record)records[i];
					escherAggregate.shapeToObj[list[num2++]] = value;
					i++;
				}
			}
			while (i < records.Count && EscherAggregate.GetSid(records, i) == 28)
			{
				NoteRecord noteRecord = (NoteRecord)records[i];
				escherAggregate.tailRec[noteRecord.ShapeId] = noteRecord;
				i++;
			}
			int num3 = i;
			records.RemoveRange(locFirstDrawingRecord, num3 - locFirstDrawingRecord);
			records.Insert(locFirstDrawingRecord, escherAggregate);
			return escherAggregate;
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x0004E150 File Offset: 0x0004C350
		public override int Serialize(int offset, byte[] data)
		{
			List<EscherRecord> escherRecords = base.EscherRecords;
			int escherRecordSize = this.GetEscherRecordSize(escherRecords);
			byte[] array = new byte[escherRecordSize];
			List<int> list = new List<int>();
			List<EscherRecord> list2 = new List<EscherRecord>();
			int num = 0;
			foreach (EscherRecord escherRecord in escherRecords)
			{
				num += escherRecord.Serialize(num, array, new SerializationListener(list, list2, escherRecord));
			}
			list2.Insert(0, null);
			list.Insert(0, 0);
			num = offset;
			int num2 = 0;
			int i;
			for (i = 1; i < list2.Count; i++)
			{
				int num3 = list[i] - 1;
				int num4;
				if (i == 1)
				{
					num4 = 0;
				}
				else
				{
					num4 = list[i - 1];
				}
				byte[] array2 = new byte[num3 - num4 + 1];
				Array.Copy(array, num4, array2, 0, array2.Length);
				num += this.WriteDataIntoDrawingRecord(array2, num2, num, data, i);
				num2 += array2.Length;
				Record record = this.shapeToObj[list2[i]];
				num += record.Serialize(num, data);
				if (i == list2.Count - 1 && num3 < array.Length - 1)
				{
					array2 = new byte[array.Length - num3 - 1];
					Array.Copy(array, num3 + 1, array2, 0, array2.Length);
					num += this.WriteDataIntoDrawingRecord(array2, num2, num, data, i);
				}
			}
			if (num - offset < array.Length - 1)
			{
				byte[] array3 = new byte[array.Length - (num - offset)];
				Array.Copy(array, num - offset, array3, 0, array3.Length);
				num += this.WriteDataIntoDrawingRecord(array3, num2, num, data, i);
			}
			foreach (Record record2 in this.tailRec.Values)
			{
				num += record2.Serialize(num, data);
			}
			int num5 = num - offset;
			if (num5 != this.RecordSize)
			{
				throw new RecordFormatException(num5 + " bytes written but RecordSize reports " + this.RecordSize);
			}
			return num5;
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x0004E39C File Offset: 0x0004C59C
		private int WriteDataIntoDrawingRecord(byte[] drawingData, int writtenEscherBytes, int pos, byte[] data, int i)
		{
			int num = 0;
			if (writtenEscherBytes + drawingData.Length > 8224 && i != 1)
			{
				for (int j = 0; j < drawingData.Length; j += 8224)
				{
					byte[] array = new byte[Math.Min(8224, drawingData.Length - j)];
					Array.Copy(drawingData, j, array, 0, Math.Min(8224, drawingData.Length - j));
					ContinueRecord continueRecord = new ContinueRecord(array);
					num += continueRecord.Serialize(pos + num, data);
				}
			}
			else
			{
				for (int k = 0; k < drawingData.Length; k += 8224)
				{
					if (k == 0)
					{
						DrawingRecord drawingRecord = new DrawingRecord();
						byte[] array2 = new byte[Math.Min(8224, drawingData.Length - k)];
						Array.Copy(drawingData, k, array2, 0, Math.Min(8224, drawingData.Length - k));
						drawingRecord.Data = array2;
						num += drawingRecord.Serialize(pos + num, data);
					}
					else
					{
						byte[] array3 = new byte[Math.Min(8224, drawingData.Length - k)];
						Array.Copy(drawingData, k, array3, 0, Math.Min(8224, drawingData.Length - k));
						ContinueRecord continueRecord2 = new ContinueRecord(array3);
						num += continueRecord2.Serialize(pos + num, data);
					}
				}
			}
			return num;
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x0004E4D4 File Offset: 0x0004C6D4
		private int GetEscherRecordSize(List<EscherRecord> records)
		{
			int num = 0;
			foreach (EscherRecord escherRecord in records)
			{
				num += escherRecord.RecordSize;
			}
			return num;
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x0004E528 File Offset: 0x0004C728
		private static short GetSid(List<RecordBase> records, int loc)
		{
			RecordBase recordBase = records[loc];
			if (recordBase is Record)
			{
				return ((Record)recordBase).Sid;
			}
			return -1;
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x060015A0 RID: 5536 RVA: 0x0004E554 File Offset: 0x0004C754
		public override int RecordSize
		{
			get
			{
				int num = 0;
				List<EscherRecord> escherRecords = base.EscherRecords;
				int escherRecordSize = this.GetEscherRecordSize(escherRecords);
				byte[] data = new byte[escherRecordSize];
				List<int> list = new List<int>();
				int num2 = 0;
				foreach (EscherRecord escherRecord in escherRecords)
				{
					num2 += escherRecord.Serialize(num2, data, new RecordSizeListener(list, escherRecord));
				}
				list.Insert(0, 0);
				for (int i = 1; i < list.Count; i++)
				{
					if (i == list.Count - 1 && list[i] < num2)
					{
						num += 4;
					}
					if (list[i] - list[i - 1] > 8224)
					{
						num += (list[i] - list[i - 1]) / 8224 * 4;
					}
				}
				int num3 = escherRecordSize + this.shapeToObj.Count * 4;
				if (escherRecordSize != 0 && list.Count == 1)
				{
					num += 4;
				}
				int num4 = 0;
				foreach (Record record in this.shapeToObj.Values)
				{
					num4 += record.RecordSize;
				}
				int num5 = 0;
				foreach (NoteRecord noteRecord in this.tailRec.Values)
				{
					num5 += noteRecord.RecordSize;
				}
				return num3 + num4 + num5 + num;
			}
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x0004E720 File Offset: 0x0004C920
		private void BuildBaseTree()
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherContainerRecord escherContainerRecord2 = new EscherContainerRecord();
			EscherContainerRecord escherContainerRecord3 = new EscherContainerRecord();
			EscherSpgrRecord escherSpgrRecord = new EscherSpgrRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			escherContainerRecord.RecordId = -4094;
			escherContainerRecord.Options = 15;
			EscherDgRecord escherDgRecord = new EscherDgRecord();
			escherDgRecord.RecordId = -4088;
			short num = 1;
			escherDgRecord.Options = (short)(num << 4);
			escherDgRecord.NumShapes = 0;
			escherDgRecord.LastMSOSPID = 1024;
			escherContainerRecord2.RecordId = -4093;
			escherContainerRecord2.Options = 15;
			escherContainerRecord3.RecordId = -4092;
			escherContainerRecord3.Options = 15;
			escherSpgrRecord.RecordId = -4087;
			escherSpgrRecord.Options = 1;
			escherSpgrRecord.RectX1 = 0;
			escherSpgrRecord.RectY1 = 0;
			escherSpgrRecord.RectX2 = 1023;
			escherSpgrRecord.RectY2 = 255;
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Options = 2;
			escherSpRecord.Version = 2;
			escherSpRecord.ShapeId = -1;
			escherSpRecord.Flags = 5;
			escherContainerRecord.AddChildRecord(escherDgRecord);
			escherContainerRecord.AddChildRecord(escherContainerRecord2);
			escherContainerRecord2.AddChildRecord(escherContainerRecord3);
			escherContainerRecord3.AddChildRecord(escherSpgrRecord);
			escherContainerRecord3.AddChildRecord(escherSpRecord);
			base.AddEscherRecord(escherContainerRecord);
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x0004E84A File Offset: 0x0004CA4A
		public EscherAggregate(DrawingManager2 drawingManager)
		{
			this.drawingManager = drawingManager;
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x0004E86F File Offset: 0x0004CA6F
		public IList Children(byte[] data, short size, int offset)
		{
			throw new InvalidOperationException("Should not reach here");
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x0004E87B File Offset: 0x0004CA7B
		// (set) Token: 0x060015A5 RID: 5541 RVA: 0x0004E883 File Offset: 0x0004CA83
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

		// Token: 0x060015A6 RID: 5542 RVA: 0x0004E88C File Offset: 0x0004CA8C
		private EscherRecord GetEscherChild(EscherContainerRecord owner, int recordId)
		{
			foreach (object obj in owner.ChildRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				if ((int)escherRecord.RecordId == recordId)
				{
					return escherRecord;
				}
			}
			return null;
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x0004E8CC File Offset: 0x0004CACC
		public void Clear()
		{
			base.ClearEscherRecords();
			this.shapeToObj.Clear();
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x060015A8 RID: 5544 RVA: 0x0004E8DF File Offset: 0x0004CADF
		protected override string RecordName
		{
			get
			{
				return "ESCHERAGGREGATE";
			}
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x0004E8E6 File Offset: 0x0004CAE6
		private static bool IsObjectRecord(List<RecordBase> records, int loc)
		{
			return EscherAggregate.GetSid(records, loc) == 93 || EscherAggregate.GetSid(records, loc) == 438;
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x0004E903 File Offset: 0x0004CB03
		public void AssociateShapeToObjRecord(EscherRecord r, Record objRecord)
		{
			if (!this.shapeToObj.ContainsKey(r))
			{
				this.shapeToObj.Add(r, objRecord);
				return;
			}
			this.shapeToObj[r] = objRecord;
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x0004E92E File Offset: 0x0004CB2E
		public void RemoveShapeToObjRecord(EscherRecord rec)
		{
			this.shapeToObj.Remove(rec);
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x0004E940 File Offset: 0x0004CB40
		internal void SetDgId(short dgId)
		{
			EscherContainerRecord escherContainer = base.GetEscherContainer();
			EscherDgRecord escherDgRecord = (EscherDgRecord)escherContainer.GetChildById(-4088);
			escherDgRecord.Options = (short)(dgId << 4);
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x0004E970 File Offset: 0x0004CB70
		internal void SetMainSpRecordId(int shapeId)
		{
			EscherContainerRecord escherContainer = base.GetEscherContainer();
			EscherContainerRecord escherContainerRecord = (EscherContainerRecord)escherContainer.GetChildById(-4093);
			EscherContainerRecord escherContainerRecord2 = (EscherContainerRecord)escherContainerRecord.GetChild(0);
			EscherSpRecord escherSpRecord = (EscherSpRecord)escherContainerRecord2.GetChildById(-4086);
			escherSpRecord.ShapeId = shapeId;
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x0004E9BA File Offset: 0x0004CBBA
		public void RemoveTailRecord(NoteRecord note)
		{
			this.tailRec.Remove(note.ShapeId);
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x0004E9CE File Offset: 0x0004CBCE
		internal void AddTailRecord(NoteRecord note)
		{
			if (this.tailRec.ContainsKey(note.ShapeId))
			{
				this.tailRec.Add(note.ShapeId, note);
				return;
			}
			this.tailRec[note.ShapeId] = note;
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x060015B0 RID: 5552 RVA: 0x0004EA08 File Offset: 0x0004CC08
		public Dictionary<int, NoteRecord> TailRecords
		{
			get
			{
				return this.tailRec;
			}
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x0004EA10 File Offset: 0x0004CC10
		internal Dictionary<EscherRecord, Record> GetShapeToObjMapping()
		{
			return this.shapeToObj;
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x0004EA18 File Offset: 0x0004CC18
		internal NoteRecord GetNoteRecordByObj(ObjRecord obj)
		{
			CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)obj.SubRecords[0];
			if (!this.tailRec.ContainsKey(commonObjectDataSubRecord.ObjectId))
			{
				return null;
			}
			return this.tailRec[commonObjectDataSubRecord.ObjectId];
		}

		// Token: 0x04000BFC RID: 3068
		public const short sid = 9876;

		// Token: 0x04000BFD RID: 3069
		public const short ST_MIN = 0;

		// Token: 0x04000BFE RID: 3070
		public const short ST_NOT_PRIMATIVE = 0;

		// Token: 0x04000BFF RID: 3071
		public const short ST_RECTANGLE = 1;

		// Token: 0x04000C00 RID: 3072
		public const short ST_ROUNDRECTANGLE = 2;

		// Token: 0x04000C01 RID: 3073
		public const short ST_ELLIPSE = 3;

		// Token: 0x04000C02 RID: 3074
		public const short ST_DIAMOND = 4;

		// Token: 0x04000C03 RID: 3075
		public const short ST_ISOCELESTRIANGLE = 5;

		// Token: 0x04000C04 RID: 3076
		public const short ST_RIGHTTRIANGLE = 6;

		// Token: 0x04000C05 RID: 3077
		public const short ST_PARALLELOGRAM = 7;

		// Token: 0x04000C06 RID: 3078
		public const short ST_TRAPEZOID = 8;

		// Token: 0x04000C07 RID: 3079
		public const short ST_HEXAGON = 9;

		// Token: 0x04000C08 RID: 3080
		public const short ST_OCTAGON = 10;

		// Token: 0x04000C09 RID: 3081
		public const short ST_PLUS = 11;

		// Token: 0x04000C0A RID: 3082
		public const short ST_STAR = 12;

		// Token: 0x04000C0B RID: 3083
		public const short ST_ARROW = 13;

		// Token: 0x04000C0C RID: 3084
		public const short ST_THICKARROW = 14;

		// Token: 0x04000C0D RID: 3085
		public const short ST_HOMEPLATE = 15;

		// Token: 0x04000C0E RID: 3086
		public const short ST_CUBE = 16;

		// Token: 0x04000C0F RID: 3087
		public const short ST_BALLOON = 17;

		// Token: 0x04000C10 RID: 3088
		public const short ST_SEAL = 18;

		// Token: 0x04000C11 RID: 3089
		public const short ST_ARC = 19;

		// Token: 0x04000C12 RID: 3090
		public const short ST_LINE = 20;

		// Token: 0x04000C13 RID: 3091
		public const short ST_PLAQUE = 21;

		// Token: 0x04000C14 RID: 3092
		public const short ST_CAN = 22;

		// Token: 0x04000C15 RID: 3093
		public const short ST_DONUT = 23;

		// Token: 0x04000C16 RID: 3094
		public const short ST_TEXTSIMPLE = 24;

		// Token: 0x04000C17 RID: 3095
		public const short ST_TEXTOCTAGON = 25;

		// Token: 0x04000C18 RID: 3096
		public const short ST_TEXTHEXAGON = 26;

		// Token: 0x04000C19 RID: 3097
		public const short ST_TEXTCURVE = 27;

		// Token: 0x04000C1A RID: 3098
		public const short ST_TEXTWAVE = 28;

		// Token: 0x04000C1B RID: 3099
		public const short ST_TEXTRING = 29;

		// Token: 0x04000C1C RID: 3100
		public const short ST_TEXTONCURVE = 30;

		// Token: 0x04000C1D RID: 3101
		public const short ST_TEXTONRING = 31;

		// Token: 0x04000C1E RID: 3102
		public const short ST_STRAIGHTCONNECTOR1 = 32;

		// Token: 0x04000C1F RID: 3103
		public const short ST_BENTCONNECTOR2 = 33;

		// Token: 0x04000C20 RID: 3104
		public const short ST_BENTCONNECTOR3 = 34;

		// Token: 0x04000C21 RID: 3105
		public const short ST_BENTCONNECTOR4 = 35;

		// Token: 0x04000C22 RID: 3106
		public const short ST_BENTCONNECTOR5 = 36;

		// Token: 0x04000C23 RID: 3107
		public const short ST_CURVEDCONNECTOR2 = 37;

		// Token: 0x04000C24 RID: 3108
		public const short ST_CURVEDCONNECTOR3 = 38;

		// Token: 0x04000C25 RID: 3109
		public const short ST_CURVEDCONNECTOR4 = 39;

		// Token: 0x04000C26 RID: 3110
		public const short ST_CURVEDCONNECTOR5 = 40;

		// Token: 0x04000C27 RID: 3111
		public const short ST_CALLOUT1 = 41;

		// Token: 0x04000C28 RID: 3112
		public const short ST_CALLOUT2 = 42;

		// Token: 0x04000C29 RID: 3113
		public const short ST_CALLOUT3 = 43;

		// Token: 0x04000C2A RID: 3114
		public const short ST_ACCENTCALLOUT1 = 44;

		// Token: 0x04000C2B RID: 3115
		public const short ST_ACCENTCALLOUT2 = 45;

		// Token: 0x04000C2C RID: 3116
		public const short ST_ACCENTCALLOUT3 = 46;

		// Token: 0x04000C2D RID: 3117
		public const short ST_BORDERCALLOUT1 = 47;

		// Token: 0x04000C2E RID: 3118
		public const short ST_BORDERCALLOUT2 = 48;

		// Token: 0x04000C2F RID: 3119
		public const short ST_BORDERCALLOUT3 = 49;

		// Token: 0x04000C30 RID: 3120
		public const short ST_ACCENTBORDERCALLOUT1 = 50;

		// Token: 0x04000C31 RID: 3121
		public const short ST_ACCENTBORDERCALLOUT2 = 51;

		// Token: 0x04000C32 RID: 3122
		public const short ST_ACCENTBORDERCALLOUT3 = 52;

		// Token: 0x04000C33 RID: 3123
		public const short ST_RIBBON = 53;

		// Token: 0x04000C34 RID: 3124
		public const short ST_RIBBON2 = 54;

		// Token: 0x04000C35 RID: 3125
		public const short ST_CHEVRON = 55;

		// Token: 0x04000C36 RID: 3126
		public const short ST_PENTAGON = 56;

		// Token: 0x04000C37 RID: 3127
		public const short ST_NOSMOKING = 57;

		// Token: 0x04000C38 RID: 3128
		public const short ST_SEAL8 = 58;

		// Token: 0x04000C39 RID: 3129
		public const short ST_SEAL16 = 59;

		// Token: 0x04000C3A RID: 3130
		public const short ST_SEAL32 = 60;

		// Token: 0x04000C3B RID: 3131
		public const short ST_WEDGERECTCALLOUT = 61;

		// Token: 0x04000C3C RID: 3132
		public const short ST_WEDGERRECTCALLOUT = 62;

		// Token: 0x04000C3D RID: 3133
		public const short ST_WEDGEELLIPSECALLOUT = 63;

		// Token: 0x04000C3E RID: 3134
		public const short ST_WAVE = 64;

		// Token: 0x04000C3F RID: 3135
		public const short ST_FOLDEDCORNER = 65;

		// Token: 0x04000C40 RID: 3136
		public const short ST_LEFTARROW = 66;

		// Token: 0x04000C41 RID: 3137
		public const short ST_DOWNARROW = 67;

		// Token: 0x04000C42 RID: 3138
		public const short ST_UPARROW = 68;

		// Token: 0x04000C43 RID: 3139
		public const short ST_LEFTRIGHTARROW = 69;

		// Token: 0x04000C44 RID: 3140
		public const short ST_UPDOWNARROW = 70;

		// Token: 0x04000C45 RID: 3141
		public const short ST_IRREGULARSEAL1 = 71;

		// Token: 0x04000C46 RID: 3142
		public const short ST_IRREGULARSEAL2 = 72;

		// Token: 0x04000C47 RID: 3143
		public const short ST_LIGHTNINGBOLT = 73;

		// Token: 0x04000C48 RID: 3144
		public const short ST_HEART = 74;

		// Token: 0x04000C49 RID: 3145
		public const short ST_PICTUREFRAME = 75;

		// Token: 0x04000C4A RID: 3146
		public const short ST_QUADARROW = 76;

		// Token: 0x04000C4B RID: 3147
		public const short ST_LEFTARROWCALLOUT = 77;

		// Token: 0x04000C4C RID: 3148
		public const short ST_RIGHTARROWCALLOUT = 78;

		// Token: 0x04000C4D RID: 3149
		public const short ST_UPARROWCALLOUT = 79;

		// Token: 0x04000C4E RID: 3150
		public const short ST_DOWNARROWCALLOUT = 80;

		// Token: 0x04000C4F RID: 3151
		public const short ST_LEFTRIGHTARROWCALLOUT = 81;

		// Token: 0x04000C50 RID: 3152
		public const short ST_UPDOWNARROWCALLOUT = 82;

		// Token: 0x04000C51 RID: 3153
		public const short ST_QUADARROWCALLOUT = 83;

		// Token: 0x04000C52 RID: 3154
		public const short ST_BEVEL = 84;

		// Token: 0x04000C53 RID: 3155
		public const short ST_LEFTBRACKET = 85;

		// Token: 0x04000C54 RID: 3156
		public const short ST_RIGHTBRACKET = 86;

		// Token: 0x04000C55 RID: 3157
		public const short ST_LEFTBRACE = 87;

		// Token: 0x04000C56 RID: 3158
		public const short ST_RIGHTBRACE = 88;

		// Token: 0x04000C57 RID: 3159
		public const short ST_LEFTUPARROW = 89;

		// Token: 0x04000C58 RID: 3160
		public const short ST_BENTUPARROW = 90;

		// Token: 0x04000C59 RID: 3161
		public const short ST_BENTARROW = 91;

		// Token: 0x04000C5A RID: 3162
		public const short ST_SEAL24 = 92;

		// Token: 0x04000C5B RID: 3163
		public const short ST_STRIPEDRIGHTARROW = 93;

		// Token: 0x04000C5C RID: 3164
		public const short ST_NOTCHEDRIGHTARROW = 94;

		// Token: 0x04000C5D RID: 3165
		public const short ST_BLOCKARC = 95;

		// Token: 0x04000C5E RID: 3166
		public const short ST_SMILEYFACE = 96;

		// Token: 0x04000C5F RID: 3167
		public const short ST_VERTICALSCROLL = 97;

		// Token: 0x04000C60 RID: 3168
		public const short ST_HORIZONTALSCROLL = 98;

		// Token: 0x04000C61 RID: 3169
		public const short ST_CIRCULARARROW = 99;

		// Token: 0x04000C62 RID: 3170
		public const short ST_NOTCHEDCIRCULARARROW = 100;

		// Token: 0x04000C63 RID: 3171
		public const short ST_UTURNARROW = 101;

		// Token: 0x04000C64 RID: 3172
		public const short ST_CURVEDRIGHTARROW = 102;

		// Token: 0x04000C65 RID: 3173
		public const short ST_CURVEDLEFTARROW = 103;

		// Token: 0x04000C66 RID: 3174
		public const short ST_CURVEDUPARROW = 104;

		// Token: 0x04000C67 RID: 3175
		public const short ST_CURVEDDOWNARROW = 105;

		// Token: 0x04000C68 RID: 3176
		public const short ST_CLOUDCALLOUT = 106;

		// Token: 0x04000C69 RID: 3177
		public const short ST_ELLIPSERIBBON = 107;

		// Token: 0x04000C6A RID: 3178
		public const short ST_ELLIPSERIBBON2 = 108;

		// Token: 0x04000C6B RID: 3179
		public const short ST_FLOWCHARTProcess = 109;

		// Token: 0x04000C6C RID: 3180
		public const short ST_FLOWCHARTDECISION = 110;

		// Token: 0x04000C6D RID: 3181
		public const short ST_FLOWCHARTINPUTOUTPUT = 111;

		// Token: 0x04000C6E RID: 3182
		public const short ST_FLOWCHARTPREDEFINEDProcess = 112;

		// Token: 0x04000C6F RID: 3183
		public const short ST_FLOWCHARTINTERNALSTORAGE = 113;

		// Token: 0x04000C70 RID: 3184
		public const short ST_FLOWCHARTDOCUMENT = 114;

		// Token: 0x04000C71 RID: 3185
		public const short ST_FLOWCHARTMULTIDOCUMENT = 115;

		// Token: 0x04000C72 RID: 3186
		public const short ST_FLOWCHARTTERMINATOR = 116;

		// Token: 0x04000C73 RID: 3187
		public const short ST_FLOWCHARTPREPARATION = 117;

		// Token: 0x04000C74 RID: 3188
		public const short ST_FLOWCHARTMANUALINPUT = 118;

		// Token: 0x04000C75 RID: 3189
		public const short ST_FLOWCHARTMANUALOPERATION = 119;

		// Token: 0x04000C76 RID: 3190
		public const short ST_FLOWCHARTCONNECTOR = 120;

		// Token: 0x04000C77 RID: 3191
		public const short ST_FLOWCHARTPUNCHEDCARD = 121;

		// Token: 0x04000C78 RID: 3192
		public const short ST_FLOWCHARTPUNCHEDTAPE = 122;

		// Token: 0x04000C79 RID: 3193
		public const short ST_FLOWCHARTSUMMINGJUNCTION = 123;

		// Token: 0x04000C7A RID: 3194
		public const short ST_FLOWCHARTOR = 124;

		// Token: 0x04000C7B RID: 3195
		public const short ST_FLOWCHARTCOLLATE = 125;

		// Token: 0x04000C7C RID: 3196
		public const short ST_FLOWCHARTSORT = 126;

		// Token: 0x04000C7D RID: 3197
		public const short ST_FLOWCHARTEXTRACT = 127;

		// Token: 0x04000C7E RID: 3198
		public const short ST_FLOWCHARTMERGE = 128;

		// Token: 0x04000C7F RID: 3199
		public const short ST_FLOWCHARTOFFLINESTORAGE = 129;

		// Token: 0x04000C80 RID: 3200
		public const short ST_FLOWCHARTONLINESTORAGE = 130;

		// Token: 0x04000C81 RID: 3201
		public const short ST_FLOWCHARTMAGNETICTAPE = 131;

		// Token: 0x04000C82 RID: 3202
		public const short ST_FLOWCHARTMAGNETICDISK = 132;

		// Token: 0x04000C83 RID: 3203
		public const short ST_FLOWCHARTMAGNETICDRUM = 133;

		// Token: 0x04000C84 RID: 3204
		public const short ST_FLOWCHARTDISPLAY = 134;

		// Token: 0x04000C85 RID: 3205
		public const short ST_FLOWCHARTDELAY = 135;

		// Token: 0x04000C86 RID: 3206
		public const short ST_TEXTPLAINTEXT = 136;

		// Token: 0x04000C87 RID: 3207
		public const short ST_TEXTSTOP = 137;

		// Token: 0x04000C88 RID: 3208
		public const short ST_TEXTTRIANGLE = 138;

		// Token: 0x04000C89 RID: 3209
		public const short ST_TEXTTRIANGLEINVERTED = 139;

		// Token: 0x04000C8A RID: 3210
		public const short ST_TEXTCHEVRON = 140;

		// Token: 0x04000C8B RID: 3211
		public const short ST_TEXTCHEVRONINVERTED = 141;

		// Token: 0x04000C8C RID: 3212
		public const short ST_TEXTRINGINSIDE = 142;

		// Token: 0x04000C8D RID: 3213
		public const short ST_TEXTRINGOUTSIDE = 143;

		// Token: 0x04000C8E RID: 3214
		public const short ST_TEXTARCHUPCURVE = 144;

		// Token: 0x04000C8F RID: 3215
		public const short ST_TEXTARCHDOWNCURVE = 145;

		// Token: 0x04000C90 RID: 3216
		public const short ST_TEXTCIRCLECURVE = 146;

		// Token: 0x04000C91 RID: 3217
		public const short ST_TEXTBUTTONCURVE = 147;

		// Token: 0x04000C92 RID: 3218
		public const short ST_TEXTARCHUPPOUR = 148;

		// Token: 0x04000C93 RID: 3219
		public const short ST_TEXTARCHDOWNPOUR = 149;

		// Token: 0x04000C94 RID: 3220
		public const short ST_TEXTCIRCLEPOUR = 150;

		// Token: 0x04000C95 RID: 3221
		public const short ST_TEXTBUTTONPOUR = 151;

		// Token: 0x04000C96 RID: 3222
		public const short ST_TEXTCURVEUP = 152;

		// Token: 0x04000C97 RID: 3223
		public const short ST_TEXTCURVEDOWN = 153;

		// Token: 0x04000C98 RID: 3224
		public const short ST_TEXTCASCADEUP = 154;

		// Token: 0x04000C99 RID: 3225
		public const short ST_TEXTCASCADEDOWN = 155;

		// Token: 0x04000C9A RID: 3226
		public const short ST_TEXTWAVE1 = 156;

		// Token: 0x04000C9B RID: 3227
		public const short ST_TEXTWAVE2 = 157;

		// Token: 0x04000C9C RID: 3228
		public const short ST_TEXTWAVE3 = 158;

		// Token: 0x04000C9D RID: 3229
		public const short ST_TEXTWAVE4 = 159;

		// Token: 0x04000C9E RID: 3230
		public const short ST_TEXTINFLATE = 160;

		// Token: 0x04000C9F RID: 3231
		public const short ST_TEXTDEFLATE = 161;

		// Token: 0x04000CA0 RID: 3232
		public const short ST_TEXTINFLATEBOTTOM = 162;

		// Token: 0x04000CA1 RID: 3233
		public const short ST_TEXTDEFLATEBOTTOM = 163;

		// Token: 0x04000CA2 RID: 3234
		public const short ST_TEXTINFLATETOP = 164;

		// Token: 0x04000CA3 RID: 3235
		public const short ST_TEXTDEFLATETOP = 165;

		// Token: 0x04000CA4 RID: 3236
		public const short ST_TEXTDEFLATEINFLATE = 166;

		// Token: 0x04000CA5 RID: 3237
		public const short ST_TEXTDEFLATEINFLATEDEFLATE = 167;

		// Token: 0x04000CA6 RID: 3238
		public const short ST_TEXTFADERIGHT = 168;

		// Token: 0x04000CA7 RID: 3239
		public const short ST_TEXTFADELEFT = 169;

		// Token: 0x04000CA8 RID: 3240
		public const short ST_TEXTFADEUP = 170;

		// Token: 0x04000CA9 RID: 3241
		public const short ST_TEXTFADEDOWN = 171;

		// Token: 0x04000CAA RID: 3242
		public const short ST_TEXTSLANTUP = 172;

		// Token: 0x04000CAB RID: 3243
		public const short ST_TEXTSLANTDOWN = 173;

		// Token: 0x04000CAC RID: 3244
		public const short ST_TEXTCANUP = 174;

		// Token: 0x04000CAD RID: 3245
		public const short ST_TEXTCANDOWN = 175;

		// Token: 0x04000CAE RID: 3246
		public const short ST_FLOWCHARTALTERNATEProcess = 176;

		// Token: 0x04000CAF RID: 3247
		public const short ST_FLOWCHARTOFFPAGECONNECTOR = 177;

		// Token: 0x04000CB0 RID: 3248
		public const short ST_CALLOUT90 = 178;

		// Token: 0x04000CB1 RID: 3249
		public const short ST_ACCENTCALLOUT90 = 179;

		// Token: 0x04000CB2 RID: 3250
		public const short ST_BORDERCALLOUT90 = 180;

		// Token: 0x04000CB3 RID: 3251
		public const short ST_ACCENTBORDERCALLOUT90 = 181;

		// Token: 0x04000CB4 RID: 3252
		public const short ST_LEFTRIGHTUPARROW = 182;

		// Token: 0x04000CB5 RID: 3253
		public const short ST_SUN = 183;

		// Token: 0x04000CB6 RID: 3254
		public const short ST_MOON = 184;

		// Token: 0x04000CB7 RID: 3255
		public const short ST_BRACKETPAIR = 185;

		// Token: 0x04000CB8 RID: 3256
		public const short ST_BRACEPAIR = 186;

		// Token: 0x04000CB9 RID: 3257
		public const short ST_SEAL4 = 187;

		// Token: 0x04000CBA RID: 3258
		public const short ST_DOUBLEWAVE = 188;

		// Token: 0x04000CBB RID: 3259
		public const short ST_ACTIONBUTTONBLANK = 189;

		// Token: 0x04000CBC RID: 3260
		public const short ST_ACTIONBUTTONHOME = 190;

		// Token: 0x04000CBD RID: 3261
		public const short ST_ACTIONBUTTONHELP = 191;

		// Token: 0x04000CBE RID: 3262
		public const short ST_ACTIONBUTTONINFORMATION = 192;

		// Token: 0x04000CBF RID: 3263
		public const short ST_ACTIONBUTTONFORWARDNEXT = 193;

		// Token: 0x04000CC0 RID: 3264
		public const short ST_ACTIONBUTTONBACKPREVIOUS = 194;

		// Token: 0x04000CC1 RID: 3265
		public const short ST_ACTIONBUTTONEND = 195;

		// Token: 0x04000CC2 RID: 3266
		public const short ST_ACTIONBUTTONBEGINNING = 196;

		// Token: 0x04000CC3 RID: 3267
		public const short ST_ACTIONBUTTONRETURN = 197;

		// Token: 0x04000CC4 RID: 3268
		public const short ST_ACTIONBUTTONDOCUMENT = 198;

		// Token: 0x04000CC5 RID: 3269
		public const short ST_ACTIONBUTTONSOUND = 199;

		// Token: 0x04000CC6 RID: 3270
		public const short ST_ACTIONBUTTONMOVIE = 200;

		// Token: 0x04000CC7 RID: 3271
		public const short ST_HOSTCONTROL = 201;

		// Token: 0x04000CC8 RID: 3272
		public const short ST_TEXTBOX = 202;

		// Token: 0x04000CC9 RID: 3273
		public const short ST_NIL = 4095;

		// Token: 0x04000CCA RID: 3274
		private static POILogger log = POILogFactory.GetLogger(typeof(EscherAggregate));

		// Token: 0x04000CCB RID: 3275
		protected HSSFPatriarch patriarch;

		// Token: 0x04000CCC RID: 3276
		private Dictionary<EscherRecord, Record> shapeToObj = new Dictionary<EscherRecord, Record>();

		// Token: 0x04000CCD RID: 3277
		private DrawingManager2 drawingManager;

		// Token: 0x04000CCE RID: 3278
		internal Dictionary<int, NoteRecord> tailRec = new Dictionary<int, NoteRecord>();

		// Token: 0x02000257 RID: 599
		internal class CustomEscherRecordFactory : DefaultEscherRecordFactory
		{
			// Token: 0x060015B4 RID: 5556 RVA: 0x0004EA73 File Offset: 0x0004CC73
			public CustomEscherRecordFactory(List<EscherRecord> shapeRecords)
			{
				this.shapeRecords = shapeRecords;
			}

			// Token: 0x060015B5 RID: 5557 RVA: 0x0004EA84 File Offset: 0x0004CC84
			public override EscherRecord CreateRecord(byte[] data, int offset)
			{
				EscherRecord escherRecord = base.CreateRecord(data, offset);
				if (escherRecord.RecordId == -4079 || escherRecord.RecordId == -4083)
				{
					this.shapeRecords.Add(escherRecord);
				}
				return escherRecord;
			}

			// Token: 0x04000CCF RID: 3279
			private List<EscherRecord> shapeRecords;
		}
	}
}
