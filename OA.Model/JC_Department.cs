using System;

namespace OA.Model
{
	// Token: 0x02000033 RID: 51
	[Serializable]
	public class JC_Department
	{
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00004726 File Offset: 0x00002926
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x0000472E File Offset: 0x0000292E
		public string DeptPath
		{
			get
			{
				return this._deptpath;
			}
			set
			{
				this._deptpath = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00004740 File Offset: 0x00002940
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x00004737 File Offset: 0x00002937
		public int ID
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

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00004751 File Offset: 0x00002951
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x00004748 File Offset: 0x00002948
		public string DeptName
		{
			get
			{
				return this._deptname;
			}
			set
			{
				this._deptname = value;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00004762 File Offset: 0x00002962
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x00004759 File Offset: 0x00002959
		public int? ParentId
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00004773 File Offset: 0x00002973
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x0000476A File Offset: 0x0000296A
		public int? ColumnId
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

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00004784 File Offset: 0x00002984
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x0000477B File Offset: 0x0000297B
		public string Columnpath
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

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00004795 File Offset: 0x00002995
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x0000478C File Offset: 0x0000298C
		public string DeptPhone
		{
			get
			{
				return this._deptphone;
			}
			set
			{
				this._deptphone = value;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x000047A6 File Offset: 0x000029A6
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x0000479D File Offset: 0x0000299D
		public string DeptDesc
		{
			get
			{
				return this._deptdesc;
			}
			set
			{
				this._deptdesc = value;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x000047B7 File Offset: 0x000029B7
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x000047AE File Offset: 0x000029AE
		public int? ChildsNum
		{
			get
			{
				return this._childsnum;
			}
			set
			{
				this._childsnum = value;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x000047C8 File Offset: 0x000029C8
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x000047BF File Offset: 0x000029BF
		public int? OrderId
		{
			get
			{
				return this._orderid;
			}
			set
			{
				this._orderid = value;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x000047D9 File Offset: 0x000029D9
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x000047D0 File Offset: 0x000029D0
		public int? DeptDepth
		{
			get
			{
				return this._deptdepth;
			}
			set
			{
				this._deptdepth = value;
			}
		}

		// Token: 0x0400022C RID: 556
		private int _id;

		// Token: 0x0400022D RID: 557
		private string _deptname;

		// Token: 0x0400022E RID: 558
		private int? _parentid;

		// Token: 0x0400022F RID: 559
		private int? _columnid;

		// Token: 0x04000230 RID: 560
		private string _columnpath;

		// Token: 0x04000231 RID: 561
		private string _deptphone;

		// Token: 0x04000232 RID: 562
		private string _deptdesc;

		// Token: 0x04000233 RID: 563
		private int? _childsnum;

		// Token: 0x04000234 RID: 564
		private int? _orderid;

		// Token: 0x04000235 RID: 565
		private int? _deptdepth;

		// Token: 0x04000236 RID: 566
		private string _deptpath;
	}
}
