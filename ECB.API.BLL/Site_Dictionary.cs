using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000072 RID: 114
	public class Site_Dictionary
	{
		// Token: 0x06000790 RID: 1936 RVA: 0x0007529C File Offset: 0x0007349C
		public bool Exists(int DictTypeId, int DictValue)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4),
				new SqlParameter("@DictValue", SqlDbType.NVarChar, 10)
			};
			array[0].Value = DictTypeId;
			array[1].Value = DictValue;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_Site_Dictionary_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0007531C File Offset: 0x0007351C
		public int Add(Site_Dictionary model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictionaryId", SqlDbType.Int, 4),
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4),
				new SqlParameter("@DictText", SqlDbType.NVarChar, 100),
				new SqlParameter("@DictValue", SqlDbType.NVarChar, 10)
			};
			array[0].Direction = ParameterDirection.Output;
			array[1].Value = model.DictTypeId;
			array[2].Value = model.DictText;
			array[3].Value = model.DictValue;
			int num;
			DbHelperSQL.RunProcedure("UP_Site_Dictionary_ADD", array, out num, null);
			return (int)array[0].Value;
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x000753D0 File Offset: 0x000735D0
		public void Update(Site_Dictionary model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictionaryId", SqlDbType.Int, 4),
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4),
				new SqlParameter("@DictText", SqlDbType.NVarChar, 100),
				new SqlParameter("@DictValue", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.DictionaryId;
			array[1].Value = model.DictTypeId;
			array[2].Value = model.DictText;
			array[3].Value = model.DictValue;
			int num;
			DbHelperSQL.RunProcedure("UP_Site_Dictionary_Update", array, out num, null);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0007547C File Offset: 0x0007367C
		public void Delete(int DictionaryId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictionaryId", SqlDbType.Int, 4)
			};
			array[0].Value = DictionaryId;
			int num;
			DbHelperSQL.RunProcedure("UP_Site_Dictionary_Delete", array, out num, null);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x000754C0 File Offset: 0x000736C0
		public Site_Dictionary GetModel(int DictionaryId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictionaryId", SqlDbType.Int, 4)
			};
			array[0].Value = DictionaryId;
			Site_Dictionary site_Dictionary = new Site_Dictionary();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_Site_Dictionary_GetModel", array, "ds", null);
			Site_Dictionary result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["DictionaryId"].ToString() != "")
				{
					site_Dictionary.DictionaryId = int.Parse(dataSet.Tables[0].Rows[0]["DictionaryId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["DictTypeId"].ToString() != "")
				{
					site_Dictionary.DictTypeId = int.Parse(dataSet.Tables[0].Rows[0]["DictTypeId"].ToString());
				}
				site_Dictionary.DictText = dataSet.Tables[0].Rows[0]["DictText"].ToString();
				if (dataSet.Tables[0].Rows[0]["DictValue"].ToString() != "")
				{
					site_Dictionary.DictValue = dataSet.Tables[0].Rows[0]["DictValue"].ToString();
				}
				result = site_Dictionary;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x000756B0 File Offset: 0x000738B0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Site_Dictionary");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00075718 File Offset: 0x00073918
		public DataSet GetList(int PageSize, int PageIndex, string strWhere)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.VarChar, 255),
				new SqlParameter("@fldName", SqlDbType.VarChar, 255),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@IsReCount", SqlDbType.Bit),
				new SqlParameter("@OrderType", SqlDbType.Bit),
				new SqlParameter("@strWhere", SqlDbType.VarChar, 1000)
			};
			array[0].Value = "vw_Site_Dictionarys";
			array[1].Value = "DictionaryId";
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = 0;
			array[5].Value = 0;
			array[6].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetRecordByPage", array, "ds", null);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0007581C File Offset: 0x00073A1C
		public DataSet GetList(string strWhere, int TopNum, string OrderByCondition)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (TopNum == 0)
			{
				stringBuilder.Append("SELECT ");
			}
			else
			{
				stringBuilder.Append("SELECT Top ");
				stringBuilder.Append(TopNum.ToString());
			}
			stringBuilder.Append(" *  from vw_Site_Dictionarys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (OrderByCondition.Trim() != "")
			{
				stringBuilder.Append(" order by ");
				stringBuilder.Append(OrderByCondition);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x000758DC File Offset: 0x00073ADC
		public int GetListCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT count(*) from vw_Site_Dictionarys");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return int.Parse(DbHelperSQL.GetSingle(stringBuilder.ToString(), null).ToString());
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00075944 File Offset: 0x00073B44
		public DataSet GetList(string tableName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (tableName.Trim() != "")
			{
				stringBuilder.Append(" Select * from " + tableName);
			}
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append("   where  " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x000759C0 File Offset: 0x00073BC0
		public DataSet GetListData(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DictValue id,DictText name ");
			stringBuilder.Append(" FROM Site_Dictionary");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
