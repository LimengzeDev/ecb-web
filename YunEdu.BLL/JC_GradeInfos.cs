using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000021 RID: 33
	public class JC_GradeInfos
	{
		// Token: 0x06000210 RID: 528 RVA: 0x00009660 File Offset: 0x00008660
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00009680 File Offset: 0x00008680
		public bool Add(JC_GradeInfos model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x000096A0 File Offset: 0x000086A0
		public bool Update(JC_GradeInfos model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x000096C0 File Offset: 0x000086C0
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x000096E0 File Offset: 0x000086E0
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00009708 File Offset: 0x00008708
		public JC_GradeInfos GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00009728 File Offset: 0x00008728
		public JC_GradeInfos GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_GradeInfosModel-" + ID;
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
			return (JC_GradeInfos)obj;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000097C4 File Offset: 0x000087C4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x000097E4 File Offset: 0x000087E4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00009804 File Offset: 0x00008804
		public List<JC_GradeInfos> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00009838 File Offset: 0x00008838
		public List<JC_GradeInfos> DataTableToList(DataTable dt)
		{
			List<JC_GradeInfos> list = new List<JC_GradeInfos>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_GradeInfos jc_GradeInfos = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_GradeInfos != null)
					{
						list.Add(jc_GradeInfos);
					}
				}
			}
			return list;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000098B0 File Offset: 0x000088B0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600021C RID: 540 RVA: 0x000098D0 File Offset: 0x000088D0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000098F0 File Offset: 0x000088F0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00009914 File Offset: 0x00008914
		public bool Update(string strSet, string strWhere)
		{
			return this.dal.Update(strSet, strWhere);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00009934 File Offset: 0x00008934
		public DataSet GetGradeBySchoolYear(string Schoolid, string SchoolYear)
		{
			DataSet result;
			if (string.IsNullOrEmpty(SchoolYear))
			{
				result = new DataSet
				{
					Tables = 
					{
						new DataTable()
					}
				};
			}
			else
			{
				result = this.dal.GetGradeBySchoolYear(Schoolid, SchoolYear);
			}
			return result;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000997C File Offset: 0x0000897C
		public DataSet GetGradeBySchoolId(string schoolId)
		{
			return this.dal.GetGradeBySchoolId(schoolId);
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000999C File Offset: 0x0000899C
		public JC_GradeInfos GetGrade(int columnId, string gradeCode)
		{
			return this.dal.GetGrade(columnId, gradeCode);
		}

		// Token: 0x04000020 RID: 32
		private readonly IJC_GradeInfos dal = DataAccess.CreateJC_GradeInfos();
	}
}
