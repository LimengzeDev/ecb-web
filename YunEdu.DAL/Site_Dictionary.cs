using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000024 RID: 36
	public class Site_Dictionary
	{
		// Token: 0x060001EA RID: 490 RVA: 0x00024654 File Offset: 0x00023654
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

		// Token: 0x060001EB RID: 491 RVA: 0x000246D4 File Offset: 0x000236D4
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

		// Token: 0x060001EC RID: 492 RVA: 0x00024788 File Offset: 0x00023788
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

		// Token: 0x060001ED RID: 493 RVA: 0x00024834 File Offset: 0x00023834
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

		// Token: 0x060001EE RID: 494 RVA: 0x00024878 File Offset: 0x00023878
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

		// Token: 0x060001EF RID: 495 RVA: 0x00024A68 File Offset: 0x00023A68
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM vw_Site_Dictionarys");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00024AD0 File Offset: 0x00023AD0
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

		// Token: 0x060001F1 RID: 497 RVA: 0x00024BD4 File Offset: 0x00023BD4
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

		// Token: 0x060001F2 RID: 498 RVA: 0x00024C94 File Offset: 0x00023C94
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

		// Token: 0x060001F3 RID: 499 RVA: 0x00024CFC File Offset: 0x00023CFC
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
	}
}
