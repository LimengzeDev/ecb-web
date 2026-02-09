using System;

namespace JSSurvey.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class jspj_model_level
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000020BC File Offset: 0x000002BC
		// (set) Token: 0x06000007 RID: 7 RVA: 0x000020AF File Offset: 0x000002AF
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000020E0 File Offset: 0x000002E0
		// (set) Token: 0x06000009 RID: 9 RVA: 0x000020D4 File Offset: 0x000002D4
		public Guid ModelId
		{
			get
			{
				return this._modelid;
			}
			set
			{
				this._modelid = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002104 File Offset: 0x00000304
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000020F8 File Offset: 0x000002F8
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002128 File Offset: 0x00000328
		// (set) Token: 0x0600000D RID: 13 RVA: 0x0000211C File Offset: 0x0000031C
		public int Score
		{
			get
			{
				return this._score;
			}
			set
			{
				this._score = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000214C File Offset: 0x0000034C
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002140 File Offset: 0x00000340
		public string Icon
		{
			get
			{
				return this._icon;
			}
			set
			{
				this._icon = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002170 File Offset: 0x00000370
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002164 File Offset: 0x00000364
		public int SortId
		{
			get
			{
				return this._sortid;
			}
			set
			{
				this._sortid = value;
			}
		}

		// Token: 0x04000003 RID: 3
		private Guid _id;

		// Token: 0x04000004 RID: 4
		private Guid _modelid;

		// Token: 0x04000005 RID: 5
		private string _name;

		// Token: 0x04000006 RID: 6
		private int _score;

		// Token: 0x04000007 RID: 7
		private string _icon;

		// Token: 0x04000008 RID: 8
		private int _sortid;
	}
}
