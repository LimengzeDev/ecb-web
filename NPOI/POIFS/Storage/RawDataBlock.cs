using System;
using System.IO;
using NPOI.Util;

namespace NPOI.POIFS.Storage
{
	// Token: 0x0200032F RID: 815
	public class RawDataBlock : ListManagedBlock
	{
		// Token: 0x06001ECF RID: 7887 RVA: 0x0006AE00 File Offset: 0x00069000
		public RawDataBlock(Stream stream) : this(stream, 512)
		{
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x0006AE10 File Offset: 0x00069010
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
				RawDataBlock.log.Log(7, string.Concat(new object[]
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

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06001ED1 RID: 7889 RVA: 0x0006AEC6 File Offset: 0x000690C6
		public bool EOF
		{
			get
			{
				return this._eof;
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x0006AECE File Offset: 0x000690CE
		public bool HasData
		{
			get
			{
				return this._hasData;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06001ED3 RID: 7891 RVA: 0x0006AED6 File Offset: 0x000690D6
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

		// Token: 0x06001ED4 RID: 7892 RVA: 0x0006AEF1 File Offset: 0x000690F1
		public override string ToString()
		{
			return "RawDataBlock of size " + this._data.Length;
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06001ED5 RID: 7893 RVA: 0x0006AF0A File Offset: 0x0006910A
		public int BigBlockSize
		{
			get
			{
				return this._data.Length;
			}
		}

		// Token: 0x04001123 RID: 4387
		private byte[] _data;

		// Token: 0x04001124 RID: 4388
		private bool _eof;

		// Token: 0x04001125 RID: 4389
		private bool _hasData;

		// Token: 0x04001126 RID: 4390
		private static POILogger log = POILogFactory.GetLogger(typeof(RawDataBlock));
	}
}
