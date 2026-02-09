using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200003E RID: 62
	public class JC_StudentInfos
	{
		// Token: 0x060003E6 RID: 998 RVA: 0x0000F050 File Offset: 0x0000E050
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0000F070 File Offset: 0x0000E070
		public bool Add(JC_StudentInfos model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000F090 File Offset: 0x0000E090
		public bool Update(JC_StudentInfos model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000F0B0 File Offset: 0x0000E0B0
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000F0D0 File Offset: 0x0000E0D0
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0000F0F8 File Offset: 0x0000E0F8
		public JC_StudentInfos GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000F118 File Offset: 0x0000E118
		public JC_StudentInfos GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_StudentInfosModel-" + ID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ID);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						YunEdu.Common.DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (JC_StudentInfos)obj;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000F1B4 File Offset: 0x0000E1B4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000F1D4 File Offset: 0x0000E1D4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000F1F4 File Offset: 0x0000E1F4
		public List<JC_StudentInfos> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000F228 File Offset: 0x0000E228
		public List<JC_StudentInfos> DataTableToList(DataTable dt)
		{
			List<JC_StudentInfos> list = new List<JC_StudentInfos>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_StudentInfos jc_StudentInfos = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_StudentInfos != null)
					{
						list.Add(jc_StudentInfos);
					}
				}
			}
			return list;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000F2A0 File Offset: 0x0000E2A0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000F2C0 File Offset: 0x0000E2C0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000F2E0 File Offset: 0x0000E2E0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000F304 File Offset: 0x0000E304
		public bool ExistsByClassID(Guid ClassID)
		{
			return this.dal.ExistsByClassID(ClassID);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000F324 File Offset: 0x0000E324
		public JC_StudentInfos GetModel(string idCardNo)
		{
			return this.dal.GetModel(idCardNo);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000F344 File Offset: 0x0000E344
		public JC_StudentInfos GetModelByUserName(string userName)
		{
			return this.dal.GetModelByUserName(userName);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000F364 File Offset: 0x0000E364
		public bool Exists(string StudentCode)
		{
			return this.dal.Exists(StudentCode);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000F384 File Offset: 0x0000E384
		public DataSet GetListByParentsUserID(string UserId)
		{
			return this.dal.GetListByParentsUserID(UserId);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000F3A4 File Offset: 0x0000E3A4
		public DataSet GetListByDict(string strWhere)
		{
			return this.dal.GetListByDict(strWhere);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000F3C4 File Offset: 0x0000E3C4
		public string GetUserName(string columnId, string enterSchoolYear)
		{
			return this.dal.GetUserName(columnId, enterSchoolYear);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000F3E4 File Offset: 0x0000E3E4
		public DataSet GetAccountList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetAccountList(Top, strWhere, filedOrder);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000F404 File Offset: 0x0000E404
		public JC_StudentInfos GetModelByIdCard(string IdCard)
		{
			return this.dal.GetModelByIdCard(IdCard);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000F424 File Offset: 0x0000E424
		public DataSet GetListByClass(int top, string field, Guid classId)
		{
			return this.dal.GetListByClass(top, field, classId);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000F444 File Offset: 0x0000E444
		public DataSet GetListByClass(Guid classId)
		{
			return this.dal.GetListByClass(classId);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000F464 File Offset: 0x0000E464
		public DataSet GetListByGrade(Guid gradeId)
		{
			return this.dal.GetListByGrade(gradeId);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000F484 File Offset: 0x0000E484
		public DataSet GetListHavingParent(int top, Guid classId)
		{
			return this.dal.GetListHavingParent(top, classId);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0000F4A3 File Offset: 0x0000E4A3
		public void CreateTimetable(Guid termId, Guid studentId)
		{
			this.dal.CreateTimetable(termId, studentId);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0000F4B4 File Offset: 0x0000E4B4
		public void DeleteTimetable(Guid termId, Guid studentId)
		{
			this.dal.DeleteTimetable(termId, studentId);
		}

		// Token: 0x0400003D RID: 61
		private readonly IJC_StudentInfos dal = DataAccess.CreateJC_StudentInfos();
	}
}
