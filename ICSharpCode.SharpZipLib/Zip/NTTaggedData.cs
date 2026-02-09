using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x0200005C RID: 92
	public class NTTaggedData : ITaggedData
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00013E3C File Offset: 0x00012E3C
		public short TagID
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00013E4C File Offset: 0x00012E4C
		public void SetData(byte[] data, int index, int count)
		{
			using (MemoryStream memoryStream = new MemoryStream(data, index, count, false))
			{
				using (ZipHelperStream zipHelperStream = new ZipHelperStream(memoryStream))
				{
					zipHelperStream.ReadLEInt();
					while (zipHelperStream.Position < zipHelperStream.Length)
					{
						int num = zipHelperStream.ReadLEShort();
						int num2 = zipHelperStream.ReadLEShort();
						if (num == 1)
						{
							if (num2 >= 24)
							{
								long fileTime = zipHelperStream.ReadLELong();
								this._lastModificationTime = DateTime.FromFileTime(fileTime);
								long fileTime2 = zipHelperStream.ReadLELong();
								this._lastAccessTime = DateTime.FromFileTime(fileTime2);
								long fileTime3 = zipHelperStream.ReadLELong();
								this._createTime = DateTime.FromFileTime(fileTime3);
								break;
							}
							break;
						}
						else
						{
							zipHelperStream.Seek((long)num2, SeekOrigin.Current);
						}
					}
				}
			}
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00013F30 File Offset: 0x00012F30
		public byte[] GetData()
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (ZipHelperStream zipHelperStream = new ZipHelperStream(memoryStream))
				{
					zipHelperStream.IsStreamOwner = false;
					zipHelperStream.WriteLEInt(0);
					zipHelperStream.WriteLEShort(1);
					zipHelperStream.WriteLEShort(24);
					zipHelperStream.WriteLELong(this._lastModificationTime.ToFileTime());
					zipHelperStream.WriteLELong(this._lastAccessTime.ToFileTime());
					zipHelperStream.WriteLELong(this._createTime.ToFileTime());
					result = memoryStream.ToArray();
				}
			}
			return result;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00013FEC File Offset: 0x00012FEC
		public static bool IsValidValue(DateTime value)
		{
			bool result = true;
			try
			{
				value.ToFileTimeUtc();
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00014028 File Offset: 0x00013028
		// (set) Token: 0x0600038C RID: 908 RVA: 0x0001403C File Offset: 0x0001303C
		public DateTime LastModificationTime
		{
			get
			{
				return this._lastModificationTime;
			}
			set
			{
				if (!NTTaggedData.IsValidValue(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._lastModificationTime = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00014064 File Offset: 0x00013064
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00014078 File Offset: 0x00013078
		public DateTime CreateTime
		{
			get
			{
				return this._createTime;
			}
			set
			{
				if (!NTTaggedData.IsValidValue(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._createTime = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600038F RID: 911 RVA: 0x000140A0 File Offset: 0x000130A0
		// (set) Token: 0x06000390 RID: 912 RVA: 0x000140B4 File Offset: 0x000130B4
		public DateTime LastAccessTime
		{
			get
			{
				return this._lastAccessTime;
			}
			set
			{
				if (!NTTaggedData.IsValidValue(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._lastAccessTime = value;
			}
		}

		// Token: 0x040002A2 RID: 674
		private DateTime _lastAccessTime = DateTime.FromFileTime(0L);

		// Token: 0x040002A3 RID: 675
		private DateTime _lastModificationTime = DateTime.FromFileTime(0L);

		// Token: 0x040002A4 RID: 676
		private DateTime _createTime = DateTime.FromFileTime(0L);
	}
}
