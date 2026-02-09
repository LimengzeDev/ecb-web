using System;

namespace OA.Model
{
	// Token: 0x02000018 RID: 24
	[Serializable]
	public class OA_Flow_Category
	{
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x000030B0 File Offset: 0x000012B0
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x000030A7 File Offset: 0x000012A7
		public int Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060001EB RID: 491 RVA: 0x000030C1 File Offset: 0x000012C1
		// (set) Token: 0x060001EA RID: 490 RVA: 0x000030B8 File Offset: 0x000012B8
		public string value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060001ED RID: 493 RVA: 0x000030D2 File Offset: 0x000012D2
		// (set) Token: 0x060001EC RID: 492 RVA: 0x000030C9 File Offset: 0x000012C9
		public string code
		{
			get
			{
				return this._code;
			}
			set
			{
				this._code = value;
			}
		}

		// Token: 0x040000E9 RID: 233
		private int _id;

		// Token: 0x040000EA RID: 234
		private string _value;

		// Token: 0x040000EB RID: 235
		private string _code;
	}
}
