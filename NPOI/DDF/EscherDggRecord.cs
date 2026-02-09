using System;
using System.Collections.Generic;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000129 RID: 297
	public class EscherDggRecord : EscherRecord
	{
		// Token: 0x06000807 RID: 2055 RVA: 0x0001D0E0 File Offset: 0x0001B2E0
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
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

		// Token: 0x06000808 RID: 2056 RVA: 0x0001D1D0 File Offset: 0x0001B3D0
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

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x0001D2C5 File Offset: 0x0001B4C5
		public override int RecordSize
		{
			get
			{
				return 24 + 8 * this.field_5_fileIdClusters.Length;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x0001D2D4 File Offset: 0x0001B4D4
		public override short RecordId
		{
			get
			{
				return -4090;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x0001D2DB File Offset: 0x0001B4DB
		public override string RecordName
		{
			get
			{
				return "Dgg";
			}
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0001D2E4 File Offset: 0x0001B4E4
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
				"  Version: 0x",
				HexDump.ToHex(this.Version),
				newLine,
				"  Instance: 0x",
				HexDump.ToHex(this.Instance),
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

		// Token: 0x0600080D RID: 2061 RVA: 0x0001D480 File Offset: 0x0001B680
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<ShapeIdMax>").Append(this.field_1_shapeIdMax).Append("</ShapeIdMax>\n").Append(tab).Append("\t").Append("<NumIdClusters>").Append(this.NumIdClusters).Append("</NumIdClusters>\n").Append(tab).Append("\t").Append("<NumShapesSaved>").Append(this.field_3_numShapesSaved).Append("</NumShapesSaved>\n").Append(tab).Append("\t").Append("<DrawingsSaved>").Append(this.field_4_drawingsSaved).Append("</DrawingsSaved>\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x0001D5C0 File Offset: 0x0001B7C0
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x0001D5C8 File Offset: 0x0001B7C8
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

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x0001D5D1 File Offset: 0x0001B7D1
		public int NumIdClusters
		{
			get
			{
				return this.field_5_fileIdClusters.Length + 1;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x0001D5DD File Offset: 0x0001B7DD
		// (set) Token: 0x06000812 RID: 2066 RVA: 0x0001D5E5 File Offset: 0x0001B7E5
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

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x0001D5EE File Offset: 0x0001B7EE
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x0001D5F6 File Offset: 0x0001B7F6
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

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x0001D5FF File Offset: 0x0001B7FF
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x0001D607 File Offset: 0x0001B807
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

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x0001D610 File Offset: 0x0001B810
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x0001D618 File Offset: 0x0001B818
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

		// Token: 0x06000819 RID: 2073 RVA: 0x0001D621 File Offset: 0x0001B821
		public void AddCluster(int dgId, int numShapedUsed)
		{
			this.AddCluster(dgId, numShapedUsed, true);
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0001D62C File Offset: 0x0001B82C
		public void AddCluster(int dgId, int numShapedUsed, bool sort)
		{
			List<EscherDggRecord.FileIdCluster> list = new List<EscherDggRecord.FileIdCluster>(this.field_5_fileIdClusters);
			list.Add(new EscherDggRecord.FileIdCluster(dgId, numShapedUsed));
			if (sort)
			{
				EscherDggRecord.InsertionSort<EscherDggRecord.FileIdCluster>(list, new EscherDggRecord.EscherDggRecordComparer());
			}
			this.maxDgId = Math.Min(this.maxDgId, dgId);
			this.field_5_fileIdClusters = list.ToArray();
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0001D680 File Offset: 0x0001B880
		public static void InsertionSort<T>(List<T> list, IComparer<T> comparison)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			if (comparison == null)
			{
				throw new ArgumentNullException("comparison");
			}
			int count = list.Count;
			for (int i = 1; i < count; i++)
			{
				T t = list[i];
				int num = i - 1;
				while (num >= 0 && comparison.Compare(list[num], t) > 0)
				{
					list[num + 1] = list[num];
					num--;
				}
				list[num + 1] = t;
			}
		}

		// Token: 0x04000511 RID: 1297
		public const short RECORD_ID = -4090;

		// Token: 0x04000512 RID: 1298
		public const string RECORD_DESCRIPTION = "MsofbtDgg";

		// Token: 0x04000513 RID: 1299
		private int field_1_shapeIdMax;

		// Token: 0x04000514 RID: 1300
		private int field_3_numShapesSaved;

		// Token: 0x04000515 RID: 1301
		private int field_4_drawingsSaved;

		// Token: 0x04000516 RID: 1302
		private EscherDggRecord.FileIdCluster[] field_5_fileIdClusters;

		// Token: 0x04000517 RID: 1303
		private int maxDgId;

		// Token: 0x0200012A RID: 298
		public class FileIdCluster
		{
			// Token: 0x0600081D RID: 2077 RVA: 0x0001D705 File Offset: 0x0001B905
			public FileIdCluster(int drawingGroupId, int numShapeIdsUsed)
			{
				this.field_1_drawingGroupId = drawingGroupId;
				this.field_2_numShapeIdsUsed = numShapeIdsUsed;
			}

			// Token: 0x17000258 RID: 600
			// (get) Token: 0x0600081E RID: 2078 RVA: 0x0001D71B File Offset: 0x0001B91B
			public int DrawingGroupId
			{
				get
				{
					return this.field_1_drawingGroupId;
				}
			}

			// Token: 0x17000259 RID: 601
			// (get) Token: 0x0600081F RID: 2079 RVA: 0x0001D723 File Offset: 0x0001B923
			public int NumShapeIdsUsed
			{
				get
				{
					return this.field_2_numShapeIdsUsed;
				}
			}

			// Token: 0x06000820 RID: 2080 RVA: 0x0001D72B File Offset: 0x0001B92B
			public void IncrementShapeId()
			{
				this.field_2_numShapeIdsUsed++;
			}

			// Token: 0x04000518 RID: 1304
			private int field_1_drawingGroupId;

			// Token: 0x04000519 RID: 1305
			private int field_2_numShapeIdsUsed;
		}

		// Token: 0x0200012B RID: 299
		private class EscherDggRecordComparer : IComparer<EscherDggRecord.FileIdCluster>
		{
			// Token: 0x06000821 RID: 2081 RVA: 0x0001D73B File Offset: 0x0001B93B
			public int Compare(EscherDggRecord.FileIdCluster f1, EscherDggRecord.FileIdCluster f2)
			{
				if (f1.DrawingGroupId == f2.DrawingGroupId)
				{
					return 0;
				}
				if (f1.DrawingGroupId < f2.DrawingGroupId)
				{
					return -1;
				}
				return 1;
			}
		}
	}
}
