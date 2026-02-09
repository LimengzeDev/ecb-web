using System;
using System.IO;

namespace YunEdu.Common
{
	// Token: 0x0200002C RID: 44
	public class HttpUploadingFile
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00010448 File Offset: 0x0000F448
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00010460 File Offset: 0x0000F460
		public string FileName
		{
			get
			{
				return this.fileName;
			}
			set
			{
				this.fileName = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0001046C File Offset: 0x0000F46C
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00010484 File Offset: 0x0000F484
		public string FieldName
		{
			get
			{
				return this.fieldName;
			}
			set
			{
				this.fieldName = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00010490 File Offset: 0x0000F490
		// (set) Token: 0x06000189 RID: 393 RVA: 0x000104A8 File Offset: 0x0000F4A8
		public byte[] Data
		{
			get
			{
				return this.data;
			}
			set
			{
				this.data = value;
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000104B4 File Offset: 0x0000F4B4
		public HttpUploadingFile(string fileName, string fieldName)
		{
			this.fileName = fileName;
			this.fieldName = fieldName;
			using (FileStream fileStream = new FileStream(fileName, FileMode.Open))
			{
				byte[] array = new byte[fileStream.Length];
				fileStream.Read(array, 0, array.Length);
				this.data = array;
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00010520 File Offset: 0x0000F520
		public HttpUploadingFile(byte[] data, string fileName, string fieldName)
		{
			this.data = data;
			this.fileName = fileName;
			this.fieldName = fieldName;
		}

		// Token: 0x04000087 RID: 135
		private string fileName;

		// Token: 0x04000088 RID: 136
		private string fieldName;

		// Token: 0x04000089 RID: 137
		private byte[] data;
	}
}
