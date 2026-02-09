using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200003B RID: 59
	public class JC_StudentFamily
	{
		// Token: 0x060003B7 RID: 951 RVA: 0x0000E7B8 File Offset: 0x0000D7B8
		public bool Exists(Guid FamilyId, Guid StudentId)
		{
			return this.dal.Exists(FamilyId, StudentId);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000E7D8 File Offset: 0x0000D7D8
		public bool Add(YunEdu.Model.JC_StudentFamily model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0000E7F8 File Offset: 0x0000D7F8
		public bool Update(YunEdu.Model.JC_StudentFamily model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0000E818 File Offset: 0x0000D818
		public bool Delete(Guid FamilyId, Guid StudentId)
		{
			return this.dal.Delete(FamilyId, StudentId);
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0000E838 File Offset: 0x0000D838
		public YunEdu.Model.JC_StudentFamily GetModel(Guid FamilyId, Guid StudentId)
		{
			return this.dal.GetModel(FamilyId, StudentId);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0000E858 File Offset: 0x0000D858
		public YunEdu.Model.JC_StudentFamily GetModelByCache(Guid FamilyId, Guid StudentId)
		{
			string cacheKey = "JC_StudentFamilyModel-" + FamilyId + StudentId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(FamilyId, StudentId);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (YunEdu.Model.JC_StudentFamily)obj;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000E8FC File Offset: 0x0000D8FC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0000E91C File Offset: 0x0000D91C
		public DataSet GetChilds(Guid FamilyUserId)
		{
			return this.dal.GetChilds(FamilyUserId);
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0000E93C File Offset: 0x0000D93C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0000E95C File Offset: 0x0000D95C
		public List<YunEdu.Model.JC_StudentFamily> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0000E990 File Offset: 0x0000D990
		public List<YunEdu.Model.JC_StudentFamily> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.JC_StudentFamily> list = new List<YunEdu.Model.JC_StudentFamily>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.JC_StudentFamily jc_StudentFamily = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_StudentFamily != null)
					{
						list.Add(jc_StudentFamily);
					}
				}
			}
			return list;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0000EA08 File Offset: 0x0000DA08
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000EA28 File Offset: 0x0000DA28
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000EA48 File Offset: 0x0000DA48
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400003A RID: 58
		private readonly YunEdu.DAL.JC_StudentFamily dal = new YunEdu.DAL.JC_StudentFamily();
	}
}
