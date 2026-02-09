using System;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020006D9 RID: 1753
	internal class FileDetails
	{
		// Token: 0x06005467 RID: 21607 RVA: 0x00127982 File Offset: 0x00125B82
		internal FileDetails(bool exists, long fileSize, DateTime utcCreationTime, DateTime utcLastWriteTime)
		{
			this._exists = exists;
			this._fileSize = fileSize;
			this._utcCreationTime = utcCreationTime;
			this._utcLastWriteTime = utcLastWriteTime;
		}

		// Token: 0x06005468 RID: 21608 RVA: 0x001279A8 File Offset: 0x00125BA8
		public override bool Equals(object obj)
		{
			FileDetails fileDetails = obj as FileDetails;
			return fileDetails != null && this._exists == fileDetails._exists && this._fileSize == fileDetails._fileSize && this._utcCreationTime == fileDetails._utcCreationTime && this._utcLastWriteTime == fileDetails._utcLastWriteTime;
		}

		// Token: 0x06005469 RID: 21609 RVA: 0x00127A01 File Offset: 0x00125C01
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this._exists.GetHashCode(), this._fileSize.GetHashCode(), this._utcCreationTime.GetHashCode(), this._utcLastWriteTime.GetHashCode());
		}

		// Token: 0x04002C49 RID: 11337
		private bool _exists;

		// Token: 0x04002C4A RID: 11338
		private long _fileSize;

		// Token: 0x04002C4B RID: 11339
		private DateTime _utcCreationTime;

		// Token: 0x04002C4C RID: 11340
		private DateTime _utcLastWriteTime;
	}
}
