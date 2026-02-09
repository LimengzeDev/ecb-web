using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Http;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.SSO
{
	// Token: 0x02000034 RID: 52
	public class TeacherController : ApiController
	{
		// Token: 0x06000148 RID: 328 RVA: 0x00006194 File Offset: 0x00004394
		public string GetTeacherInfo()
		{
			return "获取教师数据";
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000061AC File Offset: 0x000043AC
		[HttpPost]
		public IList<TeacherController.TeacherModel> GetAreaInfo(TeacherController.AreaForm af)
		{
			IList<TeacherController.TeacherModel> list = new List<TeacherController.TeacherModel>();
			string str = "(";
			str += af.ColumnPath.Replace("|", ",");
			str += ")";
			string strWhere = "ColumnPath = '" + af.ColumnPath + "'";
			DataSet list2 = this.blluser.GetList(strWhere);
			foreach (object obj in list2.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				list.Add(new TeacherController.TeacherModel
				{
					UserID = new Guid(dataRow["UserID"].ToString()),
					UserName = dataRow["UserNo"].ToString(),
					TName = dataRow["TName"].ToString(),
					Sex = dataRow["Sex"].ToString(),
					Birthday = dataRow["Birthday"].ToString(),
					UserPhoto = dataRow["UserPhoto"].ToString(),
					IdCard = dataRow["IdCard"].ToString(),
					Telephone = dataRow["Telephone"].ToString(),
					Email = dataRow["Email"].ToString(),
					QQ = dataRow["UserQQ"].ToString(),
					ColumnID = int.Parse(dataRow["ColumnID"].ToString()),
					ColumnPath = dataRow["ColumnPath"].ToString()
				});
			}
			return list;
		}

		// Token: 0x0400006F RID: 111
		private YunEdu.BLL.UserInfos blluser = new YunEdu.BLL.UserInfos();

		// Token: 0x04000070 RID: 112
		private YunEdu.Model.UserInfos modeluser = new YunEdu.Model.UserInfos();

		// Token: 0x02000035 RID: 53
		public class AreaForm
		{
			// Token: 0x17000068 RID: 104
			// (get) Token: 0x0600014B RID: 331 RVA: 0x000063F8 File Offset: 0x000045F8
			// (set) Token: 0x0600014C RID: 332 RVA: 0x0000640F File Offset: 0x0000460F
			public string ColumnPath { get; set; }
		}

		// Token: 0x02000036 RID: 54
		public class TeacherModel
		{
			// Token: 0x17000069 RID: 105
			// (get) Token: 0x0600014E RID: 334 RVA: 0x00006420 File Offset: 0x00004620
			// (set) Token: 0x0600014F RID: 335 RVA: 0x00006437 File Offset: 0x00004637
			public Guid UserID { get; set; }

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x06000150 RID: 336 RVA: 0x00006440 File Offset: 0x00004640
			// (set) Token: 0x06000151 RID: 337 RVA: 0x00006457 File Offset: 0x00004657
			public string UserName { get; set; }

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x06000152 RID: 338 RVA: 0x00006460 File Offset: 0x00004660
			// (set) Token: 0x06000153 RID: 339 RVA: 0x00006477 File Offset: 0x00004677
			public string TName { get; set; }

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000154 RID: 340 RVA: 0x00006480 File Offset: 0x00004680
			// (set) Token: 0x06000155 RID: 341 RVA: 0x00006497 File Offset: 0x00004697
			public string Sex { get; set; }

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000156 RID: 342 RVA: 0x000064A0 File Offset: 0x000046A0
			// (set) Token: 0x06000157 RID: 343 RVA: 0x000064B7 File Offset: 0x000046B7
			public string Birthday { get; set; }

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000158 RID: 344 RVA: 0x000064C0 File Offset: 0x000046C0
			// (set) Token: 0x06000159 RID: 345 RVA: 0x000064D7 File Offset: 0x000046D7
			public string UserPhoto { get; set; }

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x0600015A RID: 346 RVA: 0x000064E0 File Offset: 0x000046E0
			// (set) Token: 0x0600015B RID: 347 RVA: 0x000064F7 File Offset: 0x000046F7
			public string IdCard { get; set; }

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x0600015C RID: 348 RVA: 0x00006500 File Offset: 0x00004700
			// (set) Token: 0x0600015D RID: 349 RVA: 0x00006517 File Offset: 0x00004717
			public string Telephone { get; set; }

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x0600015E RID: 350 RVA: 0x00006520 File Offset: 0x00004720
			// (set) Token: 0x0600015F RID: 351 RVA: 0x00006537 File Offset: 0x00004737
			public string Email { get; set; }

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x06000160 RID: 352 RVA: 0x00006540 File Offset: 0x00004740
			// (set) Token: 0x06000161 RID: 353 RVA: 0x00006557 File Offset: 0x00004757
			public string QQ { get; set; }

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x06000162 RID: 354 RVA: 0x00006560 File Offset: 0x00004760
			// (set) Token: 0x06000163 RID: 355 RVA: 0x00006577 File Offset: 0x00004777
			public int ColumnID { get; set; }

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000164 RID: 356 RVA: 0x00006580 File Offset: 0x00004780
			// (set) Token: 0x06000165 RID: 357 RVA: 0x00006597 File Offset: 0x00004797
			public string ColumnPath { get; set; }
		}
	}
}
