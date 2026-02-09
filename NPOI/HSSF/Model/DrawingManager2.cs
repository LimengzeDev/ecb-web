using System;
using System.Collections;
using NPOI.DDF;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000184 RID: 388
	public class DrawingManager2
	{
		// Token: 0x06000B9E RID: 2974 RVA: 0x0002CBCE File Offset: 0x0002ADCE
		public DrawingManager2(EscherDggRecord dgg)
		{
			this.dgg = dgg;
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0002CBE8 File Offset: 0x0002ADE8
		public void ClearDrawingGroups()
		{
			this.drawingGroups.Clear();
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0002CBF8 File Offset: 0x0002ADF8
		public virtual EscherDgRecord CreateDgRecord()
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

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0002CC68 File Offset: 0x0002AE68
		public virtual int AllocateShapeId(short drawingGroupId)
		{
			EscherDgRecord drawingGroup = this.GetDrawingGroup((int)drawingGroupId);
			return this.AllocateShapeId(drawingGroupId, drawingGroup);
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0002CC88 File Offset: 0x0002AE88
		public virtual int AllocateShapeId(short drawingGroupId, EscherDgRecord dg)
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

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0002CDAC File Offset: 0x0002AFAC
		public short FindNewDrawingGroupId()
		{
			short num = 1;
			while (this.DrawingGroupExists(num))
			{
				num += 1;
			}
			return num;
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0002CDCC File Offset: 0x0002AFCC
		private EscherDgRecord GetDrawingGroup(int drawingGroupId)
		{
			return (EscherDgRecord)this.drawingGroups[drawingGroupId - 1];
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0002CDE4 File Offset: 0x0002AFE4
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

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0002CE24 File Offset: 0x0002B024
		private int FindFreeSPIDBlock()
		{
			int shapeIdMax = this.dgg.ShapeIdMax;
			return (shapeIdMax / 1024 + 1) * 1024;
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0002CE4E File Offset: 0x0002B04E
		public EscherDggRecord GetDgg()
		{
			return this.dgg;
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x0002CE56 File Offset: 0x0002B056
		public void IncrementDrawingsSaved()
		{
			this.dgg.DrawingsSaved = this.dgg.DrawingsSaved + 1;
		}

		// Token: 0x040007BA RID: 1978
		private EscherDggRecord dgg;

		// Token: 0x040007BB RID: 1979
		private IList drawingGroups = new ArrayList();
	}
}
