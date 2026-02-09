using System;

namespace WPSL.Model
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public class wpsl_good_images
	{
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000029A2 File Offset: 0x00000BA2
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00002999 File Offset: 0x00000B99
		public string SerialNo
		{
			get
			{
				return this._serialno;
			}
			set
			{
				this._serialno = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000029B3 File Offset: 0x00000BB3
		// (set) Token: 0x06000119 RID: 281 RVA: 0x000029AA File Offset: 0x00000BAA
		public string Image
		{
			get
			{
				return this._image;
			}
			set
			{
				this._image = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000029C4 File Offset: 0x00000BC4
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000029BB File Offset: 0x00000BBB
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x04000084 RID: 132
		private string _serialno;

		// Token: 0x04000085 RID: 133
		private string _image;

		// Token: 0x04000086 RID: 134
		private string _name;
	}
}
