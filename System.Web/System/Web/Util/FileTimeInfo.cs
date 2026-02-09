using System;

namespace System.Web.Util
{
	// Token: 0x020001FE RID: 510
	internal struct FileTimeInfo
	{
		// Token: 0x06001916 RID: 6422 RVA: 0x0004DA48 File Offset: 0x0004BC48
		internal FileTimeInfo(long lastWriteTime, long size)
		{
			this.LastWriteTime = lastWriteTime;
			this.Size = size;
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x0004DA58 File Offset: 0x0004BC58
		public override bool Equals(object obj)
		{
			if (obj is FileTimeInfo)
			{
				FileTimeInfo fileTimeInfo = (FileTimeInfo)obj;
				return this.LastWriteTime == fileTimeInfo.LastWriteTime && this.Size == fileTimeInfo.Size;
			}
			return false;
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x0004DA94 File Offset: 0x0004BC94
		public static bool operator ==(FileTimeInfo value1, FileTimeInfo value2)
		{
			return value1.LastWriteTime == value2.LastWriteTime && value1.Size == value2.Size;
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x0004DAB4 File Offset: 0x0004BCB4
		public static bool operator !=(FileTimeInfo value1, FileTimeInfo value2)
		{
			return !(value1 == value2);
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x0004DAC0 File Offset: 0x0004BCC0
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this.LastWriteTime.GetHashCode(), this.Size.GetHashCode());
		}

		// Token: 0x040017A8 RID: 6056
		internal long LastWriteTime;

		// Token: 0x040017A9 RID: 6057
		internal long Size;

		// Token: 0x040017AA RID: 6058
		internal static readonly FileTimeInfo MinValue = new FileTimeInfo(0L, 0L);
	}
}
