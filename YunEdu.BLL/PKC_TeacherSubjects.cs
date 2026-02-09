using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200005F RID: 95
	public class PKC_TeacherSubjects
	{
		// Token: 0x06000649 RID: 1609 RVA: 0x00016A04 File Offset: 0x00015A04
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00016A24 File Offset: 0x00015A24
		public bool Add(PKC_TeacherSubjects model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00016A44 File Offset: 0x00015A44
		public bool Update(PKC_TeacherSubjects model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00016A64 File Offset: 0x00015A64
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00016A84 File Offset: 0x00015A84
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00016AAC File Offset: 0x00015AAC
		public PKC_TeacherSubjects GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00016ACC File Offset: 0x00015ACC
		public PKC_TeacherSubjects GetModelByCache(Guid ID)
		{
			string cacheKey = "PKC_TeacherSubjectsModel-" + ID;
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
			return (PKC_TeacherSubjects)obj;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00016B68 File Offset: 0x00015B68
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00016B88 File Offset: 0x00015B88
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00016BA8 File Offset: 0x00015BA8
		public List<PKC_TeacherSubjects> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00016BDC File Offset: 0x00015BDC
		public List<PKC_TeacherSubjects> DataTableToList(DataTable dt)
		{
			List<PKC_TeacherSubjects> list = new List<PKC_TeacherSubjects>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					PKC_TeacherSubjects pkc_TeacherSubjects = this.dal.DataRowToModel(dt.Rows[i]);
					if (pkc_TeacherSubjects != null)
					{
						list.Add(pkc_TeacherSubjects);
					}
				}
			}
			return list;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00016C54 File Offset: 0x00015C54
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00016C74 File Offset: 0x00015C74
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00016C94 File Offset: 0x00015C94
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00016CB8 File Offset: 0x00015CB8
		public bool DeleteAll(Guid testid)
		{
			return this.dal.DeleteAll(testid);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00016CD8 File Offset: 0x00015CD8
		public bool DeleteBySubject(Guid testid, Guid subjectid)
		{
			return this.dal.DeleteBySubject(testid, subjectid);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00016CF8 File Offset: 0x00015CF8
		public bool DeleteByTeacherId(Guid TeacherId)
		{
			return this.dal.DeleteByTeacherId(TeacherId);
		}

		// Token: 0x0400005E RID: 94
		private readonly IPKC_TeacherSubjects dal = DataAccess.CreatePKC_TeacherSubjects();
	}
}
