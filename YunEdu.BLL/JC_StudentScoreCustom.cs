using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000040 RID: 64
	public class JC_StudentScoreCustom
	{
		// Token: 0x06000415 RID: 1045 RVA: 0x0000F7E8 File Offset: 0x0000E7E8
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000F808 File Offset: 0x0000E808
		public bool Add(JC_StudentScoreCustom model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000F828 File Offset: 0x0000E828
		public bool Update(JC_StudentScoreCustom model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000F848 File Offset: 0x0000E848
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000F868 File Offset: 0x0000E868
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000F890 File Offset: 0x0000E890
		public JC_StudentScoreCustom GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000F8B0 File Offset: 0x0000E8B0
		public JC_StudentScoreCustom GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_StuentScoreCustomModel-" + ID;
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
			return (JC_StudentScoreCustom)obj;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000F94C File Offset: 0x0000E94C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000F96C File Offset: 0x0000E96C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0000F98C File Offset: 0x0000E98C
		public List<JC_StudentScoreCustom> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0000F9C0 File Offset: 0x0000E9C0
		public List<JC_StudentScoreCustom> DataTableToList(DataTable dt)
		{
			List<JC_StudentScoreCustom> list = new List<JC_StudentScoreCustom>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_StudentScoreCustom jc_StudentScoreCustom = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_StudentScoreCustom != null)
					{
						list.Add(jc_StudentScoreCustom);
					}
				}
			}
			return list;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000FA38 File Offset: 0x0000EA38
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000FA58 File Offset: 0x0000EA58
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000FA78 File Offset: 0x0000EA78
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400003F RID: 63
		private readonly IJC_StudentScoreCustom dal = DataAccess.CreateJC_StuentScoreCustom();
	}
}
