using System;
using System.Collections;
using NPOI.DDF;

namespace NPOI.HSSF.Model
{
	// Token: 0x0200036E RID: 878
	public class DrawingManager2
	{
		// Token: 0x06002071 RID: 8305 RVA: 0x0005E1B9 File Offset: 0x0005C3B9
		public DrawingManager2(EscherDggRecord dgg)
		{
			this.dgg = dgg;
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x0005E1D3 File Offset: 0x0005C3D3
		public void ClearDrawingGroups()
		{
			this.drawingGroups.Clear();
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x0005E1E0 File Offset: 0x0005C3E0
		public EscherDgRecord CreateDgRecord()
		{
			EscherDgRecord escherDgRecord = new EscherDgRecord();
			escherDgRecord.RecordId = -4088;
			short num = this.FindNewDrawingGroupId();
			escherDgRecord.Options = (short)(num << 4);
			escherDgRecord.NumShapes = 0;
			escherDgRecord.LastMSOSPID = -1;
			this.drawingGroups.Add(escherDgRecord);
			this.dgg.AddCluster((int)num, 0);
			this.dgg.DrawingsSaved = this.dgg.DrawingsSaved + 1;
			return escherDgRecord;
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x0005E250 File Offset: 0x0005C450
		public int AllocateShapeId(short drawingGroupId)
		{
			EscherDgRecord drawingGroup = this.GetDrawingGroup((int)drawingGroupId);
			return this.AllocateShapeId(drawingGroupId, drawingGroup);
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x0005E270 File Offset: 0x0005C470
		public int AllocateShapeId(short drawingGroupId, EscherDgRecord dg)
		{
			this.dgg.NumShapesSaved = this.dgg.NumShapesSaved + 1;
			for (int i = 0; i < this.dgg.FileIdClusters.Length; i++)
			{
				EscherDggRecord.FileIdCluster fileIdCluster = this.dgg.FileIdClusters[i];
				if (fileIdCluster.DrawingGroupId == (int)drawingGroupId && fileIdCluster.NumShapeIdsUsed != 1024)
				{
					int num = fileIdCluster.NumShapeIdsUsed + 1024 * (i + 1);
					fileIdCluster.IncrementShapeId();
					dg.NumShapes++;
					dg.LastMSOSPID = num;
					if (num >= this.dgg.ShapeIdMax)
					{
						this.dgg.ShapeIdMax = num + 1;
					}
					return num;
				}
			}
			this.dgg.AddCluster((int)drawingGroupId, 0);
			this.dgg.FileIdClusters[this.dgg.FileIdClusters.Length - 1].IncrementShapeId();
			dg.NumShapes++;
			int num2 = 1024 * this.dgg.FileIdClusters.Length;
			dg.LastMSOSPID = num2;
			if (num2 >= this.dgg.ShapeIdMax)
			{
				this.dgg.ShapeIdMax = num2 + 1;
			}
			return num2;
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x0005E394 File Offset: 0x0005C594
		public short FindNewDrawingGroupId()
		{
			short num = 1;
			while (this.DrawingGroupExists(num))
			{
				num += 1;
			}
			return num;
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x0005E3B4 File Offset: 0x0005C5B4
		private EscherDgRecord GetDrawingGroup(int drawingGroupId)
		{
			return (EscherDgRecord)this.drawingGroups[drawingGroupId - 1];
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x0005E3CC File Offset: 0x0005C5CC
		private bool DrawingGroupExists(short dgId)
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

		// Token: 0x06002079 RID: 8313 RVA: 0x0005E40C File Offset: 0x0005C60C
		private int FindFreeSPIDBlock()
		{
			int shapeIdMax = this.dgg.ShapeIdMax;
			return (shapeIdMax / 1024 + 1) * 1024;
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x0005E436 File Offset: 0x0005C636
		public EscherDggRecord GetDgg()
		{
			return this.dgg;
		}

		// Token: 0x04000F9B RID: 3995
		private EscherDggRecord dgg;

		// Token: 0x04000F9C RID: 3996
		private IList drawingGroups = new ArrayList();
	}
}
