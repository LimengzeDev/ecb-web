using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x0200000A RID: 10
	public class ZB_Funding_Sources
	{
		// Token: 0x0600007F RID: 127 RVA: 0x0000A824 File Offset: 0x00008A24
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "ZB_Funding_Sources");
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000A848 File Offset: 0x00008A48
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_Funding_Sources");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000A8AC File Offset: 0x00008AAC
		public int Add(ZB_Funding_Sources model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_Funding_Sources(");
			stringBuilder.Append("ColumnId,ColumnPath,DictText,DictValue,IsSubmitCountry,Creator,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@DictText,@DictValue,@IsSubmitCountry,@Creator,@CreateTime)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@DictText", SqlDbType.NVarChar, 50),
				new SqlParameter("@DictValue", SqlDbType.NVarChar, 2),
				new SqlParameter("@IsSubmitCountry", SqlDbType.Bit, 1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.DictText;
			array[3].Value = model.DictValue;
			array[4].Value = model.IsSubmitCountry;
			array[5].Value = model.Creator;
			array[6].Value = model.CreateTime;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x06000082 RID: 130 RVA: 0x0000AA28 File Offset: 0x00008C28
		public bool Update(ZB_Funding_Sources model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_Funding_Sources set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("DictText=@DictText,");
			stringBuilder.Append("DictValue=@DictValue,");
			stringBuilder.Append("IsSubmitCountry=@IsSubmitCountry,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@DictText", SqlDbType.NVarChar, 50),
				new SqlParameter("@DictValue", SqlDbType.NVarChar, 2),
				new SqlParameter("@IsSubmitCountry", SqlDbType.Bit, 1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.DictText;
			array[3].Value = model.DictValue;
			array[4].Value = model.IsSubmitCountry;
			array[5].Value = model.Creator;
			array[6].Value = model.CreateTime;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000ABF0 File Offset: 0x00008DF0
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Funding_Sources ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000AC6C File Offset: 0x00008E6C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Funding_Sources ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000ACC8 File Offset: 0x00008EC8
		public ZB_Funding_Sources GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,DictText,DictValue,IsSubmitCountry,Creator,CreateTime from ZB_Funding_Sources ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			ZB_Funding_Sources zb_Funding_Sources = new ZB_Funding_Sources();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_Funding_Sources result;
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

		// Token: 0x06000086 RID: 134 RVA: 0x0000AD80 File Offset: 0x00008F80
		public ZB_Funding_Sources DataRowToModel(DataRow row)
		{
			ZB_Funding_Sources zb_Funding_Sources = new ZB_Funding_Sources();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_Funding_Sources.Id = int.Parse(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_Funding_Sources.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					zb_Funding_Sources.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["DictText"] != null)
				{
					zb_Funding_Sources.DictText = row["DictText"].ToString();
				}
				if (row["DictValue"] != null)
				{
					zb_Funding_Sources.DictValue = row["DictValue"].ToString();
				}
				if (row["IsSubmitCountry"] != null && row["IsSubmitCountry"].ToString() != "")
				{
					if (row["IsSubmitCountry"].ToString() == "1" || row["IsSubmitCountry"].ToString().ToLower() == "true")
					{
						zb_Funding_Sources.IsSubmitCountry = true;
					}
					else
					{
						zb_Funding_Sources.IsSubmitCountry = false;
					}
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					zb_Funding_Sources.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					zb_Funding_Sources.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return zb_Funding_Sources;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000AFFC File Offset: 0x000091FC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,DictText,DictValue,IsSubmitCountry,Creator,CreateTime ");
			stringBuilder.Append(" FROM ZB_Funding_Sources ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000B064 File Offset: 0x00009264
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,DictText,DictValue,IsSubmitCountry,Creator,CreateTime ");
			stringBuilder.Append(" FROM ZB_Funding_Sources ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000B110 File Offset: 0x00009310
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_Funding_Sources ");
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

		// Token: 0x0600008A RID: 138 RVA: 0x0000B184 File Offset: 0x00009384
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
			stringBuilder.Append(")AS Row, T.*  from ZB_Funding_Sources T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000B248 File Offset: 0x00009448
		public ZB_Funding_Sources GetModelByDictValue(int DictValue, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,DictText,DictValue,IsSubmitCountry,Creator,CreateTime from ZB_Funding_Sources ");
			stringBuilder.Append(" where DictValue=@DictValue and ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictValue", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = DictValue;
			array[1].Value = ColumnId;
			ZB_Funding_Sources zb_Funding_Sources = new ZB_Funding_Sources();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_Funding_Sources result;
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
	}
}
