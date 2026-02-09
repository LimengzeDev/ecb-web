using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x0200005A RID: 90
	public class ExtendedUnixData : ITaggedData
	{
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000139DC File Offset: 0x000129DC
		public short TagID
		{
			get
			{
				return 21589;
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x000139F0 File Offset: 0x000129F0
		public void SetData(byte[] data, int index, int count)
		{
			using (MemoryStream memoryStream = new MemoryStream(data, index, count, false))
			{
				using (ZipHelperStream zipHelperStream = new ZipHelperStream(memoryStream))
				{
					this._flags = (ExtendedUnixData.Flags)zipHelperStream.ReadByte();
					if ((this._flags & ExtendedUnixData.Flags.ModificationTime) != (ExtendedUnixData.Flags)0 && count >= 5)
					{
						int seconds = zipHelperStream.ReadLEInt();
						this._modificationTime = (new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime() + new TimeSpan(0, 0, 0, seconds, 0)).ToLocalTime();
					}
					if ((this._flags & ExtendedUnixData.Flags.AccessTime) != (ExtendedUnixData.Flags)0)
					{
						int seconds2 = zipHelperStream.ReadLEInt();
						this._lastAccessTime = (new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime() + new TimeSpan(0, 0, 0, seconds2, 0)).ToLocalTime();
					}
					if ((this._flags & ExtendedUnixData.Flags.CreateTime) != (ExtendedUnixData.Flags)0)
					{
						int seconds3 = zipHelperStream.ReadLEInt();
						this._createTime = (new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime() + new TimeSpan(0, 0, 0, seconds3, 0)).ToLocalTime();
					}
				}
			}
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00013B48 File Offset: 0x00012B48
		public byte[] GetData()
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (ZipHelperStream zipHelperStream = new ZipHelperStream(memoryStream))
				{
					zipHelperStream.IsStreamOwner = false;
					zipHelperStream.WriteByte((byte)this._flags);
					if ((this._flags & ExtendedUnixData.Flags.ModificationTime) != (ExtendedUnixData.Flags)0)
					{
						int value = (int)(this._modificationTime.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime()).TotalSeconds;
						zipHelperStream.WriteLEInt(value);
					}
					if ((this._flags & ExtendedUnixData.Flags.AccessTime) != (ExtendedUnixData.Flags)0)
					{
						int value2 = (int)(this._lastAccessTime.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime()).TotalSeconds;
						zipHelperStream.WriteLEInt(value2);
					}
					if ((this._flags & ExtendedUnixData.Flags.CreateTime) != (ExtendedUnixData.Flags)0)
					{
						int value3 = (int)(this._createTime.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime()).TotalSeconds;
						zipHelperStream.WriteLEInt(value3);
					}
					result = memoryStream.ToArray();
				}
			}
			return result;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00013CA0 File Offset: 0x00012CA0
		public static bool IsValidValue(DateTime value)
		{
			return value >= new DateTime(1901, 12, 13, 20, 45, 52) || value <= new DateTime(2038, 1, 19, 3, 14, 7);
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00013CE4 File Offset: 0x00012CE4
		// (set) Token: 0x0600037F RID: 895 RVA: 0x00013CF8 File Offset: 0x00012CF8
		public DateTime ModificationTime
		{
			get
			{
				return this._modificationTime;
			}
			set
			{
				if (!ExtendedUnixData.IsValidValue(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._flags |= ExtendedUnixData.Flags.ModificationTime;
				this._modificationTime = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00013D30 File Offset: 0x00012D30
		// (set) Token: 0x06000381 RID: 897 RVA: 0x00013D44 File Offset: 0x00012D44
		public DateTime AccessTime
		{
			get
			{
				return this._lastAccessTime;
			}
			set
			{
				if (!ExtendedUnixData.IsValidValue(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._flags |= ExtendedUnixData.Flags.AccessTime;
				this._lastAccessTime = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00013D7C File Offset: 0x00012D7C
		// (set) Token: 0x06000383 RID: 899 RVA: 0x00013D90 File Offset: 0x00012D90
		public DateTime CreateTime
		{
			get
			{
				return this._createTime;
			}
			set
			{
				if (!ExtendedUnixData.IsValidValue(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._flags |= ExtendedUnixData.Flags.CreateTime;
				this._createTime = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00013DC8 File Offset: 0x00012DC8
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00013DDC File Offset: 0x00012DDC
		private ExtendedUnixData.Flags Include
		{
			get
			{
				return this._flags;
			}
			set
			{
				this._flags = value;
			}
		}

		// Token: 0x0400029A RID: 666
		private ExtendedUnixData.Flags _flags;

		// Token: 0x0400029B RID: 667
		private DateTime _modificationTime = new DateTime(1970, 1, 1);

		// Token: 0x0400029C RID: 668
		private DateTime _lastAccessTime = new DateTime(1970, 1, 1);

		// Token: 0x0400029D RID: 669
		private DateTime _createTime = new DateTime(1970, 1, 1);

		// Token: 0x0200005B RID: 91
		[Flags]
		public enum Flags : byte
		{
			// Token: 0x0400029F RID: 671
			ModificationTime = 1,
			// Token: 0x040002A0 RID: 672
			AccessTime = 2,
			// Token: 0x040002A1 RID: 673
			CreateTime = 4
		}
	}
}
