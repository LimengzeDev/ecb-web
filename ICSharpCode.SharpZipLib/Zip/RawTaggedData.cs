using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000059 RID: 89
	public class RawTaggedData : ITaggedData
	{
		// Token: 0x06000373 RID: 883 RVA: 0x00013924 File Offset: 0x00012924
		public RawTaggedData(short tag)
		{
			this._tag = tag;
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00013940 File Offset: 0x00012940
		// (set) Token: 0x06000375 RID: 885 RVA: 0x00013954 File Offset: 0x00012954
		public short TagID
		{
			get
			{
				return this._tag;
			}
			set
			{
				this._tag = value;
			}
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00013968 File Offset: 0x00012968
		public void SetData(byte[] data, int offset, int count)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			this._data = new byte[count];
			Array.Copy(data, offset, this._data, 0, count);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x000139A0 File Offset: 0x000129A0
		public byte[] GetData()
		{
			return this._data;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000378 RID: 888 RVA: 0x000139B4 File Offset: 0x000129B4
		// (set) Token: 0x06000379 RID: 889 RVA: 0x000139C8 File Offset: 0x000129C8
		public byte[] Data
		{
			get
			{
				return this._data;
			}
			set
			{
				this._data = value;
			}
		}

		// Token: 0x04000298 RID: 664
		private short _tag;

		// Token: 0x04000299 RID: 665
		private byte[] _data;
	}
}
