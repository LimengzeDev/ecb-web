using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x0200005F RID: 95
	public class KeysRequiredEventArgs : EventArgs
	{
		// Token: 0x060003B2 RID: 946 RVA: 0x00014864 File Offset: 0x00013864
		public KeysRequiredEventArgs(string name)
		{
			this.fileName = name;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00014880 File Offset: 0x00013880
		public KeysRequiredEventArgs(string name, byte[] keyValue)
		{
			this.fileName = name;
			this.key = keyValue;
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x000148A4 File Offset: 0x000138A4
		public string FileName
		{
			get
			{
				return this.fileName;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x000148B8 File Offset: 0x000138B8
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x000148CC File Offset: 0x000138CC
		public byte[] Key
		{
			get
			{
				return this.key;
			}
			set
			{
				this.key = value;
			}
		}

		// Token: 0x040002AA RID: 682
		private string fileName;

		// Token: 0x040002AB RID: 683
		private byte[] key;
	}
}
