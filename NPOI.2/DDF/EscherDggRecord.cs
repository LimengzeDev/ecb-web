using System;
using System.Collections;
using System.Text;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x020001C1 RID: 449
	public class EscherDggRecord : EscherRecord
	{
		// Token: 0x06001114 RID: 4372 RVA: 0x0002D854 File Offset: 0x0002BA54
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = offset + 8;
			int num3 = 0;
			this.field_1_shapeIdMax = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_3_numShapesSaved = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_4_drawingsSaved = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_5_fileIdClusters = new EscherDggRecord.FileIdCluster[(num - num3) / 8];
			for (int i = 0; i < this.field_5_fileIdClusters.Length; i++)
			{
				this.field_5_fileIdClusters[i] = new EscherDggRecord.FileIdCluster(LittleEndian.GetInt(data, num2 + num3), LittleEndian.GetInt(data, num2 + num3 + 4));
				this.maxDgId = Math.Max(this.maxDgId, this.field_5_fileIdClusters[i].DrawingGroupId);
				num3 += 8;
			}
			num -= num3;
			if (num != 0)
			{
				throw new RecordFormatException("Expecting no remaining data but got " + num + " byte(s).");
			}
			return 8 + num3 + num;
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x0002D944 File Offset: 0x0002BB44
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			int num = offset + 2;
			LittleEndian.PutShort(data, num, this.RecordId);
			num += 2;
			int value = this.RecordSize - 8;
			LittleEndian.PutInt(data, num, value);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_1_shapeIdMax);
			num += 4;
			LittleEndian.PutInt(data, num, this.NumIdClusters);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_3_numShapesSaved);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_4_drawingsSaved);
			num += 4;
			for (int i = 0; i < this.field_5_fileIdClusters.Length; i++)
			{
				LittleEndian.PutInt(data, num, this.field_5_fileIdClusters[i].DrawingGroupId);
				num += 4;
				LittleEndian.PutInt(data, num, this.field_5_fileIdClusters[i].NumShapeIdsUsed);
				num += 4;
			}
			listener.AfterRecordSerialize(num, this.RecordId, this.RecordSize, this);
			return this.RecordSize;
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x0002DA39 File Offset: 0x0002BC39
		public override int RecordSize
		{
			get
			{
				return 24 + 8 * this.field_5_fileIdClusters.Length;
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x0002DA48 File Offset: 0x0002BC48
		public override short RecordId
		{
			get
			{
				return -4090;
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x0002DA4F File Offset: 0x0002BC4F
		public override string RecordName
		{
			get
			{
				return "Dgg";
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0002DA58 File Offset: 0x0002BC58
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.field_5_fileIdClusters.Length; i++)
			{
				stringBuilder.Append("  DrawingGroupId").Append(i + 1).Append(": ");
				stringBuilder.Append(this.field_5_fileIdClusters[i].DrawingGroupId);
				stringBuilder.Append(newLine);
				stringBuilder.Append("  NumShapeIdsUsed").Append(i + 1).Append(": ");
				stringBuilder.Append(this.field_5_fileIdClusters[i].NumShapeIdsUsed);
				stringBuilder.Append(newLine);
			}
			return string.Concat(new object[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  RecordId: 0x",
				HexDump.ToHex(-4090),
				newLine,
				"  Options: 0x",
				HexDump.ToHex(this.Options),
				newLine,
				"  ShapeIdMax: ",
				this.field_1_shapeIdMax,
				newLine,
				"  NumIdClusters: ",
				this.NumIdClusters,
				newLine,
				"  NumShapesSaved: ",
				this.field_3_numShapesSaved,
				newLine,
				"  DrawingsSaved: ",
				this.field_4_drawingsSaved,
				newLine,
				stringBuilder.ToString()
			});
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x0002DBD4 File Offset: 0x0002BDD4
		// (set) Token: 0x0600111B RID: 4379 RVA: 0x0002DBDC File Offset: 0x0002BDDC
		public int ShapeIdMax
		{
			get
			{
				return this.field_1_shapeIdMax;
			}
			set
			{
				this.field_1_shapeIdMax = value;
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x0600111C RID: 4380 RVA: 0x0002DBE5 File Offset: 0x0002BDE5
		public int NumIdClusters
		{
			get
			{
				return this.field_5_fileIdClusters.Length + 1;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x0600111D RID: 4381 RVA: 0x0002DBF1 File Offset: 0x0002BDF1
		// (set) Token: 0x0600111E RID: 4382 RVA: 0x0002DBF9 File Offset: 0x0002BDF9
		public int NumShapesSaved
		{
			get
			{
				return this.field_3_numShapesSaved;
			}
			set
			{
				this.field_3_numShapesSaved = value;
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x0600111F RID: 4383 RVA: 0x0002DC02 File Offset: 0x0002BE02
		// (set) Token: 0x06001120 RID: 4384 RVA: 0x0002DC0A File Offset: 0x0002BE0A
		public int DrawingsSaved
		{
			get
			{
				return this.field_4_drawingsSaved;
			}
			set
			{
				this.field_4_drawingsSaved = value;
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001121 RID: 4385 RVA: 0x0002DC13 File Offset: 0x0002BE13
		// (set) Token: 0x06001122 RID: 4386 RVA: 0x0002DC1B File Offset: 0x0002BE1B
		public int MaxDrawingGroupId
		{
			get
			{
				return this.maxDgId;
			}
			set
			{
				this.maxDgId = value;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06001123 RID: 4387 RVA: 0x0002DC24 File Offset: 0x0002BE24
		// (set) Token: 0x06001124 RID: 4388 RVA: 0x0002DC2C File Offset: 0x0002BE2C
		public EscherDggRecord.FileIdCluster[] FileIdClusters
		{
			get
			{
				return this.field_5_fileIdClusters;
			}
			set
			{
				this.field_5_fileIdClusters = value;
			}
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x0002DC35 File Offset: 0x0002BE35
		public void AddCluster(int dgId, int numShapedUsed)
		{
			this.AddCluster(dgId, numShapedUsed, true);
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x0002DC40 File Offset: 0x0002BE40
		public void AddCluster(int dgId, int numShapedUsed, bool sort)
		{
			ArrayList arrayList = new ArrayList(this.field_5_fileIdClusters);
			arrayList.Add(new EscherDggRecord.FileIdCluster(dgId, numShapedUsed));
			arrayList.Sort(new EscherDggRecord.EscherDggRecordComparer());
			this.maxDgId = Math.Min(this.maxDgId, dgId);
			this.field_5_fileIdClusters = (EscherDggRecord.FileIdCluster[])arrayList.ToArray(typeof(EscherDggRecord.FileIdCluster));
		}

		// Token: 0x04000765 RID: 1893
		public const short RECORD_ID = -4090;

		// Token: 0x04000766 RID: 1894
		public const string RECORD_DESCRIPTION = "MsofbtDgg";

		// Token: 0x04000767 RID: 1895
		private int field_1_shapeIdMax;

		// Token: 0x04000768 RID: 1896
		private int field_3_numShapesSaved;

		// Token: 0x04000769 RID: 1897
		private int field_4_drawingsSaved;

		// Token: 0x0400076A RID: 1898
		private EscherDggRecord.FileIdCluster[] field_5_fileIdClusters;

		// Token: 0x0400076B RID: 1899
		private int maxDgId;

		// Token: 0x020001C2 RID: 450
		public class FileIdCluster
		{
			// Token: 0x06001128 RID: 4392 RVA: 0x0002DCA7 File Offset: 0x0002BEA7
			public FileIdCluster(int drawingGroupId, int numShapeIdsUsed)
			{
				this.field_1_drawingGroupId = drawingGroupId;
				this.field_2_numShapeIdsUsed = numShapeIdsUsed;
			}

			// Token: 0x17000536 RID: 1334
			// (get) Token: 0x06001129 RID: 4393 RVA: 0x0002DCBD File Offset: 0x0002BEBD
			public int DrawingGroupId
			{
				get
				{
					return this.field_1_drawingGroupId;
				}
			}

			// Token: 0x17000537 RID: 1335
			// (get) Token: 0x0600112A RID: 4394 RVA: 0x0002DCC5 File Offset: 0x0002BEC5
			public int NumShapeIdsUsed
			{
				get
				{
					return this.field_2_numShapeIdsUsed;
				}
			}

			// Token: 0x0600112B RID: 4395 RVA: 0x0002DCCD File Offset: 0x0002BECD
			public void IncrementShapeId()
			{
				this.field_2_numShapeIdsUsed++;
			}

			// Token: 0x0400076C RID: 1900
			private int field_1_drawingGroupId;

			// Token: 0x0400076D RID: 1901
			private int field_2_numShapeIdsUsed;
		}

		// Token: 0x020001C3 RID: 451
		private class EscherDggRecordComparer : IComparer
		{
			// Token: 0x0600112C RID: 4396 RVA: 0x0002DCE0 File Offset: 0x0002BEE0
			public int Compare(object o1, object o2)
			{
				EscherDggRecord.FileIdCluster fileIdCluster = (EscherDggRecord.FileIdCluster)o1;
				EscherDggRecord.FileIdCluster fileIdCluster2 = (EscherDggRecord.FileIdCluster)o2;
				if (fileIdCluster.DrawingGroupId == fileIdCluster2.DrawingGroupId)
				{
					return 0;
				}
				if (fileIdCluster.DrawingGroupId < fileIdCluster2.DrawingGroupId)
				{
					return -1;
				}
				return 1;
			}
		}
	}
}
