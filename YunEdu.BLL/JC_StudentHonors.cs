using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200003D RID: 61
	public class JC_StudentHonors
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x0000ED68 File Offset: 0x0000DD68
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0000ED88 File Offset: 0x0000DD88
		public bool Add(JC_StudentHonors model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0000EDA8 File Offset: 0x0000DDA8
		public bool Update(JC_StudentHonors model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0000EDC8 File Offset: 0x0000DDC8
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0000EDE8 File Offset: 0x0000DDE8
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0000EE10 File Offset: 0x0000DE10
		public JC_StudentHonors GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000EE30 File Offset: 0x0000DE30
		public JC_StudentHonors GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_StudentHonorsModel-" + ID;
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
			return (JC_StudentHonors)obj;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000EECC File Offset: 0x0000DECC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0000EEEC File Offset: 0x0000DEEC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0000EF0C File Offset: 0x0000DF0C
		public List<JC_StudentHonors> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000EF40 File Offset: 0x0000DF40
		public List<JC_StudentHonors> DataTableToList(DataTable dt)
		{
			List<JC_StudentHonors> list = new List<JC_StudentHonors>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_StudentHonors jc_StudentHonors = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_StudentHonors != null)
					{
						list.Add(jc_StudentHonors);
					}
				}
			}
			return list;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000EFB8 File Offset: 0x0000DFB8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000EFD8 File Offset: 0x0000DFD8
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0000EFF8 File Offset: 0x0000DFF8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000F01C File Offset: 0x0000E01C
		public bool DeleteByStudentId(Guid studentId)
		{
			return this.dal.DeleteByStudentId(studentId);
		}

		// Token: 0x0400003C RID: 60
		private readonly IJC_StudentHonors dal = DataAccess.CreateJC_StudentHonors();
	}
}
