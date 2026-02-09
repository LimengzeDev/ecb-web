using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000048 RID: 72
	public class OA_MailTypes
	{
		// Token: 0x060003CD RID: 973 RVA: 0x0003F223 File Offset: 0x0003D423
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("TypeID", "OA_MailTypes");
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0003F234 File Offset: 0x0003D434
		public bool Exists(int TypeID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeID", SqlDbType.Int, 4)
			};
			array[0].Value = TypeID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_OA_MailTypes_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0003F280 File Offset: 0x0003D480
		public int Add(OA_MailTypes model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeID", SqlDbType.Int, 4),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@TypeName", SqlDbType.VarChar, 20),
				new SqlParameter("@Color", SqlDbType.VarChar, 20),
				new SqlParameter("@IsUsed", SqlDbType.Bit, 1),
				new SqlParameter("@Rank", SqlDbType.Int, 4)
			};
			array[0].Direction = ParameterDirection.Output;
			array[1].Value = model.CreateUser;
			array[2].Value = model.CreateTime;
			array[3].Value = model.TypeName;
			array[4].Value = model.Color;
			array[5].Value = model.IsUsed;
			array[6].Value = model.Rank;
			int num;
			DbHelperSQL.RunProcedure("UP_OA_MailTypes_ADD", array, out num, null);
			return (int)array[0].Value;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0003F394 File Offset: 0x0003D594
		public bool Update(OA_MailTypes model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeID", SqlDbType.Int, 4),
				new SqlParameter("@TypeName", SqlDbType.VarChar, 20),
				new SqlParameter("@Color", SqlDbType.VarChar, 20),
				new SqlParameter("@IsUsed", SqlDbType.Bit, 1),
				new SqlParameter("@Rank", SqlDbType.Int, 4)
			};
			array[0].Value = model.TypeID;
			array[1].Value = model.TypeName;
			array[2].Value = model.Color;
			array[3].Value = model.IsUsed;
			array[4].Value = model.Rank;
			DbHelperSQL.RunProcedure("UP_OA_MailTypes_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0003F468 File Offset: 0x0003D668
		public bool Delete(int TypeID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeID", SqlDbType.Int, 4)
			};
			array[0].Value = TypeID;
			DbHelperSQL.RunProcedure("UP_OA_MailTypes_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0003F4B4 File Offset: 0x0003D6B4
		public bool DeleteList(string TypeIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_MailTypes ");
			stringBuilder.Append(" where TypeID in (" + TypeIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0003F500 File Offset: 0x0003D700
		public OA_MailTypes GetModel(int TypeID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TypeID", SqlDbType.Int, 4)
			};
			array[0].Value = TypeID;
			new OA_MailTypes();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_OA_MailTypes_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0003F584 File Offset: 0x0003D784
		public OA_MailTypes DataRowToModel(DataRow row)
		{
			OA_MailTypes oa_MailTypes = new OA_MailTypes();
			if (row != null)
			{
				if (row["TypeID"] != null && row["TypeID"].ToString() != "")
				{
					oa_MailTypes.TypeID = int.Parse(row["TypeID"].ToString());
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_MailTypes.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_MailTypes.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["TypeName"] != null)
				{
					oa_MailTypes.TypeName = row["TypeName"].ToString();
				}
				if (row["Color"] != null)
				{
					oa_MailTypes.Color = row["Color"].ToString();
				}
				if (row["IsUsed"] != null && row["IsUsed"].ToString() != "")
				{
					if (row["IsUsed"].ToString() == "1" || row["IsUsed"].ToString().ToLower() == "true")
					{
						oa_MailTypes.IsUsed = true;
					}
					else
					{
						oa_MailTypes.IsUsed = false;
					}
				}
				if (row["Rank"] != null && row["Rank"].ToString() != "")
				{
					oa_MailTypes.Rank = new int?(int.Parse(row["Rank"].ToString()));
				}
			}
			return oa_MailTypes;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0003F774 File Offset: 0x0003D974
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TypeID,CreateUser,CreateTime,TypeName,Color,IsUsed,Rank ");
			stringBuilder.Append(" FROM OA_MailTypes ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0003F7D0 File Offset: 0x0003D9D0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TypeID,CreateUser,CreateTime,TypeName,Color,IsUsed,Rank ");
			stringBuilder.Append(" FROM OA_MailTypes ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0003F868 File Offset: 0x0003DA68
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_MailTypes ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0003F8C4 File Offset: 0x0003DAC4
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
				stringBuilder.Append("order by T.TypeID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_MailTypes T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
