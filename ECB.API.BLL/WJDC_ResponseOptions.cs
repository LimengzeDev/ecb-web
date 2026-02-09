using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200007C RID: 124
	public class WJDC_ResponseOptions
	{
		// Token: 0x0600081B RID: 2075 RVA: 0x0008970C File Offset: 0x0008790C
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_WJDC_ResponseOptions_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00089770 File Offset: 0x00087970
		public bool Add(WJDC_ResponseOptions model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OptionId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AnswerText", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@ResponseUsersId", SqlDbType.UniqueIdentifier, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SuerveryId;
			array[2].Value = model.ItemId;
			array[3].Value = model.OptionId;
			array[4].Value = model.UserId;
			array[5].Value = model.AnswerText;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.TermId;
			array[9].Value = model.SchoolYear;
			array[10].Value = model.ResponseUsersId;
			int num;
			DbHelperSQL.RunProcedure("UP_WJDC_ResponseOptions_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00089938 File Offset: 0x00087B38
		public bool Update(WJDC_ResponseOptions model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OptionId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AnswerText", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@ResponseUsersId", SqlDbType.UniqueIdentifier, 50)
			};
			array[0].Value = model.Id;
			array[1].Value = model.SuerveryId;
			array[2].Value = model.ItemId;
			array[3].Value = model.OptionId;
			array[4].Value = model.UserId;
			array[5].Value = model.AnswerText;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.TermId;
			array[9].Value = model.SchoolYear;
			array[10].Value = model.ResponseUsersId;
			DbHelperSQL.RunProcedure("UP_WJDC_ResponseOptions_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00089B04 File Offset: 0x00087D04
		public bool Delete(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql("UPDATE WJDC_Options SET SelectedNum-=1 WHERE SelectedNum>0 AND Id IN(SELECT OptionId FROM WJDC_ResponseOptions WHERE Id=@Id)DELETE WJDC_ResponseOptions WHERE Id=@Id", array, null);
			return num > 0;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00089B64 File Offset: 0x00087D64
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WJDC_ResponseOptions ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00089BC0 File Offset: 0x00087DC0
		public WJDC_ResponseOptions GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			WJDC_ResponseOptions wjdc_ResponseOptions = new WJDC_ResponseOptions();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_WJDC_ResponseOptions_GetModel", array, "ds", null);
			WJDC_ResponseOptions result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00089C5C File Offset: 0x00087E5C
		public WJDC_ResponseOptions DataRowToModel(DataRow row)
		{
			WJDC_ResponseOptions wjdc_ResponseOptions = new WJDC_ResponseOptions();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wjdc_ResponseOptions.Id = new Guid(row["Id"].ToString());
				}
				if (row["SuerveryId"] != null && row["SuerveryId"].ToString() != "")
				{
					wjdc_ResponseOptions.SuerveryId = new Guid(row["SuerveryId"].ToString());
				}
				if (row["ItemId"] != null && row["ItemId"].ToString() != "")
				{
					wjdc_ResponseOptions.ItemId = new Guid(row["ItemId"].ToString());
				}
				if (row["OptionId"] != null && row["OptionId"].ToString() != "")
				{
					wjdc_ResponseOptions.OptionId = new Guid(row["OptionId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					wjdc_ResponseOptions.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["AnswerText"] != null)
				{
					wjdc_ResponseOptions.AnswerText = row["AnswerText"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wjdc_ResponseOptions.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wjdc_ResponseOptions.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					wjdc_ResponseOptions.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					wjdc_ResponseOptions.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["ResponseUsersId"] != null)
				{
					wjdc_ResponseOptions.ResponseUsersId = new Guid(row["ResponseUsersId"].ToString());
				}
			}
			return wjdc_ResponseOptions;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00089F68 File Offset: 0x00088168
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM WJDC_ResponseOptions ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00089FD0 File Offset: 0x000881D0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM WJDC_ResponseOptions ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0008A07C File Offset: 0x0008827C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM WJDC_ResponseOptions ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0008A0F0 File Offset: 0x000882F0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from WJDC_ResponseOptions T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0008A1B4 File Offset: 0x000883B4
		public int GetResponseUsersCount(Guid ItemId, string strWhere = "")
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ItemId;
			object single = DbHelperSQL.GetSingle("SELECT Count(DISTINCT ResponseUsersId) FROM WJDC_ResponseOptions where ItemId=@ItemId " + strWhere, array, null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0008A21C File Offset: 0x0008841C
		public bool DeleteBySuerveryId(Guid SuerveryId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SuerveryId;
			int num = DbHelperSQL.ExecuteSql("DELETE WJDC_ResponseOptions WHERE SuerveryId=@SuerveryId", array, null);
			return num > 0;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0008A278 File Offset: 0x00088478
		public bool DeleteByItemId(Guid ItemId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ItemId;
			int num = DbHelperSQL.ExecuteSql("DELETE WJDC_ResponseOptions WHERE ItemId=@ItemId", array, null);
			return num > 0;
		}
	}
}
