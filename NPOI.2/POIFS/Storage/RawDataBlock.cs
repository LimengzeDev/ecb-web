using System;
using System.IO;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.POIFS.Storage
{
	// Token: 0x020003BD RID: 957
	public class RawDataBlock : ListManagedBlock
	{
		// Token: 0x060022CA RID: 8906 RVA: 0x000663A4 File Offset: 0x000645A4
		public RawDataBlock(Stream stream) : this(stream, 512)
		{
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x000663B4 File Offset: 0x000645B4
		public RawDataBlock(Stream stream, int blockSize)
		{
			this._data = new byte[blockSize];
			int num = IOUtils.ReadFully(stream, this._data);
			this._hasData = (num > 0);
			if (num == -1)
			{
				this._eof = true;
				return;
			}
			if (num != blockSize)
			{
				this._eof = true;
				string text = " byte" + ((num == 1) ? "" : "s");
				RawDataBlock.log.Log(POILogger.ERROR, string.Concat(new object[]
				{
					"Unable to read entire block; ",
					num,
					text,
					" read before EOF; expected ",
					blockSize,
					" bytes. Your document was either written by software that ignores the spec, or has been truncated!"
				}));
				return;
			}
			this._eof = false;
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x060022CC RID: 8908 RVA: 0x0006646E File Offset: 0x0006466E
		public bool EOF
		{
			get
			{
				return this._eof;
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x060022CD RID: 8909 RVA: 0x00066476 File Offset: 0x00064676
		public bool HasData
		{
			get
			{
				return this._hasData;
			}
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x060022CE RID: 8910 RVA: 0x0006647E File Offset: 0x0006467E
		public byte[] Data
		{
			get
			{
				if (!this.HasData)
				{
					throw new IOException("Cannot return empty data");
				}
				return this._data;
			}
		}

		// Token: 0x0400106A RID: 4202
		private byte[] _data;

		// Token: 0x0400106B RID: 4203
		private bool _eof;

		// Token: 0x0400106C RID: 4204
		private bool _hasData;

		// Token: 0x0400106D RID: 4205
		private static POILogger log = POILogFactory.GetLogger(typeof(RawDataBlock));
	}
}
