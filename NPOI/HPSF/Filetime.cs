using System;
using System.IO;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000013 RID: 19
	public class Filetime
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00003496 File Offset: 0x00001696
		public Filetime(byte[] data, int offset)
		{
			this._dwLowDateTime = LittleEndian.GetInt(data, offset);
			this._dwHighDateTime = LittleEndian.GetInt(data, offset + 4);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000034BA File Offset: 0x000016BA
		public Filetime(int low, int high)
		{
			this._dwLowDateTime = low;
			this._dwHighDateTime = high;
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000068 RID: 104 RVA: 0x000034D0 File Offset: 0x000016D0
		public long High
		{
			get
			{
				return (long)this._dwHighDateTime;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000069 RID: 105 RVA: 0x000034D9 File Offset: 0x000016D9
		public long Low
		{
			get
			{
				return (long)this._dwLowDateTime;
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000034E4 File Offset: 0x000016E4
		public byte[] ToByteArray()
		{
			byte[] array = new byte[8];
			LittleEndian.PutInt(array, 0, this._dwLowDateTime);
			LittleEndian.PutInt(array, 4, this._dwHighDateTime);
			return array;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003513 File Offset: 0x00001713
		public int Write(Stream out1)
		{
			LittleEndian.PutInt(this._dwLowDateTime, out1);
			LittleEndian.PutInt(this._dwHighDateTime, out1);
			return 8;
		}

		// Token: 0x0400003B RID: 59
		public const int SIZE = 8;

		// Token: 0x0400003C RID: 60
		private int _dwHighDateTime;

		// Token: 0x0400003D RID: 61
		private int _dwLowDateTime;
	}
}
