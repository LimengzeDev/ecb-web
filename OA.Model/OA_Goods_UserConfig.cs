using System;

namespace OA.Model
{
	// Token: 0x0200003E RID: 62
	[Serializable]
	public class OA_Goods_UserConfig
	{
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00004FD1 File Offset: 0x000031D1
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x00004FC8 File Offset: 0x000031C8
		public Guid Id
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

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x00004FE2 File Offset: 0x000031E2
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x00004FD9 File Offset: 0x000031D9
		public int ColumnID
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00004FF3 File Offset: 0x000031F3
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x00004FEA File Offset: 0x000031EA
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x00005004 File Offset: 0x00003204
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x00004FFB File Offset: 0x000031FB
		public string Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00005015 File Offset: 0x00003215
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x0000500C File Offset: 0x0000320C
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x040002A6 RID: 678
		private Guid _id;

		// Token: 0x040002A7 RID: 679
		private int _columnid;

		// Token: 0x040002A8 RID: 680
		private string _columnpath;

		// Token: 0x040002A9 RID: 681
		private string _type;

		// Token: 0x040002AA RID: 682
		private Guid _userid;
	}
}
