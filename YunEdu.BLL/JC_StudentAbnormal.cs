using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000037 RID: 55
	public class JC_StudentAbnormal
	{
		// Token: 0x06000382 RID: 898 RVA: 0x0000DE6C File Offset: 0x0000CE6C
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000DE8C File Offset: 0x0000CE8C
		public bool Add(JC_StudentAbnormal model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000DEAC File Offset: 0x0000CEAC
		public bool Update(JC_StudentAbnormal model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000DECC File Offset: 0x0000CECC
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000DEEC File Offset: 0x0000CEEC
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000DF14 File Offset: 0x0000CF14
		public JC_StudentAbnormal GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000DF34 File Offset: 0x0000CF34
		public JC_StudentAbnormal GetModelByCache(Guid Id)
		{
			string cacheKey = "JC_StudentAbnormalModel-" + Id;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(Id);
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
			return (JC_StudentAbnormal)obj;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000DFD0 File Offset: 0x0000CFD0
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000DFF0 File Offset: 0x0000CFF0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000E010 File Offset: 0x0000D010
		public List<JC_StudentAbnormal> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000E044 File Offset: 0x0000D044
		public List<JC_StudentAbnormal> DataTableToList(DataTable dt)
		{
			List<JC_StudentAbnormal> list = new List<JC_StudentAbnormal>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_StudentAbnormal jc_StudentAbnormal = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_StudentAbnormal != null)
					{
						list.Add(jc_StudentAbnormal);
					}
				}
			}
			return list;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000E0BC File Offset: 0x0000D0BC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000E0DC File Offset: 0x0000D0DC
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000E0FC File Offset: 0x0000D0FC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000036 RID: 54
		private readonly IJC_StudentAbnormal dal = DataAccess.CreateJC_StudentAbnormal();
	}
}
