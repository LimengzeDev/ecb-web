using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200003A RID: 58
	public class JC_StudentEvaluate
	{
		// Token: 0x060003A7 RID: 935 RVA: 0x0000E4D0 File Offset: 0x0000D4D0
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000E4F0 File Offset: 0x0000D4F0
		public bool Add(JC_StudentEvaluate model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000E510 File Offset: 0x0000D510
		public bool Update(JC_StudentEvaluate model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000E530 File Offset: 0x0000D530
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000E550 File Offset: 0x0000D550
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000E578 File Offset: 0x0000D578
		public JC_StudentEvaluate GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000E598 File Offset: 0x0000D598
		public JC_StudentEvaluate GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_StudentEvaluateModel-" + ID;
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
			return (JC_StudentEvaluate)obj;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000E634 File Offset: 0x0000D634
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000E654 File Offset: 0x0000D654
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000E674 File Offset: 0x0000D674
		public List<JC_StudentEvaluate> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000E6A8 File Offset: 0x0000D6A8
		public List<JC_StudentEvaluate> DataTableToList(DataTable dt)
		{
			List<JC_StudentEvaluate> list = new List<JC_StudentEvaluate>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_StudentEvaluate jc_StudentEvaluate = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_StudentEvaluate != null)
					{
						list.Add(jc_StudentEvaluate);
					}
				}
			}
			return list;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000E720 File Offset: 0x0000D720
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000E740 File Offset: 0x0000D740
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0000E760 File Offset: 0x0000D760
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0000E784 File Offset: 0x0000D784
		public bool DeleteByStudentId(Guid studentId)
		{
			return this.dal.DeleteByStudentId(studentId);
		}

		// Token: 0x04000039 RID: 57
		private readonly IJC_StudentEvaluate dal = DataAccess.CreateJC_StudentEvaluate();
	}
}
