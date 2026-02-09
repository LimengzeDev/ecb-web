using System;
using System.IO;

namespace OA.Common
{
	// Token: 0x02000029 RID: 41
	public class HttpUploadingFile
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000674E File Offset: 0x0000494E
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00006756 File Offset: 0x00004956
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x0000675F File Offset: 0x0000495F
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00006767 File Offset: 0x00004967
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

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00006770 File Offset: 0x00004970
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00006778 File Offset: 0x00004978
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

		// Token: 0x060000FB RID: 251 RVA: 0x00006784 File Offset: 0x00004984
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

		// Token: 0x060000FC RID: 252 RVA: 0x000067EC File Offset: 0x000049EC
		public HttpUploadingFile(byte[] data, string fileName, string fieldName)
		{
			this.data = data;
			this.fileName = fileName;
			this.fieldName = fieldName;
		}

		// Token: 0x040000C8 RID: 200
		private string fileName;

		// Token: 0x040000C9 RID: 201
		private string fieldName;

		// Token: 0x040000CA RID: 202
		private byte[] data;
	}
}
