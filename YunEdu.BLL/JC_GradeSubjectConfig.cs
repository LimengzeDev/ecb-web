using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000023 RID: 35
	public class JC_GradeSubjectConfig
	{
		// Token: 0x06000232 RID: 562 RVA: 0x00009C94 File Offset: 0x00008C94
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00009CB4 File Offset: 0x00008CB4
		public bool Add(JC_GradeSubjectConfig model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00009CD4 File Offset: 0x00008CD4
		public bool Update(JC_GradeSubjectConfig model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00009CF4 File Offset: 0x00008CF4
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00009D14 File Offset: 0x00008D14
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(IDlist);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00009D34 File Offset: 0x00008D34
		public JC_GradeSubjectConfig GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00009D54 File Offset: 0x00008D54
		public JC_GradeSubjectConfig GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_GradeSubjectConfigModel-" + ID;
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
			return (JC_GradeSubjectConfig)obj;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00009DF0 File Offset: 0x00008DF0
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00009E10 File Offset: 0x00008E10
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00009E30 File Offset: 0x00008E30
		public List<JC_GradeSubjectConfig> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00009E64 File Offset: 0x00008E64
		public List<JC_GradeSubjectConfig> DataTableToList(DataTable dt)
		{
			List<JC_GradeSubjectConfig> list = new List<JC_GradeSubjectConfig>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_GradeSubjectConfig jc_GradeSubjectConfig = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_GradeSubjectConfig != null)
					{
						list.Add(jc_GradeSubjectConfig);
					}
				}
			}
			return list;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00009EDC File Offset: 0x00008EDC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00009EFC File Offset: 0x00008EFC
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00009F1C File Offset: 0x00008F1C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00009F40 File Offset: 0x00008F40
		public DataSet GetSubjectByGradeID(string GradeID, string fldName, bool IsTestSubject = true)
		{
			return this.dal.GetSubjectByGradeID(GradeID, fldName, IsTestSubject);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00009F60 File Offset: 0x00008F60
		public DataSet GetSubjectByClassID(string ClassID, string fldName, bool IsTestSubject = true)
		{
			return this.dal.GetSubjectByClassID(ClassID, fldName, IsTestSubject);
		}

		// Token: 0x04000022 RID: 34
		private readonly IJC_GradeSubjectConfig dal = DataAccess.CreateJC_GradeSubjectConfig();
	}
}
