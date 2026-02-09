using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000047 RID: 71
	public class JC_TermInfos
	{
		// Token: 0x06000497 RID: 1175 RVA: 0x00010E8C File Offset: 0x0000FE8C
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00010EAC File Offset: 0x0000FEAC
		public bool Add(JC_TermInfos model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00010ECC File Offset: 0x0000FECC
		public bool Update(JC_TermInfos model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00010EEC File Offset: 0x0000FEEC
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00010F0C File Offset: 0x0000FF0C
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00010F34 File Offset: 0x0000FF34
		public JC_TermInfos GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00010F54 File Offset: 0x0000FF54
		public JC_TermInfos GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_TermInfosModel-" + ID;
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
			return (JC_TermInfos)obj;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00010FF0 File Offset: 0x0000FFF0
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00011010 File Offset: 0x00010010
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00011030 File Offset: 0x00010030
		public List<JC_TermInfos> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00011064 File Offset: 0x00010064
		public List<JC_TermInfos> DataTableToList(DataTable dt)
		{
			List<JC_TermInfos> list = new List<JC_TermInfos>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_TermInfos jc_TermInfos = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_TermInfos != null)
					{
						list.Add(jc_TermInfos);
					}
				}
			}
			return list;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000110DC File Offset: 0x000100DC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000110FC File Offset: 0x000100FC
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001111C File Offset: 0x0001011C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00011140 File Offset: 0x00010140
		public DataSet GetCurrentTerm(string SchoolColumnId)
		{
			return this.dal.GetCurrentTerm(SchoolColumnId);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00011160 File Offset: 0x00010160
		public bool Exists(int schoolColumnId, string schoolYear, string TypeCode, Guid termId)
		{
			return this.dal.Exists(schoolColumnId, schoolYear, TypeCode, termId);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00011184 File Offset: 0x00010184
		public JC_TermInfos GetCurTerm(int SchoolColumnId)
		{
			DataSet currentTerm = this.GetCurrentTerm(SchoolColumnId.ToString());
			JC_TermInfos result = null;
			if (currentTerm != null && currentTerm.Tables.Count > 0 && currentTerm.Tables[0].Rows.Count > 0)
			{
				result = this.DataTableToList(currentTerm.Tables[0])[0];
			}
			return result;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x000111F8 File Offset: 0x000101F8
		public DataSet GetTermList(int schoolColumnId)
		{
			return this.dal.GetTermList(schoolColumnId);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00011218 File Offset: 0x00010218
		public void BindTermList(DropDownList ddl, int SchoolColumnId)
		{
			JC_TermInfos curTerm = this.GetCurTerm(SchoolColumnId);
			DataSet termList = this.dal.GetTermList(SchoolColumnId);
			if (curTerm != null)
			{
				ddl.Items.Clear();
				if (termList != null && termList.Tables[0] != null && termList.Tables[0].Rows.Count > 0)
				{
					if (curTerm.TypeCode == "1")
					{
						DataRow[] array = termList.Tables[0].Select(string.Format("SchoolYear='{0}' and TypeCode='2'", curTerm.SchoolYear));
						if (array != null && array.Length > 0)
						{
							termList.Tables[0].Rows.Remove(array[0]);
						}
					}
					foreach (object obj in termList.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						ddl.Items.Add(new ListItem(dataRow["FullTermName"].ToString(), dataRow["ID"].ToString() + "|" + dataRow["SchoolYear"].ToString()));
					}
					ddl.SelectedValue = curTerm.ID.ToString() + "|" + curTerm.SchoolYear;
				}
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x000113E0 File Offset: 0x000103E0
		public string GetTermName(Guid id)
		{
			return this.dal.GetTermName(id);
		}

		// Token: 0x04000046 RID: 70
		private readonly IJC_TermInfos dal = DataAccess.CreateJC_TermInfos();
	}
}
