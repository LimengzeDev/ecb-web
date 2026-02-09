using System;
using System.Collections;
using NPOI.DDF;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000183 RID: 387
	public class DrawingManager
	{
		// Token: 0x06000B97 RID: 2967 RVA: 0x0002C9B6 File Offset: 0x0002ABB6
		public DrawingManager(EscherDggRecord dgg)
		{
			this.dgg = dgg;
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0002C9D0 File Offset: 0x0002ABD0
		public EscherDgRecord CreateDgRecord()
		{
			EscherDgRecord escherDgRecord = new EscherDgRecord();
			escherDgRecord.RecordId = -4088;
			short num = this.FindNewDrawingGroupId();
			escherDgRecord.Options = (short)(num << 4);
			escherDgRecord.NumShapes = 0;
			escherDgRecord.LastMSOSPID = -1;
			this.dgg.AddCluster((int)num, 0);
			this.dgg.DrawingsSaved = this.dgg.DrawingsSaved + 1;
			this.dgMap[num] = escherDgRecord;
			return escherDgRecord;
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0002CA48 File Offset: 0x0002AC48
		public int AllocateShapeId(short drawingGroupId)
		{
			EscherDgRecord escherDgRecord = (EscherDgRecord)this.dgMap[drawingGroupId];
			int lastMSOSPID = escherDgRecord.LastMSOSPID;
			int num = 0;
			if (lastMSOSPID % 1024 == 1023)
			{
				num = this.FindFreeSPIDBlock();
				this.dgg.AddCluster((int)drawingGroupId, 1);
			}
			else
			{
				for (int i = 0; i < this.dgg.FileIdClusters.Length; i++)
				{
					EscherDggRecord.FileIdCluster fileIdCluster = this.dgg.FileIdClusters[i];
					if (fileIdCluster.DrawingGroupId == (int)drawingGroupId && fileIdCluster.NumShapeIdsUsed != 1024)
					{
						fileIdCluster.IncrementShapeId();
					}
					if (escherDgRecord.LastMSOSPID == -1)
					{
						num = this.FindFreeSPIDBlock();
					}
					else
					{
						num = escherDgRecord.LastMSOSPID + 1;
					}
				}
			}
			this.dgg.NumShapesSaved = this.dgg.NumShapesSaved + 1;
			if (num >= this.dgg.ShapeIdMax)
			{
				this.dgg.ShapeIdMax = num + 1;
			}
			escherDgRecord.LastMSOSPID = num;
			escherDgRecord.IncrementShapeCount();
			return num;
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0002CB3C File Offset: 0x0002AD3C
		public short FindNewDrawingGroupId()
		{
			short num = 1;
			while (this.DrawingGroupExists(num))
			{
				num += 1;
			}
			return num;
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0002CB5C File Offset: 0x0002AD5C
		public bool DrawingGroupExists(short dgId)
		{
			for (int i = 0; i < this.dgg.FileIdClusters.Length; i++)
			{
				if (this.dgg.FileIdClusters[i].DrawingGroupId == (int)dgId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0002CB9C File Offset: 0x0002AD9C
		public int FindFreeSPIDBlock()
		{
			int shapeIdMax = this.dgg.ShapeIdMax;
			return (shapeIdMax / 1024 + 1) * 1024;
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x0002CBC6 File Offset: 0x0002ADC6
		public EscherDggRecord Dgg
		{
			get
			{
				return this.dgg;
			}
		}

		// Token: 0x040007B8 RID: 1976
		private EscherDggRecord dgg;

		// Token: 0x040007B9 RID: 1977
		private Hashtable dgMap = new Hashtable();
	}
}
