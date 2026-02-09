using System;
using System.Collections;
using NPOI.DDF;

namespace NPOI.HSSF.Model
{
	// Token: 0x0200011A RID: 282
	public class DrawingManager
	{
		// Token: 0x060009DC RID: 2524 RVA: 0x000172D7 File Offset: 0x000154D7
		public DrawingManager(EscherDggRecord dgg)
		{
			this.dgg = dgg;
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x000172F4 File Offset: 0x000154F4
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

		// Token: 0x060009DE RID: 2526 RVA: 0x0001736C File Offset: 0x0001556C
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

		// Token: 0x060009DF RID: 2527 RVA: 0x00017460 File Offset: 0x00015660
		public short FindNewDrawingGroupId()
		{
			short num = 1;
			while (this.DrawingGroupExists(num))
			{
				num += 1;
			}
			return num;
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x00017480 File Offset: 0x00015680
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

		// Token: 0x060009E1 RID: 2529 RVA: 0x000174C0 File Offset: 0x000156C0
		public int FindFreeSPIDBlock()
		{
			int shapeIdMax = this.dgg.ShapeIdMax;
			return (shapeIdMax / 1024 + 1) * 1024;
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x000174EA File Offset: 0x000156EA
		public EscherDggRecord Dgg
		{
			get
			{
				return this.dgg;
			}
		}

		// Token: 0x040003FD RID: 1021
		private EscherDggRecord dgg;

		// Token: 0x040003FE RID: 1022
		private Hashtable dgMap = new Hashtable();
	}
}
